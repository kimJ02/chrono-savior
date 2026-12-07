using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ChronoSavior.Characters;
using ChronoSavior.Core;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>섬영 기본 공격 베기 효과(Slash 1 · color4, 2026-10-25) — 휘두르면 나오고, 0.2초 뒤 사라진다.</summary>
public class BladeSlashVfxTests
{
    [SetUp]
    public void Setup()
    {
        ProfileService.Reset();
        GameState.Set(GameScene.Run);
        ProfileService.Current.character = CharacterId.Blade;
    }

    [TearDown]
    public void Teardown()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (go != null && go.transform.parent == null && (go.name.StartsWith("Test") || go.name == "BladeSlash"))
                Object.DestroyImmediate(go);
        ProfileService.Reset();
    }

    [Test]
    public void FrameAt_WalksThroughAllFrames()
    {
        Assert.AreEqual(0, BladeSlashVfx.FrameAt(0f, 9));
        Assert.AreEqual(4, BladeSlashVfx.FrameAt(BladeSlashVfx.Life * 0.5f, 9));
        Assert.AreEqual(8, BladeSlashVfx.FrameAt(BladeSlashVfx.Life, 9), "끝을 넘어도 마지막 프레임");
    }

    [UnityTest]
    public IEnumerator Swing_SpawnsSlash_ThenItEnds()
    {
        var go = new GameObject("TestBlade");
        go.AddComponent<CircleCollider2D>();
        go.AddComponent<Rigidbody2D>().gravityScale = 0f;
        go.AddComponent<CharacterMover2D>();
        go.AddComponent<PlayerHealth>();
        var blade = go.AddComponent<BladeCombat>();
        go.AddComponent<SpriteRenderer>();
        var vfx = go.AddComponent<BladeSlashVfx>().Equipped();
        yield return null;
        Assert.AreEqual(0, vfx.Count, "휘두르기 전엔 없다");

        typeof(BladeCombat).GetField("cdTimer", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(blade, 0.13f);
        yield return null;
        Assert.AreEqual(1, vfx.Count, "휘두르면(쿨다운이 올라가면) 하나 나온다");

        yield return new WaitForSeconds(BladeSlashVfx.Life + 0.1f);
        Assert.AreEqual(0, vfx.Count, "끝나면 사라진다");
    }

    // 2026-12-08 살수 축1 B안 — 휘두른 자리에 작은 초승달이 남고(캐릭터를 따라가지 않음) StampLife 뒤 사라진다.
    [UnityTest]
    public IEnumerator Swing_LeavesStampBehind_ThatStaysPut_ThenFades()
    {
        var go = new GameObject("TestBlade");
        go.AddComponent<CircleCollider2D>();
        go.AddComponent<Rigidbody2D>().gravityScale = 0f;
        go.AddComponent<CharacterMover2D>();
        go.AddComponent<PlayerHealth>();
        var blade = go.AddComponent<BladeCombat>();
        go.AddComponent<SpriteRenderer>();
        var vfx = go.AddComponent<BladeSlashVfx>().Equipped();
        yield return null;

        typeof(BladeCombat).GetField("cdTimer", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(blade, 0.13f);
        yield return null;
        Assert.AreEqual(1, vfx.StampCount, "휘두르면 초승달 하나가 남는다");
        var stamp = vfx.StampRenderer(0);
        Vector3 at = stamp.transform.position;
        Assert.Less(stamp.sortingOrder, go.GetComponent<SpriteRenderer>().sortingOrder + 1, "지금 베기보다 아래");

        go.transform.position += new Vector3(3f, 0f, 0f);
        yield return null;
        Assert.AreEqual(at, stamp.transform.position, "캐릭터가 움직여도 그 자리에 남는다");

        yield return new WaitForSeconds(BladeSlashVfx.StampLife + 0.1f);
        Assert.AreEqual(0, vfx.StampCount, "끝나면 사라진다");
    }

    // 2026-12-08 살수 축2 A안 — 이번 프레임에 베었고 맞은 몹이 있으면 몹마다 스파크 하나, 같은 몹은 하나만, SparkLife 뒤 사라진다.
    // 베지 않은 프레임의 피해(유물 등)엔 안 나온다.
    [UnityTest]
    public IEnumerator SwingHit_PutsOneSparkPerEnemy_OnlyOnSwingFrames()
    {
        var go = new GameObject("TestBlade");
        go.AddComponent<CircleCollider2D>();
        go.AddComponent<Rigidbody2D>().gravityScale = 0f;
        go.AddComponent<CharacterMover2D>();
        go.AddComponent<PlayerHealth>();
        var blade = go.AddComponent<BladeCombat>();
        go.AddComponent<SpriteRenderer>();
        var vfx = go.AddComponent<BladeSlashVfx>().Equipped();
        vfx.SparkFrames = TestPrefabs.BladeSlashFrames;
        var e1 = new GameObject("TestEnemy1"); e1.AddComponent<BoxCollider2D>(); e1.transform.position = new Vector3(1f, 0f, 0f);
        var e2 = new GameObject("TestEnemy2"); e2.AddComponent<BoxCollider2D>(); e2.transform.position = new Vector3(-1f, 0f, 0f);
        var cd = typeof(BladeCombat).GetField("cdTimer", BindingFlags.NonPublic | BindingFlags.Instance);
        yield return null;

        CombatEvents.RaiseEnemyDamaged(e1); // 베지 않은 프레임의 피해
        yield return null;
        Assert.AreEqual(0, vfx.SparkCount, "베지 않았으면 안 나온다");

        cd.SetValue(blade, 0.13f); // 이 프레임에 벴다
        CombatEvents.RaiseEnemyDamaged(e1);
        CombatEvents.RaiseEnemyDamaged(e2);
        CombatEvents.RaiseEnemyDamaged(e1); // 같은 몹 두 번 — 하나만
        yield return null;
        Assert.AreEqual(2, vfx.SparkCount, "맞은 몹마다 하나");

        yield return new WaitForSeconds(BladeSlashVfx.SparkLife + 0.1f);
        Assert.AreEqual(0, vfx.SparkCount, "끝나면 사라진다");
    }
}

}
