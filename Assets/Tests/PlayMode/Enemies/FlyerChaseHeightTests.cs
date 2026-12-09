using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Enemies;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 비행 몹이 쫓을 때 노리는 높이 — 원본 `targetY = player.y - 42`(project_test.html:4049)는 **플레이어 발 → 박쥐 아랫면** 거리다.
/// 2026-12-02까지 몸 가운데끼리 0.42로 옮겨 원본보다 높았다(기획자 "추적 중심이 왜 이렇게 위에", A안 '원본대로').
/// </summary>
public class FlyerChaseHeightTests
{
    [Test]
    public void ChaseTarget_IsPlayerFeetPlus042_PlusOwnHalfHeight()
    {
        var player = new GameObject("TestPlayer");
        var flyerGO = new GameObject("TestFlyer");
        try
        {
            player.transform.position = new Vector3(3f, 1f, 0f);
            player.AddComponent<CircleCollider2D>().radius = 0.25f;           // 플레이어 판정 키 0.5 — 발 = 0.75
            flyerGO.transform.position = new Vector3(3.5f, 2f, 0f);
            flyerGO.AddComponent<CircleCollider2D>().radius = 0.185f;          // 박쥐 판정 반지름
            var flyer = flyerGO.AddComponent<EnemyFlyerMotion>();
            Physics2D.SyncTransforms();

            float y = flyer.ChaseTargetY(player.transform);
            Assert.AreEqual(0.75f + 0.42f + 0.185f, y, 1e-3f, "발 + 0.42 = 박쥐 아랫면 → 가운데는 반지름만큼 위");
            Assert.AreEqual(0.355f, y - player.transform.position.y, 1e-3f, "몸 가운데끼리 0.355(예전 0.42)");

            // 엘리트(몸 ×1.35)는 아랫면 높이가 같고 가운데만 더 위 — 원본도 e.y(아랫면) 기준이라 같다
            flyerGO.transform.localScale = new Vector3(1.35f, 1.35f, 1f);
            Physics2D.SyncTransforms();
            Assert.AreEqual(0.75f + 0.42f + 0.185f * 1.35f, flyer.ChaseTargetY(player.transform), 1e-3f);
        }
        finally
        {
            Object.DestroyImmediate(flyerGO);
            Object.DestroyImmediate(player);
        }
    }
}
}
