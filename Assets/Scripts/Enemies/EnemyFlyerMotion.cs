using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Enemies
{
    /// <summary>
    /// 박쥐(wisp)의 비행 이동 — 원본 `updateEnemies()`의 wisp 분기
    /// (project_test.html:4042~4057)와 `CONFIG.wispYSpeed`(`:700`) 그대로.
    ///
    /// **지면·발판을 완전히 무시하고 날아다닌다.** <see cref="IEnemyVerticalMotion"/>을 구현했으므로
    /// <see cref="EnemyMove"/>가 중력과 착지 처리를 통째로 건너뛴다.
    ///
    /// 핵심 두 가지(원본 주석 그대로):
    /// - 감지 범위(350px) **밖이면 제자리에서 사인파로 떠 있는다** — 쫓아오지 않는다.
    /// - Y축 추적은 **거리와 무관하게 일정한 저속**(46px/s)이다. 가까워도 안 느려지고 멀어도 안 빨라진다.
    /// </summary>
    [RequireComponent(typeof(EnemyMove))]
    public class EnemyFlyerMotion : MonoBehaviour, IEnemyMotion, IEnemyVerticalMotion
    {
        [Header("원본 wisp 분기 그대로 (거리는 100px=1유닛)")]
        [Tooltip("이 X거리 밖이면 추적하지 않고 제자리 부유. 원본 350.")]
        public float detectRangeX = 3.5f;
        [Tooltip("이 거리 안으로 붙으면 수평 속도가 절반이 된다. 원본 40.")]
        public float slowRangeX = 0.4f;
        [Tooltip("Y축 추적 속도(일정). 원본 CONFIG.wispYSpeed 46 ÷100.")]
        public float verticalSpeed = 0.46f;

        [Header("부유 흔들림 (원본 sin 항)")]
        [Tooltip("제자리 부유 수평 진폭. 원본 22 ÷100.")]
        public float idleSwayX = 0.22f;
        [Tooltip("제자리 부유 수직 진폭. 원본 14 ÷100.")]
        public float idleSwayY = 0.14f;
        [Tooltip("추적 시 목표 높이의 흔들림 진폭. 원본 20 ÷100.")]
        public float chaseBobY = 0.20f;
        [Tooltip("플레이어 **발**에서 이 몹 **아랫면**까지 노리는 높이. 원본 `targetY = player.y - 42`(:4049) — 원본 y는 둘 다 발(아랫면)이다. " +
                 "몸 가운데끼리로 쓰면 안 된다(2026-12-02까지 그렇게 써서 원본보다 0.065 높았다 — ChaseTargetY 참고).")]
        public float chaseHeightOffset = 0.42f;

        [Header("고도 제한 (원본 clamp(e.y, 90, groundY-16))")]
        [Tooltip("지면에서 이만큼 위가 최저 고도. 원본 groundY-16.")]
        public float minHeightAboveGround = 0.16f;
        [Tooltip("지면에서 이만큼 위가 최고 고도. 원본 y=90 → (620-90)/100.")]
        public float maxHeightAboveGround = 5.3f;

        float seed;

        void Awake() => seed = Random.Range(0f, 100f); // 원본 `seed: Math.random()*100`(:3963)

        public float GetHorizontalSpeed(float dt, Transform target, float baseSpeed)
        {
            if (target == null) { heading = 0; turnDelay.Reset(); return IdleSwayX(); }

            float dx = target.position.x - transform.position.x;
            if (Mathf.Abs(dx) > detectRangeX) { heading = 0; turnDelay.Reset(); return IdleSwayX(); }

            // 원본 `sign(dx) * spd * (|dx| > 40 ? 1 : 0.5)` — 바짝 붙으면 절반 속도.
            // 단 가까이서 반대로 돌아서는 건 잠깐 늦춘다(의도적 편차, ChaseTurnDelay — 겹치면 매 프레임 좌우로 떨었다).
            int want = dx > 0f ? 1 : -1;
            heading = heading == 0 ? want : turnDelay.Resolve(heading, want, Mathf.Abs(dx), dt);
            return heading * baseSpeed * (Mathf.Abs(dx) > slowRangeX ? 1f : 0.5f);
        }

        int heading; // 0 = 아직 안 쫓는 중(처음 쫓을 땐 바로 그쪽으로)
        ChaseTurnDelay turnDelay;

        public float GetVerticalPosition(float dt, Transform target, float currentY)
        {
            float y = currentY;

            if (target == null || Mathf.Abs(target.position.x - transform.position.x) > detectRangeX)
            {
                // 감지 밖: 제자리 부유. 원본 `e.y += sin(time*1.6 + seed) * 14 * dt`
                y += Mathf.Sin(Time.time * 1.6f + seed) * idleSwayY * dt;
            }
            else
            {
                // 추적: 목표 높이로 **일정 속도**로만 다가간다(거리 비례 아님 — 원본 주석 그대로).
                float targetY = ChaseTargetY(target) + Mathf.Sin(Time.time * 2.2f + seed) * chaseBobY;
                float dy = targetY - y;
                float step = verticalSpeed * dt;
                y += Mathf.Abs(dy) <= step ? dy : Mathf.Sign(dy) * step;
            }

            return Mathf.Clamp(y,
                FieldBounds.GroundY + minHeightAboveGround,
                FieldBounds.GroundY + maxHeightAboveGround);
        }

        Collider2D ownCol;
        Transform cachedTarget;
        Collider2D targetCol;

        /// <summary>
        /// 쫓을 때 몸 가운데가 노리는 높이(출렁임 빼고) — 원본 `targetY = player.y - 42`(:4049)를 좌표 기준까지 맞춰 옮긴 것.
        /// 원본 y는 플레이어도 박쥐도 **발(아랫면)**이라 "플레이어 발 + 0.42 = 이 몹 아랫면"이고, 우리 위치는 몸 가운데라
        /// 이 몹 반높이를 더한다: 플레이어 발 + <see cref="chaseHeightOffset"/> + 내 반높이.
        /// 2026-12-02까지는 몸 가운데끼리 0.42로 써서 원본보다 0.065 높았다(박쥐 기준 — 기획자 "추적 중심이 왜 이렇게 위에", A안 '원본대로').
        /// </summary>
        public float ChaseTargetY(Transform target)
        {
            if (target != cachedTarget) { cachedTarget = target; targetCol = target != null ? target.GetComponent<Collider2D>() : null; }
            if (ownCol == null) ownCol = GetComponent<Collider2D>();
            float feet = targetCol != null ? targetCol.bounds.min.y : target.position.y - EntitySizeConfig.PlayerRadius;
            float myHalf = ownCol != null ? ownCol.bounds.extents.y : 0f;
            return feet + chaseHeightOffset + myHalf;
        }

        /// <summary>원본 `e.vx = sin(time*0.8 + seed) * 22` — 감지 범위 밖 제자리 흔들림.</summary>
        float IdleSwayX() => Mathf.Sin(Time.time * 0.8f + seed) * idleSwayX;
    }
}
