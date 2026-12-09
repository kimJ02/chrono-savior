using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Characters;
using ChronoSavior.Combat;
using ChronoSavior.Core;
using ChronoSavior.Enemies;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 살수 집중 VFX 축3 확정안(2026-12-08 사용자) — 칼선 정지·파열 7배 피해(판정, <see cref="BladeCombat"/>)와
/// 베이퍼 콘·돌진 자세·통과 칼자국(그림, <see cref="BladeFocusVfx"/>). 시간을 흘리지 않고 리플렉션·직접 호출로 검증한다(BladeCombatTests 관례).
/// </summary>
public class BladeFocusTests
{
    const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

    class TestBossMarker : MonoBehaviour, ICrowdControlImmune { }

    [SetUp]
    public void Setup()
    {
        ProfileService.Reset();
        CombatModifiers.Reset();
        GameState.Set(GameScene.Run);
    }

    [TearDown]
    public void Teardown()
    {
        ProfileService.Reset();
        CombatModifiers.Reset();
        GameState.Reset();
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            if (go != null && (go.name.StartsWith("Test") || go.name == "BladeFocusFx")) Object.DestroyImmediate(go);
    }

    static Texture2D tex;
    static Sprite Px(int w, int h) => Sprite.Create(tex != null ? tex : (tex = new Texture2D(16, 16)), new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 128f);

    static GameObject NewBlade(Vector3 pos)
    {
        var go = new GameObject("TestBlade");
        go.layer = LayerMask.NameToLayer("Player");
        go.transform.position = pos;
        go.AddComponent<SpriteRenderer>().sprite = Px(4, 4);
        go.AddComponent<CircleCollider2D>().radius = 0.5f;
        go.AddComponent<Rigidbody2D>().gravityScale = 0f;
        go.AddComponent<CharacterMover2D>();
        go.AddComponent<BladeCombat>();
        return go;
    }

    static GameObject NewEnemy(Vector3 pos)
    {
        var go = new GameObject("TestEnemy");
        go.layer = LayerMask.NameToLayer("Enemy");
        go.tag = "Enemy";
        go.transform.position = pos;
        go.AddComponent<SpriteRenderer>().sprite = Px(4, 4);
        go.AddComponent<CircleCollider2D>().radius = 0.5f;
        go.AddComponent<EnemyMove>();
        go.AddComponent<EnemyHealth>();
        go.GetComponent<Rigidbody2D>().gravityScale = 0f;
        typeof(EnemyMove).GetField("spawnProtectTimer", Private).SetValue(go.GetComponent<EnemyMove>(), 0f);
        return go;
    }

    static void SetTrail(BladeCombat blade, params Vector2[] pts)
    {
        var list = (List<Vector2>)typeof(BladeCombat).GetField("trailPts", Private).GetValue(blade);
        list.Clear(); list.AddRange(pts);
        typeof(BladeCombat).GetField("trailT", Private).SetValue(blade, 1f);
    }

    static void SetFacing(GameObject blade, int f) =>
        typeof(CharacterMover2D).GetField("<Facing>k__BackingField", Private).SetValue(blade.GetComponent<CharacterMover2D>(), f);

    /// <summary>
    /// 2026-12-09 최적화 10·11번 — 궤적 접촉 판정(사각형 쿼리 한 번 + 몹별 거리 계산)이 예전 "궤적 점마다 OverlapCircleAll"과
    /// 같은 몹을 고르는지 대조한다. 원(무작위)·비균일 배율 원·중심이 어긋난 원·사각형·트리거를 섞고, 몹당 한 번·처음 닿는 점 순서인지도 본다.
    /// </summary>
    [Test]
    public void TrailTouches_MatchPerPointOverlapCircle()
    {
        var blade = NewBlade(new Vector3(-20f, 0.5f, 0f)).GetComponent<BladeCombat>();
        var rnd = new System.Random(11);
        for (int i = 0; i < 60; i++)
            NewEnemy(new Vector3((float)rnd.NextDouble() * 16f - 8f, (float)rnd.NextDouble() * 5f - 1f, 0f));
        var stretched = NewEnemy(new Vector3(-3f, 3.4f, 0f)); stretched.transform.localScale = new Vector3(2.5f, 0.6f, 1f);
        var offset = NewEnemy(new Vector3(2f, -2.2f, 0f)); offset.GetComponent<CircleCollider2D>().offset = new Vector2(0.4f, 0.7f);
        var box = new GameObject("TestBoxEnemy") { tag = "Enemy", layer = LayerMask.NameToLayer("Enemy") }; // 원이 아닌 몸(보스 등)
        box.transform.position = new Vector3(5f, 3.3f, 0f); box.AddComponent<BoxCollider2D>().size = new Vector2(1.2f, 0.5f);
        var trigger = NewEnemy(new Vector3(-6f, 0f, 0f)); trigger.GetComponent<CircleCollider2D>().isTrigger = true;
        Physics2D.SyncTransforms();

        var pts = new Vector2[240];
        for (int i = 0; i < pts.Length; i++) pts[i] = new Vector2(-9f + i * 0.075f, 1.5f + Mathf.Sin(i * 0.11f) * 2.2f);
        SetTrail(blade, pts);
        var collect = typeof(BladeCombat).GetMethod("CollectTrailTouches", Private);
        foreach (float r in new[] { 0.34f, 0.442f * 1.7f })
        {
            var expected = new List<Collider2D>();
            foreach (var pt in pts)
                foreach (var c in Physics2D.OverlapCircleAll(pt, r, blade.enemyMask))
                    if (c.CompareTag("Enemy") && !expected.Contains(c)) expected.Add(c);
            var got = new List<Collider2D>();
            collect.Invoke(blade, new object[] { r, got, false });
            Assert.Greater(expected.Count, 5, "전제: 궤적에 몹이 여럿 닿는다");
            CollectionAssert.AreEquivalent(expected, got, $"반경 {r}: 예전 점마다 검사와 같은 몹");
            Assert.AreEqual(got.Count, new HashSet<Collider2D>(got).Count, "몹당 한 번");
            // 처음 닿는 점 순서 — 예전 순회에서 처음 나온 점 번호가 커지지 않는다
            int FirstPoint(Collider2D c) { for (int i = 0; i < pts.Length; i++) foreach (var h in Physics2D.OverlapCircleAll(pts[i], r, blade.enemyMask)) if (h == c) return i; return -1; }
            for (int i = 1; i < got.Count; i++) Assert.LessOrEqual(FirstPoint(got[i - 1]), FirstPoint(got[i]), "처음 닿는 점 순서");
        }
    }

    /// <summary>칼선에 닿은 몹은 멈추고(보스 제외), 4층 파열 때 평타 7대분을 받고 풀린다.</summary>
    [Test]
    public void Stasis_FreezesOnTrail_BossImmune_RipDealsSevenSpinsAndReleases()
    {
        ProfileService.Current.bladeBranch = BladeBranch.Focus;
        ProfileService.Current.bladeTier = 4;
        var blade = NewBlade(new Vector3(-3f, 0.5f, 0f)).GetComponent<BladeCombat>();
        var mob = NewEnemy(new Vector3(1f, 0.5f, 0f));
        var boss = NewEnemy(new Vector3(2f, 0.5f, 0f)); boss.AddComponent<TestBossMarker>();
        var health = mob.GetComponent<EnemyHealth>(); health.SetMaxHp(100000f);
        Physics2D.SyncTransforms();
        SetTrail(blade, new Vector2(1f, 0.5f), new Vector2(2f, 0.5f));

        typeof(BladeCombat).GetMethod("UpdateStasisCatch", Private).Invoke(blade, null);
        Assert.IsTrue(mob.GetComponent<EnemyMove>().InStasis, "칼선 위 몹은 멈춘다");
        Assert.IsFalse(boss.GetComponent<EnemyMove>().InStasis, "보스(이동 제한 면역)는 안 멈춘다");
        mob.GetComponent<EnemyMove>().ApplyKnockback(5f);
        Assert.AreEqual(0f, (float)typeof(EnemyMove).GetField("knockbackX", Private).GetValue(mob.GetComponent<EnemyMove>()), "멈춘 몹은 넉백도 안 받는다");

        var p = ProfileService.Current;
        float speedRatio = (float)typeof(BladeCombat).GetMethod("CurrentSpeedRatio", Private).Invoke(blade, null);
        float speedMult = (float)typeof(BladeCombat).GetMethod("SpeedDamageMultiplier", Private).Invoke(blade, new object[] { speedRatio });
        float expected = PlayerStatCalculator.ComputeAtk(p) * 0.42f * speedMult * 7f;
        float before = health.CurrentHp;
        typeof(BladeCombat).GetMethod("RipTrail", Private).Invoke(blade, null);
        float taken = before - health.CurrentHp;
        // 피해 굴림 편차(DamageCalculator.VarianceMin~Max)·치명타·반올림을 감안한 범위
        Assert.GreaterOrEqual(taken, expected * DamageCalculator.VarianceMin - 1f, "평타(회전베기 0.42) 7대분");
        Assert.LessOrEqual(taken, expected * DamageCalculator.VarianceMax * DamageCalculator.CritMultiplier + 1f, "치명타여도 한 번만");
        Assert.IsFalse(mob.GetComponent<EnemyMove>().InStasis, "파열 뒤엔 다시 움직인다");
    }

    /// <summary>멈춘 몹이 파열로 죽으면 처치 알림(그림이 흰색으로 터뜨린다).</summary>
    [Test]
    public void Stasis_KillByRip_RaisesShattered_AndVfxBursts()
    {
        ProfileService.Current.bladeBranch = BladeBranch.Focus;
        ProfileService.Current.bladeTier = 5;
        var go = NewBlade(new Vector3(-3f, 0.5f, 0f));
        var blade = go.GetComponent<BladeCombat>();
        var vfx = go.AddComponent<BladeVfx>();
        vfx.GhostMaterial = TestPrefabs.SpriteFlash;
        var mob = NewEnemy(new Vector3(1f, 0.5f, 0f));
        mob.GetComponent<EnemyHealth>().SetMaxHp(0.01f);
        Physics2D.SyncTransforms();
        SetTrail(blade, new Vector2(0.5f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1.5f, 0.5f));
        typeof(BladeCombat).GetMethod("UpdateStasisCatch", Private).Invoke(blade, null);
        GameObject shattered = null;
        blade.StasisShattered += e => shattered = e;
        typeof(BladeCombat).GetMethod("RipTrail", Private).Invoke(blade, null);
        Assert.AreEqual(mob, shattered, "파열로 죽은 멈춘 몹");
        Assert.AreEqual(1, vfx.Focus.BurstCount, "흰 폭발 하나");
        Assert.AreEqual(1, vfx.Focus.RipCount, "칼선 파열 그림 하나");
    }

    /// <summary>2026-12-09 렉 최적화 27번 — 처치 폭발 조각 그림은 몹 그림마다 한 번만 만든다(예전엔 폭발마다 6~8개를 만들고 지우지 않았다).</summary>
    [Test]
    public void Shatter_ReusesChunkSprites_ForTheSameEnemySprite()
    {
        var go = NewBlade(Vector3.zero);
        var fx = new BladeFocusVfx(go.GetComponent<BladeCombat>(), go.GetComponent<SpriteRenderer>(), () => TestPrefabs.SpriteFlash);
        var mob = new GameObject("TestEnemy");
        mob.AddComponent<SpriteRenderer>().sprite = Px(12, 12);
        fx.OnShattered(mob);
        int sets = BladeFocusVfx.CachedCellSpriteSets;
        int sprites = Resources.FindObjectsOfTypeAll<Sprite>().Length;
        for (int i = 0; i < 20; i++) fx.OnShattered(mob);
        Assert.AreEqual(20 + 1, fx.BurstCount, "폭발은 매번 생긴다");
        Assert.AreEqual(sets, BladeFocusVfx.CachedCellSpriteSets, "같은 몹 그림은 조각 그림을 다시 만들지 않는다");
        Assert.AreEqual(sprites, Resources.FindObjectsOfTypeAll<Sprite>().Length, "폭발마다 스프라이트가 쌓이지 않는다");
        Object.Destroy(mob);
    }

    /// <summary>
    /// 2026-12-09 렉 최적화 25·26번 — 칼선 찢어짐의 1px 줄들은 줄마다 오브젝트가 아니라 정렬 순서마다 메시 한 장에 모아 그린다.
    /// (옛 방식과 그래픽 배치로 그려 비교해 화소 차이 0을 확인했다 — 여기선 구조만 본다.)
    /// </summary>
    [Test]
    public void Rip_DrawsRowsIntoAFewMeshes_NotOneObjectPerRow()
    {
        var go = NewBlade(Vector3.zero);
        var blade = go.GetComponent<BladeCombat>();
        var fx = new BladeFocusVfx(blade, go.GetComponent<SpriteRenderer>(), () => TestPrefabs.SpriteFlash);
        var pts = new List<Vector2>(); for (float x = 0; x <= 7f; x += 0.25f) pts.Add(new Vector2(x, Mathf.Sin(x) * 0.3f));
        fx.OnRip(pts);
        for (int i = 0; i < 3; i++) fx.Refresh(1 / 30f);
        Assert.Greater(fx.QuadCount, 100, "찢어짐은 줄(사각형) 수백 개로 그린다");
        Assert.That(fx.QuadLayerCount, Is.InRange(1, 4), "그래도 켜진 메시는 정렬 순서 수만큼뿐");
        var pool = (List<SpriteRenderer>)typeof(BladeFocusVfx).GetField("pool", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(fx);
        Assert.AreEqual(0, pool.Count(r => r != null && r.gameObject.activeSelf), "단색 사각형에 SpriteRenderer를 쓰지 않는다");
        fx.HideAll();
        Assert.AreEqual(0, fx.QuadLayerCount, "숨기면 메시도 꺼진다");
    }

    /// <summary>베이퍼 콘: 같은 방향 전속 0.35초 뒤에 나타나고, 돌아서는 중·감속 중엔 바로 꺼진다.</summary>
    [Test]
    public void Vapor_AppearsAfterSustainedRun_OffWhenTurningOrBraking()
    {
        var go = NewBlade(Vector3.zero);
        var blade = go.GetComponent<BladeCombat>();
        var rb = go.GetComponent<Rigidbody2D>();
        var fx = new BladeFocusVfx(blade, go.GetComponent<SpriteRenderer>(), () => TestPrefabs.SpriteFlash);
        typeof(BladeCombat).GetField("focusT", Private).SetValue(blade, 5f);
        SetFacing(go, 1);
        rb.linearVelocity = new Vector2(8f, 0f);
        fx.Refresh(0.2f);
        Assert.AreEqual(0f, fx.VaporGain, 1e-4f, "막 달리기 시작하면 아직 없다");
        for (int i = 0; i < 10; i++) fx.Refresh(0.05f);
        Assert.Greater(fx.VaporGain, 0.9f, "0.35초 넘게 같은 방향 전속이면 보인다");

        SetFacing(go, -1); // 돌아서는 중(바라보는 방향 ≠ 이동 방향)
        fx.Refresh(0.016f);
        Assert.AreEqual(0f, fx.VaporGain, 1e-4f, "돌아서는 순간 바로 꺼진다");

        SetFacing(go, 1);
        for (int i = 0; i < 12; i++) fx.Refresh(0.05f);
        Assert.Greater(fx.VaporGain, 0.9f);
        rb.linearVelocity = new Vector2(7f, 0f); // 감속
        fx.Refresh(0.016f);
        Assert.AreEqual(0f, fx.VaporGain, 1e-4f, "감속하면 바로 꺼진다");
    }

    /// <summary>돌진 자세: 집중 돌진 중엔 공격 그림, 적을 지나치면 칼자국 하나·흰 번쩍임은 몹마다 집중 한 번에 처음만.</summary>
    [Test]
    public void Dash_UsesAttackPose_PassLeavesSlash_FlashOncePerEnemy()
    {
        var go = NewBlade(Vector3.zero);
        var frames = new Sprite[6]; for (int i = 0; i < 6; i++) frames[i] = Px(4 + i, 4);
        var atk = ScriptableObject.CreateInstance<SpriteFlipbook>(); atk.frames = frames;
        var idle = ScriptableObject.CreateInstance<SpriteFlipbook>(); idle.frames = new[] { Px(3, 3) };
        var set = ScriptableObject.CreateInstance<CharacterAnimSet>(); set.idle = idle; set.move = idle; set.attacks = new[] { atk };
        var flip = go.AddComponent<CharacterFlipbook>(); flip.SetAnimSet(set);
        var blade = go.GetComponent<BladeCombat>();
        var rb = go.GetComponent<Rigidbody2D>();
        var fx = new BladeFocusVfx(blade, go.GetComponent<SpriteRenderer>(), () => TestPrefabs.SpriteFlash);
        typeof(BladeCombat).GetField("focusT", Private).SetValue(blade, 5f);
        rb.linearVelocity = new Vector2(8f, 0f);

        fx.Refresh(0.016f);
        Assert.IsTrue(fx.DashPoseOn);
        Assert.AreEqual(frames[4], flip.FrameOverride, "출발은 웅크린 그림5");
        for (int i = 0; i < 3; i++) fx.Refresh(1 / 30f);
        Assert.AreEqual(frames[2], flip.FrameOverride, "돌진 중엔 앞으로 숙인 그림3");

        var mob = NewEnemy(go.transform.position);
        Physics2D.SyncTransforms();
        fx.Refresh(1 / 30f);
        Assert.AreEqual(1, fx.SlashCount, "지나친 적에 칼자국");
        Assert.AreEqual(1, fx.PassFlashCount, "흰 번쩍임 한 번");
        Assert.AreEqual(frames[3], flip.FrameOverride, "지나치는 순간 크게 베는 그림4");

        mob.transform.position = new Vector3(20f, 0.5f, 0f); Physics2D.SyncTransforms();
        for (int i = 0; i < 8; i++) fx.Refresh(1 / 30f);
        mob.transform.position = go.transform.position; Physics2D.SyncTransforms();
        fx.Refresh(1 / 30f);
        Assert.AreEqual(1, fx.PassFlashCount, "같은 집중 안에서 다시 지나쳐도 번쩍임은 처음 한 번만");

        typeof(BladeCombat).GetField("focusT", Private).SetValue(blade, 0f);
        fx.Refresh(1 / 30f);
        Assert.IsFalse(fx.DashPoseOn);
        Assert.IsNull(flip.FrameOverride, "집중이 끝나면 원래 자세로");
    }

    [Test]
    public void Sheets_SliceIntoAllFrames_DespiteTransparentMargins()
    {
        // textureRect(투명 여백을 잘라 낸 사각형)로 자르면 베이퍼가 18칸이 아니라 10칸이 돼 콘이 안 나왔다(2026-12-08 인게임 캡처에서 발견)
        Assert.AreEqual(18, BladeFocusVfx.VaporFrameCount, "베이퍼 콘 시트 72×36 × 6프레임 × 3단계");
        Assert.AreEqual(13, BladeFocusVfx.SlashFrameCount, "칼자국 시트 32×18 × 13프레임");
    }
}
}
