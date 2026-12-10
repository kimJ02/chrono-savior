using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Combat
{
    /// <summary>
    /// 프레임 애니메이션 하나를 재생하는 **단순한 재생기** — 그림만 있는 효과(판정 없음, 생성 책임 D 분류). 위치·크기·언제 띄울지는 그 효과의 담당
    /// (예: 마법사 착탄은 `MageSkillEffects`)이 정하고, 이건 프레임을 넘기고 끝나면 사라지는 것만 한다(2026-11-07 VFX 스프린트).
    /// 시간은 게임 시간(`Time.deltaTime`)이라 일시정지·히트스톱 땐 같이 멈춘다. 런 오브젝트(`RunTransient`)라 필드를 떠나면 같이 지워진다.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class VfxPlayer : MonoBehaviour
    {
        Sprite[] frames;
        float fps;
        bool loop;
        float fadeOut;
        float t;
        SpriteRenderer sr;
        Color baseColor = Color.white;
        float alpha = 1f;
        bool pooled;         // Fire로 빌린 것 — 끝나면 지우지 않고 꺼서 풀에 돌려준다
        string pooledKey;
        int pooledGeneration; // 반납한 때의 런 정리 세대 — 그 뒤 정리가 있었으면(파괴 예약) 다시 쓰지 않는다
        int startFrame = -1; // 세운 프레임엔 시간을 넘기지 않는다(풀에서 다시 켠 것도 새로 만든 것과 같게)

        /// <summary>지금 보여 주는 프레임 번호(테스트용).</summary>
        public int Frame { get; private set; }
        /// <summary>한 번 재생이 끝났는지(반복 재생은 늘 false).</summary>
        public bool Finished { get; private set; }

        /// <summary>
        /// 바깥에서 곱하는 투명도 0~1 — 수명을 그 효과의 담당이 들고 있는 반복 재생(예: 불길 장판이 끝나 갈 때 흐려짐)용. 기본 1.
        /// </summary>
        public float Alpha
        {
            get => alpha;
            set { alpha = Mathf.Clamp01(value); if (frames != null && frames.Length > 0) Show(Frame, CurrentFade()); }
        }


        /// <summary>
        /// 그 키의 효과를 세운다. 그림이 없으면 null — 부르는 쪽은 지금 임시 그림으로 그린다.
        /// </summary>
        /// <param name="scale">배율 — 그림은 PPU 128이라 1이면 그림 한 픽셀 = 월드 격자 한 칸(도트 배율 1, `docs/pixel-standard.md`). 정수가 좋다.</param>
        /// <param name="fadeOutSeconds">끝나기 전 이만큼 동안 투명해진다(0이면 바로 사라짐).</param>
        public static VfxPlayer Spawn(string key, Vector3 position, float scale, float fps, int sortingOrder,
                                      bool loop = false, float fadeOutSeconds = 0f, Color? tint = null)
        {
            var frames = VfxFrames.Get(key);
            if (frames.Length == 0) return null;
            var go = new GameObject("Vfx_" + key.Replace('/', '_'));
            go.transform.position = position;
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = sortingOrder;
            RunTransient.Mark(go);
            var player = go.AddComponent<VfxPlayer>();
            player.Play(frames, fps, loop, fadeOutSeconds, tint ?? Color.white);
            return player;
        }

        // ───────── 일회용 풀(2026-12-09 렉 최적화 29번) ─────────
        // 적중마다 불리는 일회용 효과(탄·포탑·칼선 적중, 총구 섬광, 처치 연기 …)가 매번 오브젝트를 만들고 지웠다.
        static readonly Stack<VfxPlayer> pool = new Stack<VfxPlayer>();
        const int PoolMax = 256; // 한꺼번에 많이 터진 뒤 쉬는 오브젝트가 이보다 많이 남지 않게(GPT 검토)
        static readonly Dictionary<string, string> objectNames = new Dictionary<string, string>();

        static string NameFor(string key)
        {
            if (!objectNames.TryGetValue(key, out var n)) { n = "Vfx_" + key.Replace('/', '_'); objectNames[key] = n; }
            return n;
        }

        /// <summary>
        /// 한 번 재생하고 끝나는 효과를 **풀에서** 세운다(<see cref="Spawn"/>과 같은 모양·이름). 그림이 없으면 null.
        /// 돌려받은 것은 **이번 프레임에만** 만진다(회전·좌우 반전 등) — 끝나면 꺼져서 다른 효과로 다시 쓰이므로, 들고 있다가 나중에
        /// 만지거나 부모를 붙이거나 지우면 안 된다(그런 곳은 <see cref="Spawn"/>).
        /// </summary>
        public static VfxPlayer Fire(string key, Vector3 position, float scale, float fps, int sortingOrder,
                                     float fadeOutSeconds = 0f, Color? tint = null)
        {
            var frames = VfxFrames.Get(key);
            if (frames.Length == 0) return null;
            VfxPlayer player = null;
            while (player == null && pool.Count > 0)
            {
                // 런이 끝나 치워진 것(RunTransient)은 건너뛴다 — Destroy는 프레임 끝에 반영되므로, 정리 직후 같은 프레임엔 아직 살아 보이는
                // 것도 세대 번호로 거른다(GPT 검토 2026-12-09)
                var p = pool.Pop();
                if (p == null) continue;
                if (p.pooledGeneration == RunTransient.Generation) player = p;
                else Destroy(p.gameObject); // 이미 예약됐으면 그대로, 목록만 비운 정리(Reset)였으면 여기서 치운다
            }
            GameObject go;
            if (player == null)
            {
                go = new GameObject(NameFor(key), typeof(SpriteRenderer));
                RunTransient.Mark(go);
                player = go.AddComponent<VfxPlayer>();
                player.pooled = true;
                player.pooledKey = key;
            }
            else
            {
                go = player.gameObject;
                if (player.pooledKey != key) { go.name = NameFor(key); player.pooledKey = key; }
            }
            go.transform.SetPositionAndRotation(position, Quaternion.identity);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sortingOrder = sortingOrder;
            sr.flipX = false; sr.flipY = false; sr.enabled = true;
            player.alpha = 1f;
            if (!go.activeSelf) go.SetActive(true);
            player.Play(frames, fps, false, fadeOutSeconds, tint ?? Color.white);
            return player;
        }

        /// <summary>풀에서 쉬고 있는 효과 수(테스트용).</summary>
        public static int PooledCount => pool.Count;

        void Finish()
        {
            Finished = true;
            if (!pooled || pool.Count >= PoolMax) { Destroy(gameObject); return; }
            gameObject.SetActive(false);
            pooledGeneration = RunTransient.Generation;
            pool.Push(this);
        }

        /// <summary>프레임을 처음부터 재생한다. 프레임이 없으면 아무것도 보이지 않고 곧바로 끝난다(사라진다).</summary>
        public void Play(Sprite[] sequence, float framesPerSecond, bool repeat, float fadeOutSeconds, Color tint)
        {
            sr = GetComponent<SpriteRenderer>();
            if (sequence == null || sequence.Length == 0)
            {
                frames = null;
                Finish();
                return;
            }
            frames = sequence;
            fps = Mathf.Max(0.01f, framesPerSecond);
            loop = repeat;
            fadeOut = Mathf.Max(0f, fadeOutSeconds);
            baseColor = tint;
            t = 0f;
            Finished = false;
            startFrame = Time.frameCount;
            Show(0, 1f);
        }

        /// <summary>재생 중인 위치를 옮긴다(초) — 여러 개를 같이 세울 때 서로 다른 프레임에서 시작하게(예: 불길 장판).</summary>
        public void Skip(float seconds)
        {
            if (frames == null || frames.Length == 0) return;
            t = Mathf.Max(0f, seconds);
            int i = Mathf.FloorToInt(t * fps);
            Show(loop ? i % frames.Length : Mathf.Min(i, frames.Length - 1), CurrentFade());
        }

        /// <summary>한 번 재생에 걸리는 시간(초).</summary>
        public float Duration => frames == null ? 0f : frames.Length / fps;

        void Update()
        {
            if (frames == null || frames.Length == 0 || Finished) return;
            if (pooled && Time.frameCount == startFrame) return; // 풀에서 이번 프레임에 다시 켠 것 — 새로 만든 것처럼 다음 프레임부터
            t += Time.deltaTime;
            int i = Mathf.FloorToInt(t * fps);
            if (loop) { Show(i % frames.Length, 1f); return; }
            if (i >= frames.Length)
            {
                Finish();
                return;
            }
            Show(i, CurrentFade());
        }

        /// <summary>
        /// 편집 화면 캡처용 — 시간을 직접 옮겨 그 순간 그림을 보인다(편집 화면에선 Update가 안 돌아 첫 장에 멈춰 있었다, 2026-11-23).
        /// 다 끝난 시각이면 숨긴다(지우지 않는다).
        /// </summary>
        public void SetTimeForCapture(float time)
        {
            if (frames == null || frames.Length == 0 || sr == null) return;
            t = Mathf.Max(0f, time);
            int i = Mathf.FloorToInt(t * fps);
            if (!loop && i >= frames.Length) { sr.enabled = false; return; }
            sr.enabled = true;
            Show(loop ? i % frames.Length : i, CurrentFade());
        }

        /// <summary>한 번 재생이 끝나 갈 때의 투명도(fadeOut) — 반복 재생은 1.</summary>
        float CurrentFade() => !loop && fadeOut > 0f ? Mathf.Clamp01((Duration - t) / fadeOut) : 1f;

        void Show(int index, float fade)
        {
            Frame = index;
            sr.sprite = frames[index];
            sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * fade * alpha);
        }
    }
}
