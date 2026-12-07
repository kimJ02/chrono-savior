using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Combat;
using ChronoSavior.Core;

namespace ChronoSavior.Characters
{
    /// <summary>
    /// 살수(섬영) 기본 공격(회전베기 Z)에 겹쳐 그리는 베기 효과 — 공격 판정은 그대로, 그림만 얹는다.
    /// 그림은 **VFX Slash Vol 2의 무속성 베기 3종을 번갈아**(팀원 문서 '이펙트와 연출' — "3가지 모션 섞어서 빠르게") — 라이선스 그림이라 git 밖,
    /// 키(`VfxKeys.AssassinSlash1~3`)로 불러온다(2026-11-07 — 예전엔 Frostwindz 'Slashes' 9장을 씬에 연결했는데 공개 저장소에 둘 수 없어 뺐다).
    /// 그림이 없으면(팩을 안 가져온 클론) 아무것도 안 그린다.
    ///
    /// 섬영은 팀원 파일(`BladeCombat`)이라 안 건드리고 밖에서 읽는다: 회전베기를 휘두르면 `cdTimer`가 쿨다운 값으로 도로 올라가니
    /// 그 오름을 한 번의 휘두름으로 본다(`PlayerAfterimages`가 속도를 밖에서 읽는 것과 같은 방식). `PlayerRig`가 붙인다.
    /// 그림은 캐릭터를 따라다니고, 바라보는 쪽에 나오며, 휘두를 때마다 위아래를 번갈아 뒤집는다.
    /// </summary>
    public class BladeSlashVfx : MonoBehaviour, IRunResettable
    {
        /// <summary>한 번 재생하는 시간(초) — 쿨다운 0.13초보다 조금 길어 연타하면 겹쳐 이어진다.</summary>
        public const float Life = 0.2f;
        /// <summary>캐릭터 중심에서 바라보는 쪽으로 나가는 거리(유닛).</summary>
        public const float ForwardOffset = 0.45f;
        /// <summary>그림 크기 배율(정수 — 도트 배율 2). 96px 프레임 × 2 = 1.5유닛(그림은 PPU 128). 도트 재작업 단계에서 다시 본다.</summary>
        public const float Scale = 2f;
        /// <summary>
        /// 갈래 없는 기본 상태에서 지금 베기의 배율(2026-12-08 살수 VFX 축1 '속도와 이동 궤적' B안 — 사용자 선택, GPT 다듬기 1.25).
        /// 집중·칼날폭풍 중엔 그쪽 효과가 따로 있어 1배.
        /// </summary>
        public const float CurrentScaleMul = 1.25f;
        /// <summary>연속 초승달 — 휘두를 때마다 그 자리에 남기는 작은 초승달: 남는 시간(초, GPT 다듬기 0.4→0.25), 크기 배율(시작→끝), 시작 투명도.</summary>
        public const float StampLife = 0.25f, StampScaleMul = 0.75f, StampEndScaleMul = 0.64f, StampAlpha = 0.55f;
        static readonly Color StampColor = new Color(0.7f, 0.9f, 1f);

        /// <summary>휘두를 때마다 돌아가며 쓰는 베기 3종.</summary>
        static readonly string[] SlashKeys = { VfxKeys.AssassinSlash1, VfxKeys.AssassinSlash2, VfxKeys.AssassinSlash3 };

        struct Play { public SpriteRenderer sr; public float t; public int facing; public Sprite[] frames; }
        readonly List<Play> playing = new List<Play>();
        struct Stamp { public SpriteRenderer sr; public float t; }
        readonly List<Stamp> stamps = new List<Stamp>();
        readonly Stack<SpriteRenderer> pool = new Stack<SpriteRenderer>();
        Sprite[] framesOverride;
        int swing;

        /// <summary>
        /// 다음에 쓸 프레임 — 보통은 키로 불러온 베기(3종을 번갈아). 테스트가 넣으면 그걸 쓴다(팩이 없어도 재생을 확인하게).
        /// </summary>
        public Sprite[] Frames { get => framesOverride ?? VfxFrames.Get(SlashKeys[swing % SlashKeys.Length]); set => framesOverride = value; }

        BladeCombat blade;
        SpriteRenderer body;
        CharacterFlipbook flipbook; // 몸 공격 자세(2026-11-17 플립북 전환)
        CharacterMover2D mover;
        float lastCd;
        bool flip;

        public int Count => playing.Count;
        /// <summary>지금 남아 있는 연속 초승달 수(테스트용).</summary>
        public int StampCount => stamps.Count;
        /// <summary>i번째 연속 초승달(테스트용).</summary>
        public SpriteRenderer StampRenderer(int i) => stamps[i].sr;

        /// <summary>시간 t(초)에 보일 프레임 번호.</summary>
        public static int FrameAt(float t, int count) => Mathf.Clamp(Mathf.FloorToInt(t / Life * count), 0, Mathf.Max(0, count - 1));

        void Awake()
        {
            blade = GetComponent<BladeCombat>();
            body = GetComponent<SpriteRenderer>();
            flipbook = GetComponent<CharacterFlipbook>();
            mover = GetComponent<CharacterMover2D>();
        }

        void Update()
        {
            float dt = Time.deltaTime; // 히트스톱·일시정지 땐 0 — 같이 멈춘다
            // 로비·타이틀로 나가면 남은 베기 그림을 지운다(시간이 멈춰 그 자리에 굳어 남는다 — 잔상과 같은 문제).
            if (playing.Count > 0 && (GameState.Current == GameScene.Lobby || GameState.Current == GameScene.Title)) ResetForRun();
            Age(dt);
            if (blade == null) return;
            float cd = blade.SpinCooldownLeft; // 베면 쿨다운이 다시 찬다 — 그 순간을 본다
            bool swung = cd > lastCd + 0.0001f;
            lastCd = cd;
            if (swung && dt > 0f && GameState.Current == GameScene.Run && ProfileService.Current.character == CharacterId.Blade)
                Spawn();
        }

        /// <summary>지금 자리에서 베기 효과 하나를 시작한다.</summary>
        public void Spawn()
        {
            // 2026-11-10 사운드 — 그림과 같은 번갈이 숫자(0-베이스 swing → 1~3)를 소리에도 그대로 써서
            // 123타 그림(attack1~3)과 맞춘다(사용자 지시: "랜덤이면 안되고"). 그림 팩이 없어 아래에서
            // 그냥 return하는 클론도 소리는 나야 하니, 그림 유무를 가리기 전에 먼저 올린다.
            int usedSwing = swing;
            SfxEvents.RaiseAssassinBasicAttack(usedSwing % SlashKeys.Length + 1);
            // 몸 공격 자세 — 베기 번갈이 숫자의 원본이 여기(그림·소리와 같은 usedSwing)라 여기서 같이 보낸다(2026-11-17 플립북 전환).
            if (flipbook != null) flipbook.PlayOnce(CharacterPose.Attack, usedSwing);
            var frames = Frames; // swing은 아직 안 올렸다 — 위 소리와 같은 usedSwing 값을 그대로 읽는다
            swing++;
            if (frames == null || frames.Length == 0 || body == null) return; // 그림만 생략(소리는 이미 났다)
            // 집중·칼날폭풍 중엔 그쪽이 궤적·잔상을 그린다 — 연속 초승달·확대는 갈래 없는 기본 상태에서만
            bool plain = !(blade != null && (blade.IsFocusing || blade.IsStorming));
            int facing = mover != null ? mover.Facing : 1;
            var sr = Take("BladeSlash");
            sr.sortingOrder = body.sortingOrder + 1;
            sr.color = Color.white;
            sr.transform.localScale = Vector3.one * (Scale * (plain ? CurrentScaleMul : 1f));
            flip = !flip;
            sr.flipY = flip;
            playing.Add(new Play { sr = sr, t = 0f, facing = facing, frames = frames });
            Place(playing.Count - 1);
            if (plain) SpawnStamp(frames, facing);
        }

        // 연속 초승달(축1 B안) — 휘두른 자리에 베기 가운데 프레임을 작게 찍어 두고(따라오지 않음) 흐려지며 줄어든다.
        // 달리며 연타하면 지나온 길을 따라 초승달이 줄지어 남아 이동 방향과 연타가 한 줄로 읽힌다.
        void SpawnStamp(Sprite[] frames, int facing)
        {
            var sr = Take("BladeSlashStamp");
            sr.sortingOrder = body.sortingOrder; // 지금 베기(+1) 아래
            sr.sprite = frames[frames.Length / 2];
            sr.flipX = facing < 0;
            sr.flipY = flip;
            sr.transform.position = transform.position + new Vector3(facing * ForwardOffset * 0.45f, 0f, 0f);
            sr.transform.localScale = Vector3.one * (Scale * StampScaleMul);
            sr.color = new Color(StampColor.r, StampColor.g, StampColor.b, StampAlpha);
            stamps.Add(new Stamp { sr = sr, t = 0f });
        }

        SpriteRenderer Take(string name)
        {
            var sr = pool.Count > 0 ? pool.Pop() : new GameObject(name).AddComponent<SpriteRenderer>();
            sr.gameObject.name = name;
            sr.gameObject.SetActive(true);
            sr.sortingLayerID = body.sortingLayerID;
            return sr;
        }

        void Place(int i)
        {
            var p = playing[i];
            p.sr.transform.position = transform.position + new Vector3(p.facing * ForwardOffset, 0f, 0f);
            p.sr.flipX = p.facing < 0;
            p.sr.sprite = p.frames[FrameAt(p.t, p.frames.Length)];
        }

        void Age(float dt)
        {
            for (int i = playing.Count - 1; i >= 0; i--)
            {
                var p = playing[i];
                p.t += dt;
                if (p.t >= Life)
                {
                    p.sr.gameObject.SetActive(false);
                    pool.Push(p.sr);
                    playing.RemoveAt(i);
                    continue;
                }
                playing[i] = p;
                Place(i);
            }
            for (int i = stamps.Count - 1; i >= 0; i--)
            {
                var st = stamps[i];
                st.t += dt;
                if (st.t >= StampLife)
                {
                    st.sr.gameObject.SetActive(false);
                    pool.Push(st.sr);
                    stamps.RemoveAt(i);
                    continue;
                }
                float k = st.t / StampLife;
                st.sr.color = new Color(StampColor.r, StampColor.g, StampColor.b, StampAlpha * (1f - k));
                st.sr.transform.localScale = Vector3.one * (Scale * Mathf.Lerp(StampScaleMul, StampEndScaleMul, k));
                stamps[i] = st;
            }
        }

        public void ResetForRun()
        {
            foreach (var p in playing) { p.sr.gameObject.SetActive(false); pool.Push(p.sr); }
            playing.Clear();
            foreach (var st in stamps) { st.sr.gameObject.SetActive(false); pool.Push(st.sr); }
            stamps.Clear();
            lastCd = 0f;
        }

        void OnDestroy()
        {
            foreach (var p in playing) if (p.sr != null) Destroy(p.sr.gameObject);
            foreach (var st in stamps) if (st.sr != null) Destroy(st.sr.gameObject);
            stamps.Clear();
            foreach (var sr in pool) if (sr != null) Destroy(sr.gameObject);
            playing.Clear();
            pool.Clear();
        }
    }
}
