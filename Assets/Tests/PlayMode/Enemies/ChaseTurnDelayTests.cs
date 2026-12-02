using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Enemies;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 추적 방향 전환 지연(2026-12-02, 기획자 "처리를 늦춰서 좀 더 크게 좌우로") — 의도적 편차, <see cref="ChaseTurnDelay"/>.
/// 지상 보행은 `EnemySpawnAndMoveTests.EnemyMove_OverlappingPlayerX_SwingsWideInsteadOfJitter`가 실제 움직임으로 본다.
/// </summary>
public class ChaseTurnDelayTests
{
    [Test]
    public void Near_TurnsOnlyAfterDelay_FarTurnsAtOnce()
    {
        var d = new ChaseTurnDelay();
        float dt = 0.05f;
        int dir = 1;
        float waited = 0f;
        while (dir == 1 && waited < 1f) { dir = d.Resolve(dir, -1, 0.2f, dt); waited += dt; }
        Assert.AreEqual(-1, dir);
        Assert.AreEqual(ChaseTurnDelay.Delay, waited, dt + 1e-4f, "가까이선 반응 지연 뒤에야 돈다");

        var far = new ChaseTurnDelay();
        Assert.AreEqual(-1, far.Resolve(1, -1, ChaseTurnDelay.RangeX + 0.5f, dt), "멀리선 원본처럼 바로 돈다");
    }

    [Test]
    public void WantingSameWayAgain_ResetsTheWait()
    {
        var d = new ChaseTurnDelay();
        Assert.AreEqual(1, d.Resolve(1, -1, 0.2f, ChaseTurnDelay.Delay * 0.8f));
        Assert.AreEqual(1, d.Resolve(1, 1, 0.2f, 0.01f)); // 다시 같은 쪽 — 기다림이 처음부터
        Assert.AreEqual(1, d.Resolve(1, -1, 0.2f, ChaseTurnDelay.Delay * 0.8f), "기다림이 이어 붙지 않는다");
    }

    [Test]
    public void Flyer_NearPlayer_KeepsHeadingBrieflyAfterPassing()
    {
        var target = new GameObject("TestTarget").transform;
        var go = new GameObject("TestFlyer");
        try
        {
            var flyer = go.AddComponent<EnemyFlyerMotion>();
            target.position = new Vector3(5f, 0f, 0f);
            go.transform.position = new Vector3(4.8f, 0f, 0f);
            float dt = 0.02f;
            Assert.Greater(flyer.GetHorizontalSpeed(dt, target, 1f), 0f, "오른쪽 플레이어 쪽으로");

            go.transform.position = new Vector3(5.1f, 0f, 0f); // 살짝 지나쳤다
            Assert.Greater(flyer.GetHorizontalSpeed(dt, target, 1f), 0f, "지나친 직후엔 그대로 간다(예전엔 바로 돌아 떨었다)");

            float t = dt, v = 1f;
            while (v > 0f && t < 1f) { v = flyer.GetHorizontalSpeed(dt, target, 1f); t += dt; }
            Assert.Less(v, 0f, "반응 지연 뒤엔 돌아온다");
            Assert.AreEqual(ChaseTurnDelay.Delay, t, 2f * dt);
        }
        finally
        {
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(target.gameObject);
        }
    }
}
}
