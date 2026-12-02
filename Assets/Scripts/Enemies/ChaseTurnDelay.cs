namespace ChronoSavior.Enemies
{
    /// <summary>
    /// 플레이어 가까이에서 쫓는 몹이 **반대로 돌아서기 전에 잠깐 더 가게** 하는 반응 지연(2026-12-02, 기획자 요청).
    ///
    /// > **의도적 편차 — 추적 방향 전환 지연**: 원본은 매 프레임 `sign(dx)`로 즉시 돈다(project_test.html:4048 비행 wisp, :4104 지상 보행).
    /// > 그래서 x가 거의 겹치면 한 걸음에 지나쳐 다음 프레임에 되돌아 좌우로 떨었다. 기획자 "의도적으로 처리를 늦춰서 좀 더 크게 좌우로 움직이게" —
    /// > 플레이어와 x 거리가 <see cref="RangeX"/> 안이면 반대쪽으로 가고 싶은 상태가 <see cref="Delay"/>초 이어져야 돈다.
    /// > 몹은 플레이어를 조금 지나쳤다가 돌아오며 크게 왔다 갔다 한다(고블린 속도 0.76이면 한쪽으로 약 0.27유닛). 멀리서는 원본처럼 바로 돈다.
    /// > 2026-11-23의 "겹치면 제자리에 선다"(`FacingDeadZoneX`)는 이것으로 바꿨다.
    /// </summary>
    public struct ChaseTurnDelay
    {
        /// <summary>돌아서기 전 반응 시간(초).</summary>
        public const float Delay = 0.35f;
        /// <summary>이 거리(유닛, x) 안에서만 늦춘다 — 지나쳐 가는 거리(속도×지연)보다 넉넉히 크게.</summary>
        public const float RangeX = 1.2f;

        float pending;

        /// <summary>
        /// 지금 방향 <paramref name="current"/>에서 원하는 방향 <paramref name="want"/>(둘 다 1/-1)로 이번 프레임에 실제로 갈 방향.
        /// </summary>
        public int Resolve(int current, int want, float absDx, float dt)
        {
            if (want == current || absDx >= RangeX) { pending = 0f; return want; }
            pending += dt;
            if (pending < Delay) return current;
            pending = 0f;
            return want;
        }

        public void Reset() => pending = 0f;
    }
}
