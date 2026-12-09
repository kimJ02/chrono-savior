using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Combat;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 2026-12-09 렉 최적화 13번 — 공용 빌림 범위 질의. `OverlapCircleAll`과 같은 콜라이더를 돌려주고(레이어·트리거 포함),
/// 질의 안에서 질의를 또 불러도(피해 → 처치 → 유물) 서로 다른 목록이라 순회 중인 결과가 덮어써지지 않는다.
/// </summary>
public class PhysicsQueryTests
{
    [TearDown]
    public void Teardown()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            if (go != null && go.name.StartsWith("TestPQ")) Object.DestroyImmediate(go);
    }

    static Collider2D NewCircle(Vector2 pos, int layer, bool trigger = false)
    {
        var go = new GameObject("TestPQ") { layer = layer };
        go.transform.position = pos;
        var c = go.AddComponent<CircleCollider2D>();
        c.radius = 0.3f; c.isTrigger = trigger;
        return c;
    }

    [Test]
    public void Circle_MatchesOverlapCircleAll_AndIsReentrant()
    {
        int enemy = LayerMask.NameToLayer("Enemy"), ground = LayerMask.NameToLayer("Ground");
        var a = NewCircle(new Vector2(0f, 0f), enemy);
        var b = NewCircle(new Vector2(0.5f, 0f), ground);
        var t = NewCircle(new Vector2(-0.5f, 0f), enemy, trigger: true);
        NewCircle(new Vector2(5f, 0f), enemy); // 범위 밖
        Physics2D.SyncTransforms();

        foreach (int mask in new[] { Physics2D.DefaultRaycastLayers, 1 << enemy })
        {
            var outer = PhysicsQuery.Circle(Vector2.zero, 1f, mask);
            CollectionAssert.AreEquivalent(Physics2D.OverlapCircleAll(Vector2.zero, 1f, mask), outer, "OverlapCircleAll과 같은 조건");
            var snapshot = outer.ToArray();

            var inner = PhysicsQuery.Circle(new Vector2(5f, 0f), 0.5f, mask); // 순회 중 다른 질의(재진입)
            Assert.AreNotSame(outer, inner, "빌린 목록끼리는 서로 다르다");
            CollectionAssert.AreEqual(snapshot, outer, "안쪽 질의가 바깥 결과를 덮어쓰지 않는다");
            PhysicsQuery.Release(inner);
            PhysicsQuery.Release(outer);
            Assert.AreEqual(0, outer.Count, "돌려준 목록은 비운다");
        }
        Assert.Contains(t, PhysicsQuery.Circle(Vector2.zero, 1f), "트리거는 Physics2D.queriesHitTriggers를 따른다(기본 켜짐)");
        Assert.Contains(a, PhysicsQuery.Circle(Vector2.zero, 1f, 1 << enemy));
        CollectionAssert.DoesNotContain(PhysicsQuery.Circle(Vector2.zero, 1f, 1 << enemy), b, "레이어 마스크");
    }
}
}
