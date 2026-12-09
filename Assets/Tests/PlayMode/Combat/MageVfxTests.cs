using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ChronoSavior.Combat;
using ChronoSavior.Core;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 마법사 이펙트 그림(2026-11-07 VFX 스프린트 3단계) — 그림만 얹고 판정은 그대로인지, 크기는 정수 배율인지, 수명이 효과를 따라가는지.
/// 그림을 보는 검사는 팩을 안 가져온 클론에선 '미설치로 생략'(Inconclusive). 차지 오라·탄 그림은 `MageChargeVfxTests`.
/// </summary>
public class MageVfxTests
{
    [SetUp]
    public void Setup() => ProfileService.Reset();

    [TearDown]
    public void Teardown()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            if (go != null && go.transform.parent == null && (go.name.StartsWith("Test") || go.name.StartsWith("Vfx_") || go.name == "FireTrailZone" || go.name == "PathFlame" || go.name == "RangeRing"))
                Object.Destroy(go);
        GravityWellZone.ClearAllForTests();
        RunTransient.Reset();
        ProfileService.Reset();
    }

    static void AssumeInstalled(string key) =>
        Assume.That(VfxFrames.Has(key), "이펙트 팩을 안 가져온 클론 — 미설치로 생략(메뉴 ChronoSavior/VFX 팩 가져오기)");


    /// <summary>바닥 불꽃: 늦게 점화(처음엔 안 보임) → 밑동은 바닥에 붙은 채 솟고 → 끝에 사그라들어 사라진다.</summary>
    [UnityTest]
    public IEnumerator PathFlame_IgnitesFromTheGround_ThenDiesDown()
    {
        AssumeInstalled(VfxKeys.MageFireTrail);
        var f = PathFlame.Ignite(new Vector2(4f, 0f), 0.1f, 0.8f);
        Assert.IsNotNull(f);
        var sr = f.GetComponent<SpriteRenderer>();
        Assert.IsFalse(sr.enabled, "점화 전엔 안 보인다");
        yield return new WaitForSeconds(0.1f + PathFlame.IgniteTime + 0.05f);
        Assert.IsTrue(sr.enabled);
        Assert.AreEqual(1f, f.Grow, 1e-3f, "다 솟았다");
        Assert.AreEqual(0f, sr.bounds.min.y, 0.03f, "밑동은 바닥에");
        yield return new WaitForSeconds(0.8f);
        Assert.IsTrue(f == null, "사그라들어 사라진다");
    }

    /// <summary>바닥 불꽃 모양은 5종을 섞는다(그림이 모두 들어와 있어야).</summary>
    [Test]
    public void PathFlame_ShapesAreAllInstalled()
    {
        AssumeInstalled(VfxKeys.MageFireTrail);
        foreach (var k in PathFlame.Shapes) Assert.IsTrue(VfxFrames.Has(k), k);
    }

    /// <summary>
    /// 화염 폭발(2026-12-02 "범위는 얇은 원 대신 범위 안의 작은 폭발"): 가운데 폭발 + 판정 원 안에 작은 폭발이 흩뿌려진다, 전부 공통 도트 배율,
    /// 얇은 판정 고리는 없다, 끝나면 다 사라진다.
    /// </summary>
    [UnityTest]
    public IEnumerator FireExplosion_FillsRangeWithScatter_NoRing()
    {
        AssumeInstalled(VfxKeys.MageFireExplosion);
        AssumeInstalled(VfxKeys.MageFireExplosionSmall);
        AssumeInstalled(VfxKeys.MageFireExplosionT5);
        var at = new Vector2(6f, 1f);
        float r = MageSpecConfig.FireExplosionRadius(5);
        int n = MageSkillEffects.FireScatterCount(r);
        Assert.Greater(n, 0, "5단계 범위는 흩뿌림이 있다");
        MageSkillEffects.SpawnFireExplosion(at, 5, 1f, Vector2.zero, 1);
        Assert.IsNull(GameObject.Find("RangeRing"), "얇은 판정 고리는 없다");
        yield return new WaitForSeconds(0.04f + n * MageSkillEffects.FireScatterStagger + 0.05f);
        var main = System.Array.FindAll(Object.FindObjectsByType<VfxPlayer>(FindObjectsSortMode.None), p => p.name == "Vfx_mage_fire_explosion_t5");
        var small = System.Array.FindAll(Object.FindObjectsByType<VfxPlayer>(FindObjectsSortMode.None), p => p.name == "Vfx_mage_fire_explosion_small");
        Assert.AreEqual(1, main.Length, "가운데 폭발 하나(5단계 = 불꽃 고리)");
        Assert.AreEqual(n, small.Length, "흩뿌림은 작은 폭발");
        var all = new System.Collections.Generic.List<VfxPlayer>(main); all.AddRange(small);
        foreach (var v in all)
        {
            Assert.AreEqual(DotScale.Value, v.transform.localScale.x, 1e-4f, "공통 도트 배율(늘리지 않는다)");
            Assert.LessOrEqual(Vector2.Distance(at, v.transform.position), r, "판정 원 안");
        }
        Assert.LessOrEqual(n, MageSkillEffects.FireScatterMax, "최대 개수 안");
        // 연사: 여러 번 터져도 화면 전체 흩뿌림은 상한을 넘지 않는다
        for (int k = 0; k < 4; k++) MageSkillEffects.SpawnFireExplosion(at + new Vector2(k * 0.3f, 0f), 5, 1f, Vector2.zero, 1);
        yield return new WaitForSeconds(0.04f + n * MageSkillEffects.FireScatterStagger + 0.05f);
        Assert.LessOrEqual(MageSkillEffects.LiveScatterCount, MageSkillEffects.FireScatterLiveCap, "동시 흩뿌림 상한");
        yield return new WaitForSeconds(VfxFrames.Get(VfxKeys.MageFireExplosion).Length / MageSkillEffects.ExplosionFps + 0.3f);
        Assert.AreEqual(0, System.Array.FindAll(Object.FindObjectsByType<VfxPlayer>(FindObjectsSortMode.None), p => p != null && p.name.StartsWith("Vfx_mage_fire_explosion")).Length, "한 번 재생하고 사라진다");
    }

    /// <summary>성장은 모양으로(2026-12-02 사용자 '나'안): 1~2단계 작은 폭발 → 3~4단계 큰 폭발 → 5단계 불꽃 고리.</summary>
    [Test]
    public void FireExplosion_ShapeChangesWithTier()
    {
        Assert.AreEqual(VfxKeys.MageFireExplosionSmall, MageSkillEffects.FireExplosionKey(1));
        Assert.AreEqual(VfxKeys.MageFireExplosionSmall, MageSkillEffects.FireExplosionKey(2));
        Assert.AreEqual(VfxKeys.MageFireExplosion, MageSkillEffects.FireExplosionKey(3));
        Assert.AreEqual(VfxKeys.MageFireExplosion, MageSkillEffects.FireExplosionKey(4));
        Assert.AreEqual(VfxKeys.MageFireExplosionT5, MageSkillEffects.FireExplosionKey(5));
    }

    [Test]
    public void WellOrb_SmallThenLarge_AndFadesAtTheEnd()
    {
        Assert.AreEqual(VfxKeys.MageGravityOrbSmall, GravityVortexVfx.KeyFor(1));
        Assert.AreEqual(VfxKeys.MageGravityOrbSmall, GravityVortexVfx.KeyFor(2));
        Assert.AreEqual(VfxKeys.MageGravityOrbLarge, GravityVortexVfx.KeyFor(3));
        Assert.Less(GravityVortexVfx.DiameterFor(1), GravityVortexVfx.DiameterFor(5));
        Assert.AreEqual(1f, GravityVortexVfx.AlphaAt(2f));
        Assert.AreEqual(0f, GravityVortexVfx.AlphaAt(0f));
    }

    /// <summary>중력탄이 터지면: 착탄 폭발(정수 배율)이 한 번, 중력장엔 구체가 1배로 나타나 중첩만큼 부드럽게 커지고, 폭발이 끝나도 남는다.</summary>
    [UnityTest]
    public IEnumerator GravityImpact_ShowsBurst_AndAnOrbThatGrowsWithStacks()
    {
        AssumeInstalled(VfxKeys.MageGravityOrbLarge);
        var pos = new Vector2(5f, 1.5f);
        MageSkillEffects.DetonateGravityOrb(pos, 2, 0f, 1);
        var burst = GameObject.Find("Vfx_mage_gravity_explosion");
        Assert.IsNotNull(burst, "착탄 폭발 그림");
        Assert.AreEqual(DotScale.Value, burst.transform.localScale.x, 1e-4f, "공통 도트 배율");

        var well = GravityWellZone.Active[0];
        var orb = well.GetComponentInChildren<GravityVortexVfx>();
        Assert.IsNotNull(orb, "중력장에 구체 그림");
        Assert.AreEqual(VfxKeys.MageGravityOrbSmall, orb.ShownKey, "착탄 땐 작은 구체(중력탄과 같은 크기)");
        Assert.AreEqual(DotScale.Value, orb.transform.lossyScale.x, 1e-4f, "공통 도트 배율");
        Assert.AreEqual(GravityVortexVfx.SortingOrder, orb.GetComponent<SpriteRenderer>().sortingOrder);

        MageSkillEffects.DetonateGravityOrb(pos, 2, 0f, 1); // 같은 자리 — 중첩
        Assert.Greater(well.Stack, 1);
        yield return new WaitForSeconds(0.8f);
        Assert.AreEqual(GravityVortexVfx.KeyFor(well.Stack), orb.ShownKey, "중첩이 늘면 큰 구체로");
        Assert.IsTrue(orb != null && orb.GetComponent<SpriteRenderer>().color.a > 0.9f, "폭발이 끝나도 남아 보인다");
    }

    /// <summary>대붕괴: 중력점마다 붕괴 폭발 그림(가시 충격 고리, 정수 배율). 원본의 보라 원판·선 고리는 2026-11-09 사용자 결정으로 그리지 않는다.</summary>
    [Test]
    public void Collapse_ShowsBurstPerWell()
    {
        AssumeInstalled(VfxKeys.MageCollapseExplosion);
        GravityWellZone.SpawnOrMerge(new Vector2(3f, 1f), 3, 0f); // 3차부터 중력점 3개까지
        GravityWellZone.SpawnOrMerge(new Vector2(6f, 1f), 3, 0f);
        Assert.AreEqual(2, GravityWellZone.Active.Count);
        MageSkillEffects.GravityCollapse(3, new Vector2(4.5f, 1f), 1, null);
        var bursts = System.Array.FindAll(Object.FindObjectsByType<VfxPlayer>(FindObjectsSortMode.None), p => p.name == "Vfx_mage_collapse_explosion");
        Assert.AreEqual(2, bursts.Length, "중력점마다 하나");
        foreach (var b in bursts) Assert.AreEqual(DotScale.Value, b.transform.localScale.x, 1e-4f, "공통 도트 배율");
    }

    /// <summary>중첩되면: 구체가 한 번 부풀고(펄스), "중첩 xN" 글씨를 띄워 달라고 알린다(전투 HUD가 그린다).</summary>
    [Test]
    public void Merge_PulsesOrb_AndAsksForStackPopup()
    {
        AssumeInstalled(VfxKeys.MageGravityOrbLarge);
        string popup = null;
        CombatEvents.PopupRequested += (pos, text, color, size) => { if (text.StartsWith("중첩")) popup = text; }; // 피해 숫자도 같은 통로라 중첩 글씨만
        try
        {
            var well = GravityWellZone.SpawnOrMerge(new Vector2(5f, 1.5f), 2, 0f);
            var orb = well.GetComponentInChildren<GravityVortexVfx>();
            Assert.IsNull(popup, "처음 생길 땐 글씨 없음");
            GravityWellZone.SpawnOrMerge(new Vector2(5.2f, 1.5f), 2, 1f); // 완충탄 → +3
            Assert.AreEqual("중첩 x" + well.Stack, popup);
            Assert.IsNotNull(GameObject.Find("RangeRing"), "커진 범위가 고리로 한 번 퍼진다");
        }
        finally { CombatEvents.Reset(); }
    }

    /// <summary>중력탄이 적을 맞히면 그 적 자리에 보라 충격이 튄다.</summary>
    [Test]
    public void GravityImpact_SparksOnEachHitEnemy()
    {
        AssumeInstalled(VfxKeys.MageGravitySpark);
        NewEnemy(new Vector3(5.3f, 1.5f, 0f));
        Physics2D.SyncTransforms();
        int hits = MageSkillEffects.DetonateGravityOrb(new Vector2(5f, 1.5f), 2, 0f, 1);
        Assert.AreEqual(1, hits);
        Assert.IsNotNull(GameObject.Find("Vfx_mage_gravity_spark"), "맞은 적 자리에 보라 충격");
    }

    /// <summary>화염 폭발이 적을 맞히면 그 적 자리에 주황 충격이 튄다(2026-12-02 타격감 '가'안).</summary>
    [Test]
    public void FireExplosion_SparksOnEachHitEnemy()
    {
        AssumeInstalled(VfxKeys.MageFireSpark);
        NewEnemy(new Vector3(5.3f, 1.5f, 0f));
        Physics2D.SyncTransforms();
        Assert.IsTrue(MageSkillEffects.SpawnFireExplosion(new Vector2(5f, 1.5f), 3, 1f, Vector2.zero, 1));
        Assert.IsNotNull(GameObject.Find("Vfx_mage_fire_spark"), "맞은 적 자리에 주황 충격");
    }

    /// <summary>화염 돌진(2026-12-02 사용자 "뒤 불줄기 없애고 앞에만"): 몸 뒤 분사·출발 분출은 없고, 도착하면 큰 화염 폭발(몸 뒤).</summary>
    [UnityTest]
    public IEnumerator FireDash_NoFireBehindBody_LandsWithExplosion()
    {
        AssumeInstalled(VfxKeys.MageFireExplosion);
        FireDashVfx.Play(new Vector2(3f, 1f), new Vector2(6f, 1f), 0.1f, new System.Collections.Generic.List<Vector2>(), 1f);
        Assert.IsNull(GameObject.Find("Vfx_mage_dash_puff"), "뒤로 뿜는 출발 분출 없음");
        Assert.IsNull(GameObject.Find("Vfx_mage_fire_projectile"), "몸 뒤 분사 없음");
        foreach (var p in Object.FindObjectsByType<VfxPlayer>(FindObjectsSortMode.None))
            if (p != null && p.name.StartsWith("Vfx_mage_dash")) Assert.Greater(p.transform.position.x, 3f, $"{p.name}: 불은 진행 방향 앞에만");
        yield return new WaitForSeconds(0.2f);
        var land = GameObject.Find("Vfx_mage_fire_explosion");
        Assert.IsNotNull(land, "도착 화염 폭발");
        Assert.AreEqual(FireDashVfx.BehindBodyOrder, land.GetComponent<SpriteRenderer>().sortingOrder, "도착 폭발도 몸 뒤");
    }

    /// <summary>화염 돌진(2026-12-02 '나'안): 몸 앞으로 불줄기와 앞끝 불덩이를 뿜고, 몸(진행 방향 앞)에 붙어 따라간다.</summary>
    [UnityTest]
    public IEnumerator FireDash_BreathesFireForward()
    {
        AssumeInstalled(VfxKeys.MageDashBreath);
        AssumeInstalled(VfxKeys.MageDashBreathHead);
        FireDashVfx.Play(new Vector2(3f, 1f), new Vector2(6f, 1f), 0.2f, null, 0f);
        var breath = GameObject.Find("Vfx_mage_dash_breath");
        var head = GameObject.Find("Vfx_mage_dash_breath_head");
        Assert.IsNotNull(breath, "앞으로 뿜는 불줄기");
        Assert.IsNotNull(head, "불줄기 앞끝 불덩이");
        Assert.AreEqual(FireDashVfx.SortingOrder, breath.GetComponent<SpriteRenderer>().sortingOrder, "불줄기는 몸 앞");
        Assert.Greater(breath.transform.position.x, 3f, "진행 방향(오른쪽) 앞에 있다");
        Assert.Greater(head.transform.position.x, breath.transform.position.x, "불덩이는 불줄기보다 더 앞");
        float x0 = breath.transform.position.x;
        yield return new WaitForSeconds(0.1f);
        Assert.Greater(breath.transform.position.x, x0 + 0.5f, "몸을 따라 앞으로 간다");
    }

    /// <summary>화염 폭발로 적이 죽으면 그 자리에 해골 연기, 살아남으면 없다(2026-12-02 처치 보상 '다'안).</summary>
    [Test]
    public void FireExplosion_SkullPuffOnlyOnKill()
    {
        AssumeInstalled(VfxKeys.MageFireKill);
        NewEnemy(new Vector3(5.3f, 1.5f, 0f));
        Physics2D.SyncTransforms();
        MageSkillEffects.SpawnFireExplosion(new Vector2(5f, 1.5f), 3, 1f, Vector2.zero, 1);
        Assert.IsNull(GameObject.Find("Vfx_mage_fire_kill"), "살아남으면 해골 없음");
        var weak = GameObject.Find("TestEnemy").GetComponent<ChronoSavior.Enemies.EnemyHealth>();
        weak.SetMaxHp(1f);
        MageSkillEffects.SpawnFireExplosion(new Vector2(5f, 1.5f), 3, 1f, Vector2.zero, 1);
        Assert.IsNotNull(GameObject.Find("Vfx_mage_fire_kill"), "죽은 자리에 해골 연기");
    }

    /// <summary>폭발 하나의 타격 표시는 상한까지만(몹이 많아도 표시가 몹을 덮지 않게).</summary>
    [Test]
    public void FireExplosion_SparksCapped()
    {
        AssumeInstalled(VfxKeys.MageFireSpark);
        for (int i = 0; i < MageSkillEffects.FireSparkMax + 4; i++) NewEnemy(new Vector3(5f + (i % 4) * 0.2f, 1.2f + (i / 4) * 0.2f, 0f));
        Physics2D.SyncTransforms();
        // 앞 테스트가 남긴 그림은 Destroy가 프레임 끝에 처리돼 아직 남아 있을 수 있다 — 전후 차이로 센다
        int Sparks() => System.Array.FindAll(Object.FindObjectsByType<VfxPlayer>(FindObjectsSortMode.None), p => p != null && p.name == "Vfx_mage_fire_spark").Length;
        int before = Sparks();
        MageSkillEffects.SpawnFireExplosion(new Vector2(5.3f, 1.5f), 5, 1f, Vector2.zero, 1);
        Assert.AreEqual(MageSkillEffects.FireSparkMax, Sparks() - before);
    }

    /// <summary>대붕괴 그림은 중첩 1~2는 가시 고리, 3 이상·임계는 큰 번개 충격(도트 크기는 같게 — 그림을 바꾼다).</summary>
    [Test]
    public void CollapseArt_BiggerPictureForBiggerStacks()
    {
        Assert.AreEqual(VfxKeys.MageCollapseExplosion, MageSkillEffects.CollapseArtKey(1, false));
        Assert.AreEqual(VfxKeys.MageCollapseExplosion, MageSkillEffects.CollapseArtKey(2, false));
        Assert.AreEqual(VfxKeys.MageCollapseCritical, MageSkillEffects.CollapseArtKey(3, false));
        Assert.AreEqual(VfxKeys.MageCollapseCritical, MageSkillEffects.CollapseArtKey(1, true), "임계면 큰 것");
    }

    /// <summary>임계 붕괴(5마리 이상)면 큰 충격 그림을 2차 고리 크기로 겹친다. 임계가 아니면 없다.</summary>
    [Test]
    public void CriticalCollapse_AddsBigShock()
    {
        AssumeInstalled(VfxKeys.MageCollapseCritical);
        GravityWellZone.SpawnOrMerge(new Vector2(5f, 0.36f), 5, 0.2f);
        MageSkillEffects.GravityCollapse(5, new Vector2(3f, 0.36f), 1, null);
        Assert.IsNull(GameObject.Find("Vfx_mage_collapse_critical"), "적이 없고 중첩도 작으면 임계 그림이 아니다");

        GravityWellZone.SpawnOrMerge(new Vector2(5f, 0.36f), 5, 0.2f);
        for (int i = 0; i < 5; i++) NewEnemy(new Vector3(5f + (i - 2) * 0.2f, 0.36f, 0f)); // 5마리 = 임계(원본 `count >= 5`)
        Physics2D.SyncTransforms();
        var (_, critical, _) = MageSkillEffects.GravityCollapse(5, new Vector2(3f, 0.36f), 1, null);
        Assert.IsTrue(critical, "전제: 5마리면 임계 붕괴");
        var shock = GameObject.Find("Vfx_mage_collapse_critical");
        Assert.IsNotNull(shock, "임계면 큰 충격");
        Assert.AreEqual(DotScale.Value, shock.transform.localScale.x, 1e-4f, "공통 도트 배율");
    }

    [UnityTest]
    public IEnumerator Burn_ShowsRedOverlayAndRisingDots_ThenRestoresBody()
    {
        NewEnemy(new Vector3(6f, 0.36f, 0f));
        var enemy = GameObject.Find("TestEnemy").GetComponent<ChronoSavior.Enemies.EnemyHealth>().Equipped();
        var body = enemy.GetComponent<SpriteRenderer>();
        Color original = body.color;
        enemy.burnDuration = 1.5f;
        enemy.ApplyBurn(2);

        var overlay = enemy.FlashRenderer;
        Assert.IsNotNull(overlay);
        Color red = overlay.color;
        Assert.AreEqual(1f, red.r);
        Assert.AreEqual(0f, red.g);
        Assert.AreEqual(0f, red.b);
        Assert.That(red.a, Is.InRange(0.01f, 0.99f));
        Assert.IsTrue(overlay.enabled);
        Assert.IsNull(enemy.transform.Find("BurnFlame"));
        var dots = enemy.GetComponentInChildren<VfxDots>();
        Assert.IsNotNull(dots);
        var particles = dots.GetComponentsInChildren<SpriteRenderer>();
        Assert.AreEqual(3, particles.Length);
        foreach (var particle in particles)
        {
            Assert.AreEqual(Color.red, particle.color);
            Assert.Greater(particle.sortingOrder, overlay.sortingOrder);
        }

        enemy.TakeDamage(1f, null);
        Assert.AreEqual(1f, overlay.color.g, "직접 맞으면 흰색 피격 표시");
        enemy.ApplyBurn(1);
        CollectionAssert.AreEqual(new[] { dots }, enemy.GetComponentsInChildren<VfxDots>());
        Assert.AreSame(overlay, enemy.FlashRenderer);
        float hp = enemy.CurrentHp;
        yield return new WaitForSeconds(enemy.burnTickInterval + 0.05f);
        Assert.Less(enemy.CurrentHp, hp);
        Assert.AreEqual(red, overlay.color, "화상 틱에도 빨간색을 유지");
        Assert.IsTrue(overlay.enabled);

        yield return new WaitForSeconds(enemy.burnDuration);
        Assert.AreEqual(0, enemy.BurnStacks);
        Assert.IsFalse(overlay.enabled);
        Assert.IsNull(enemy.GetComponentInChildren<VfxDots>());
        Assert.AreEqual(original, body.color);

        // 2026-12-09 최적화 7번 — 다시 걸면 새로 만들지 않고 꺼 둔 같은 점을 켠다(점 3개가 처음처럼 다시 보인다).
        enemy.ApplyBurn(1);
        CollectionAssert.AreEqual(new[] { dots }, enemy.GetComponentsInChildren<VfxDots>(), "재사용 — 같은 점 무리");
        Assert.AreEqual(3, dots.VisibleCount);
        Assert.IsTrue(overlay.enabled);
        Assert.AreSame(overlay, enemy.FlashRenderer);

        // 꺼져 있는 동안 몸이 커져도(엘리트·스킨) 다시 켤 때 점 크기(월드 기준)·정렬을 지금 몸에 맞춘다.
        yield return new WaitForSeconds(enemy.burnDuration);
        Assert.AreEqual(0, enemy.BurnStacks);
        enemy.transform.localScale = new Vector3(2f, 2f, 1f);
        body.sortingOrder = 7;
        enemy.ApplyBurn(1);
        Assert.AreEqual(0.5f, dots.transform.localScale.x, 1e-4f, "부모 배율을 다시 상쇄");
        foreach (var particle in dots.GetComponentsInChildren<SpriteRenderer>()) Assert.AreEqual(9, particle.sortingOrder);
    }

    static void NewEnemy(Vector3 pos)
    {
        var go = new GameObject("TestEnemy");
        go.tag = "Enemy";
        go.transform.position = pos;
        go.AddComponent<SpriteRenderer>();
        go.AddComponent<CircleCollider2D>().radius = 0.3f;
        var move = go.AddComponent<ChronoSavior.Enemies.EnemyMove>();
        var health = go.AddComponent<ChronoSavior.Enemies.EnemyHealth>();
        typeof(ChronoSavior.Enemies.EnemyMove).GetField("spawnProtectTimer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(move, 0f);
        go.GetComponent<Rigidbody2D>().gravityScale = 0f;
        move.moveSpeed = 0f;
        health.SetMaxHp(100000f); // 죽으면 대상이 사라져 임계 판정이 흔들린다
    }
}

}
