using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.UI
{
    /// <summary>
    /// 배경음 재생기(2026-12-05 사운드팩 적용). 화면(<see cref="GameState"/>)·판 상태(<see cref="RunState"/>)를 읽어 <see cref="BgmPlan"/>이 고른 곡을 틀고,
    /// 곡이 바뀌면 이전 곡을 서서히 줄이고 새 곡을 서서히 키운다. 격파(<see cref="RunEvents.BossDefeated"/>)·사망(<see cref="CombatEvents.PlayerDied"/>)은
    /// 반복 곡을 빠르게 끄고 짧은 곡(징글)을 한 번 울린다 — 징글은 결과 화면이 떠도 끝까지 들리고, 새 판·로비로 가면 끊긴다.
    ///
    /// - 클립은 `Resources.Load("Audio/Bgm/&lt;키&gt;")`로 이름으로 읽는다(`GameplaySfx`와 같은 방식). 없으면 조용히 넘어간다.
    /// - 음량 = 기본 × 곡별 보정 × 일시정지 때 줄임 × <see cref="GameSettings.BgmScale"/>(배경음 × 마스터).
    /// - 로비·일시정지는 `Time.timeScale`이 0이라 **페이드는 `unscaledDeltaTime`**으로 센다.
    /// - 소리 장치(`AudioSource`)는 `RequireComponent`가 붙인다 — `GameplaySfx`의 원샷·루프 소리와 **다른 오브젝트**에 둬야 피치·음량이 안 엉킨다.
    ///
    /// 놓는 곳: 00_Persistent › Audio 아래에 빈 자식 오브젝트(예: `Bgm`)를 만들고 이 컴포넌트를 추가(AudioSource는 자동으로 붙는다). 구독은 `OnEnable`/`OnDisable`.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class BgmPlayer : MonoBehaviour
    {
        const string Root = "Audio/Bgm/";
        const float BaseVolume = 0.6f;
        const float FadeOutSeconds = 0.6f;
        const float FadeInSeconds = 1.0f;
        const float StingerFadeOutSeconds = 0.25f;
        const float PauseDuck = 0.35f;
        const float DuckSpeed = 3f;

        static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

        AudioSource source;

        string wanted;          // 틀고 싶은 곡(null = 조용히)
        string playing;         // 지금 소리 장치에 걸린 곡
        float gain;             // 곡 하나의 페이드 값 0~1
        float duck = 1f;        // 일시정지 때 줄이는 값
        bool stingerHold;       // 징글을 울린 뒤 새 판·로비로 가기 전까지 — 화면이 바뀌어도 곡을 새로 고르지 않는다

        /// <summary>지금 소리 장치에 걸린 곡 키(테스트·표시용).</summary>
        public string PlayingKey => playing;
        /// <summary>틀고 싶은 곡 키(페이드가 끝나면 PlayingKey가 된다).</summary>
        public string WantedKey => wanted;
        /// <summary>징글이 울린 뒤 새 판·로비 전까지 true.</summary>
        public bool StingerHold => stingerHold;
        /// <summary>마지막으로 계산한 최종 음량(테스트용).</summary>
        public float CurrentVolume { get; private set; }

        void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.loop = true;
        }

        void OnEnable()
        {
            GameState.Changed += OnSceneChanged;
            RunEvents.BossFieldEntered += Reevaluate;
            RunEvents.BossDefeated += OnBossDefeated;
            CombatEvents.PlayerDied += OnPlayerDied;
            Reevaluate();
        }

        void OnDisable()
        {
            GameState.Changed -= OnSceneChanged;
            RunEvents.BossFieldEntered -= Reevaluate;
            RunEvents.BossDefeated -= OnBossDefeated;
            CombatEvents.PlayerDied -= OnPlayerDied;
            if (source != null) source.Stop();
            playing = null;
            wanted = null;
            gain = 0f;
        }

        // ───────────────────────── 무엇을 틀지 ─────────────────────────

        void OnSceneChanged(GameScene scene)
        {
            if (stingerHold)
            {
                // 징글을 울린 뒤엔 결과·일시정지 같은 같은 판 안의 화면 전환으로는 곡을 새로 고르지 않는다.
                // 로비·타이틀로 가거나, 일시정지가 아닌 곳(결과·로비)에서 사냥으로 들어오면(새 판) 놓는다.
                bool newRun = scene == GameScene.Run && GameState.Previous != GameScene.Pause;
                if (scene == GameScene.Lobby || scene == GameScene.Title || newRun) stingerHold = false;
                else return;
            }
            Reevaluate();
        }

        void Reevaluate()
        {
            if (stingerHold) return;
            Want(BgmPlan.For(GameState.Current, RunState.Region, RunState.Mode, RunState.IsMidBoss));
        }

        void OnBossDefeated() => PlayStinger(BgmPlan.Clear(RunState.Region));
        void OnPlayerDied()
        {
            if (BgmPlan.PlayDeathTrack) { PlayStinger(BgmPlan.Dead); return; }
            // 사망 곡은 꺼 둠(BgmPlan.PlayDeathTrack) — 배경음만 줄여 끄고 예전 사망 효과음이 들리게. 새 판·로비 전까지 조용히.
            stingerHold = true;
            Want(null);
        }

        void PlayStinger(string key)
        {
            stingerHold = true;
            Want(key);
        }

        void Want(string key) => wanted = key;

        // ───────────────────────── 페이드·재생 ─────────────────────────

        void Update()
        {
            float dt = Time.unscaledDeltaTime;

            if (playing != wanted)
            {
                if (playing != null)
                {
                    // 이전 곡 줄이기(징글로 넘어갈 땐 더 빠르게)
                    float seconds = BgmPlan.IsStinger(wanted) ? StingerFadeOutSeconds : FadeOutSeconds;
                    gain -= dt / seconds;
                    if (gain <= 0f) { gain = 0f; StopSource(); playing = null; }
                }
                if (playing == null && wanted != null) StartTrack(wanted);
            }
            else if (playing != null)
            {
                if (BgmPlan.IsStinger(playing))
                {
                    // 징글은 끝까지 울리고 나면 조용히 — 새 판·로비로 갈 때까지 아무것도 안 켠다.
                    if (source != null && source.clip != null && !source.isPlaying) { wanted = null; playing = null; gain = 0f; }
                }
                else gain = Mathf.MoveTowards(gain, 1f, dt / FadeInSeconds);
            }

            duck = Mathf.MoveTowards(duck, GameState.Current == GameScene.Pause ? PauseDuck : 1f, dt * DuckSpeed);

            CurrentVolume = playing == null ? 0f
                : Mathf.Max(0f, BaseVolume * BgmPlan.VolumeScale(playing) * gain * duck * GameSettings.BgmScale);
            if (source != null) source.volume = Mathf.Clamp01(CurrentVolume);
        }

        void StartTrack(string key)
        {
            playing = key;
            bool stinger = BgmPlan.IsStinger(key);
            gain = stinger ? 1f : 0f; // 징글은 바로 크게, 반복 곡은 서서히
            var clip = GetClip(key);
            if (clip == null) { source.Stop(); source.clip = null; return; } // 파일이 아직 없는 곡 — 조용히 넘어간다(다시 시도하지 않게 playing은 둔다)
            source.clip = clip;
            source.loop = !stinger;
            source.pitch = 1f;
            source.volume = 0f;
            source.Play();
        }

        void StopSource()
        {
            if (source == null) return;
            source.Stop();
            source.clip = null;
        }

        static AudioClip GetClip(string key)
        {
            if (!cache.TryGetValue(key, out var clip))
            {
                clip = Resources.Load<AudioClip>(Root + key);
                cache[key] = clip;
            }
            return clip;
        }
    }
}
