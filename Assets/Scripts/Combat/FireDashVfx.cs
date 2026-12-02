using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Combat
{
    /// <summary>
    /// 화염돌진(폭발 마법사 X) 그림 — **그림만이다**(돌진 이동·무적·장판은 `Characters.MageAttack`).
    /// 2026-11-09 사용자 "순간이동 느낌이라 별로, 화염돌진 같은 느낌으로, 효과 알아서 추가" → Codex 합의:
    /// - 출발 자리에 작은 폭발 퍼프(기가팩 `symmetrical_explosion_002` small orange).
    /// - 돌진하는 동안 몸 **뒤로 화염 분사**(화염탄 혜성 그림, 진행 방향) + 불씨 점.
    /// - 지나가는 순서대로 바닥 불꽃 점화(<see cref="PathFlame"/> — 바닥에 닿은 지점만, 부르는 쪽이 골라 넘긴다)와 작은 연기.
    /// - 도착하면 작은 불꽃 터짐(기가팩 `symmetrical_explosion_001` small orange), 분사는 짧게 남았다 사라진다.
    /// 2026-12-02 X스킬 '다'안(인게임 3안 비교 후 사용자 선택, GPT·Claude 추천): 출발 = 몸 뒤로 뿜는 불꽃 분출(directional_fire_burst_001),
    /// 분사·출발 분출은 **몸 뒤**(정렬 -1 — 예전엔 몸 앞이라 돌진 중 캐릭터가 가려졌다), 도착 = 큰 화염 폭발(몸 뒤) + 화면 흔들림 — "돌진했다"는 마무리.
    /// 2026-12-02 사용자 '나'안(인게임 3안 비교 — "불을 뿜으며 돌진"): 돌진 동안 몸 **앞으로** 굵은 불줄기 + 그 앞끝 불덩이를 뿜는다(몸을 따라가다 도착 자리에서 마저 타고 사라짐).
    /// 바닥 불길은 더 안 깐다(지나간 길의 몹만 화염 피해 — `MageAttack.DashBurn`).
    /// </summary>
    public class FireDashVfx : MonoBehaviour
    {
        public const int JetScale = 2;
        public const float JetFps = 20f, JetLinger = 0.12f, PuffFps = 20f;
        /// <summary>폭발·분사 정렬(캐릭터 앞 — 폭발 줄 4).</summary>
        public const int SortingOrder = MageSkillEffects.ExplosionSortingOrder;
        /// <summary>분사·출발 분출·도착 폭발 정렬 — 몸 바로 뒤(CLAUDE.md 예약표 -1). 돌진 중에도 캐릭터가 보이게.</summary>
        public const int BehindBodyOrder = -1;
        public const float LandShakePx = 6f, LandShakeTime = 0.15f, LandFps = 18f, BurstFps = 22f;
        static readonly Color EmberColor = new Color(1f, 0.6f, 0.2f);

        Vector2 from, to;
        float duration, t, flameLife;
        List<Vector2> flames;
        int nextFlame;
        VfxPlayer jet, breath, breathHead;
        /// <summary>불줄기 그림 반 길이(48×96 → 배율 2·PPU 128이면 1.5유닛)와 불덩이 그림 시작·반 길이(32×64 → 1유닛) — 밑동이 몸에 오게 앞으로 민다.</summary>
        public const float BreathHalf = 0.75f, HeadBase = 0.55f, HeadHalf = 0.5f;
        /// <summary>불줄기 그림 앞 몇 장은 작은 씨앗이라 0.2초 돌진에선 안 보인다 — 건너뛴다.</summary>
        public const int BreathSkipFrames = 3;
        VfxDots embers;
        bool landed;

        /// <summary>
        /// 돌진 그림을 시작한다 — 몸 중심이 <paramref name="duration"/>초에 걸쳐 <paramref name="from"/>→<paramref name="to"/>로 가는 것에 맞춘다(같은 감속 곡선 <see cref="Ease"/>).
        /// <paramref name="groundFlames"/>는 지나간 바닥의 불꽃 밑동 자리(돌진 경로를 따라 순서대로), <paramref name="flameLife"/>는 불꽃이 타는 시간.
        /// </summary>
        public static FireDashVfx Play(Vector2 from, Vector2 to, float duration, List<Vector2> groundFlames, float flameLife)
        {
            var go = new GameObject("FireDashVfx");
            RunTransient.Mark(go);
            var v = go.AddComponent<FireDashVfx>();
            v.from = from; v.to = to; v.duration = Mathf.Max(0.01f, duration);
            v.flames = groundFlames ?? new List<Vector2>();
            v.flameLife = flameLife;
            Vector2 back0 = (to - from).sqrMagnitude > 1e-6f ? -(to - from).normalized : Vector2.left;
            var burst = VfxPlayer.Spawn(VfxKeys.MageDashPuff, from + back0 * 0.3f, 2, BurstFps, BehindBodyOrder); // 출발 — 몸 뒤로 불꽃 분출(그림은 위로 솟는 모양이라 -90° 돌려 뒤쪽으로)
            if (burst != null) burst.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(back0.y, back0.x) * Mathf.Rad2Deg - 90f);
            v.jet = VfxPlayer.Spawn(VfxKeys.MageFireProjectile, from, JetScale, JetFps, BehindBodyOrder, true);
            if (v.jet != null)
            {
                Vector2 d = to - from;
                v.jet.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
                v.jet.transform.SetParent(go.transform, true);
            }
            float ang = Mathf.Atan2(-back0.y, -back0.x) * Mathf.Rad2Deg - 90f; // 그림은 위로 솟는다 → 진행 방향으로 눕힌다
            v.breath = SpawnBreath(VfxKeys.MageDashBreath, from, ang);
            v.breathHead = SpawnBreath(VfxKeys.MageDashBreathHead, from, ang);
            v.embers = VfxDots.Attach(go.transform, VfxDots.Motion.Rise, 10, EmberColor, 0.15f, 0.35f, 0.6f, SortingOrder);
            v.Apply();
            return v;
        }

        static VfxPlayer SpawnBreath(string key, Vector2 at, float angle)
        {
            var p = VfxPlayer.Spawn(key, at, 2, BurstFps, SortingOrder); // 몸 앞(폭발 줄 4)
            if (p == null) return null;
            p.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            p.Skip(BreathSkipFrames / BurstFps);
            return p;
        }

        /// <summary>돌진 위치 곡선 — 빠르게 튀어 나가 끝에서 감속(ease-out).</summary>
        public static float Ease(float k) => 1f - (1f - k) * (1f - k);

        void Update()
        {
            t += Time.deltaTime; // 일시정지·히트스톱 땐 같이 멈춘다(돌진 이동도 같은 시간)
            Apply();
        }

        void Apply()
        {
            float k = Mathf.Clamp01(t / duration);
            Vector2 d = to - from;
            Vector2 body = from + d * Ease(k);
            Vector2 back = d.sqrMagnitude > 1e-6f ? -d.normalized : Vector2.left;
            if (embers != null) embers.transform.position = body + back * 0.15f;
            if (breath != null) breath.transform.position = body - back * BreathHalf; // 몸에서 앞으로 뿜는다 — 다 가면 도착 자리에서 마저 탄다
            if (breathHead != null) breathHead.transform.position = body - back * (HeadBase + HeadHalf);

            // 지나간 만큼 바닥 불꽃 점화(경로를 따라 순서대로) + 가끔 연기
            float passedX = Ease(k);
            while (nextFlame < flames.Count && ProgressOf(flames[nextFlame]) <= passedX + 1e-4f)
            {
                PathFlame.Ignite(flames[nextFlame], 0f, flameLife * Random.Range(0.85f, 1.1f));
                if (Random.value < 0.35f) VfxPlayer.Spawn(VfxKeys.MageFireSmoke, flames[nextFlame] + new Vector2(0f, 0.2f), 1, 15f, PathFlame.SortingOrder + 1, false, 0.4f, new Color(1f, 1f, 1f, 0.6f));
                nextFlame++;
            }

            if (k < 1f)
            {
                if (jet != null) jet.transform.position = body + back * 0.3f; // 몸 뒤로 분사
                return;
            }
            if (!landed)
            {
                landed = true;
                VfxPlayer.Spawn(VfxKeys.MageFireExplosion, to, 2, LandFps, BehindBodyOrder); // 도착 — 큰 화염 폭발(몸 뒤)
                HitFeel.Shake(LandShakePx, LandShakeTime);
                if (embers != null) embers.Emitting = false;
            }
            float linger = t - duration;
            if (jet != null) jet.Alpha = 1f - Mathf.Clamp01(linger / JetLinger);
            if (linger >= Mathf.Max(JetLinger, 0.4f) && nextFlame >= flames.Count) Destroy(gameObject);
        }

        /// <summary>바닥 불꽃 자리가 돌진 경로의 어디쯤(0~1)인지 — 가로로 잰다(세로 돌진이면 세로로).</summary>
        float ProgressOf(Vector2 p)
        {
            Vector2 d = to - from;
            if (d.sqrMagnitude < 1e-6f) return 0f;
            return Mathf.Clamp01(Vector2.Dot(p - from, d) / d.sqrMagnitude);
        }
    }
}
