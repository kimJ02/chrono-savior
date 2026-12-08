namespace ChronoSavior.Core
{
    /// <summary>
    /// 살수 집중 칼선 위에서 "그 자리에 멈춤"(위치·그림 프레임 정지) — 집중이 끝나 칼선이 찢어질 때 한꺼번에 피해를 받는다
    /// (2026-12-08 사용자 결정, VFX 축3). Characters가 Enemies를 직접 모르게 Core 계약으로 둔다.
    /// 이동 제한 면역(<see cref="ICrowdControlImmune"/>, 보스)은 부르는 쪽이 거른다.
    /// </summary>
    public interface IStasisable
    {
        bool InStasis { get; }
        void EnterStasis();
        void ExitStasis();
    }
}
