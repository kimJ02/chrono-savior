using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Core;
using ChronoSavior.Enemies;
using ChronoSavior.Systems;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 몹 지역 그림(2026-11-17, 사용자 "2스테이지 몬스터 적용" → "4종 배정" → "1스테이지도 바꿔라").
/// 1지역부터 박쥐 = 까마귀, 고블린 = 쥐, 멧돼지 = 멧돼지, 오우거 = 오크통(도트 4).
/// </summary>
public class EnemySkinTests
{
    [SetUp]
    public void Setup() { RunState.Reset(); ProfileService.Reset(); CombatModifiers.Reset(); }

    [TearDown]
    public void Teardown()
    {
        foreach (var go in Object.FindObjectsByType<EnemyMove>(FindObjectsSortMode.None))
            if (go.name.StartsWith("TestSkin")) Object.DestroyImmediate(go.gameObject);
        RunState.Reset(); ProfileService.Reset(); CombatModifiers.Reset();
    }

#if UNITY_EDITOR
    static MonsterCatalog Catalog() => UnityEditor.AssetDatabase.LoadAssetAtPath<MonsterCatalog>("Assets/Data/Enemies/MonsterCatalog.asset");
    static EnemyData Data(EnemyType t) { foreach (var d in Catalog().types) if (d != null && d.type == t) return d; return null; }

    static GameObject Spawn(EnemyData data, int region)
    {
        RunState.Begin(region, RunMode.Normal);
        var go = Object.Instantiate(data.prefab);
        go.name = "TestSkin_" + data.type;
        EnemySetup.Apply(go, data, allowElite: false, eliteChance: 0f, shapeSprite: null);
        return go;
    }

    [Test]
    public void AllRegions_UseAssignedArt()
    {
        foreach (var (type, art, dot) in new[] { (EnemyType.Flyer, "Crow", 2), (EnemyType.Grunt, "Rat", 2), (EnemyType.Charger, "Boar", 2), (EnemyType.Brute, "Barrel", 4) })
        {
            var data = Data(type);
            Assert.IsNotNull(data, type.ToString());
            foreach (int region in new[] { 1, 2, 5 })
            {
                var skin = data.SkinFor(region);
                Assert.IsNotNull(skin, $"{type}: {region}지역 그림이 연결돼 있다(메뉴 ChronoSavior/몬스터 지역 그림 연결)");
                StringAssert.StartsWith($"Enemy_{art}_Move_", skin.move.frames[0].name, $"{type} = {art}");
            }
            var s = data.SkinFor(1);
            Assert.AreEqual(4, s.move.Count, $"{art}: 움직임 4장");
            Assert.IsNotNull(s.hit, $"{art}: 피격 그림");
            Assert.AreEqual(dot, s.dotScale, $"{art}: 도트 배율");
        }
    }

    [Test]
    public void Spawn_AnimatesAtDotScale()
    {
        var grunt = Data(EnemyType.Grunt);
        foreach (int region in new[] { 1, 2 })
        {
            var rat = Spawn(grunt, region);
            var sr = rat.GetComponent<SpriteRenderer>();
            var anim = rat.GetComponent<EnemySkinAnimator>();
            Assert.IsNotNull(anim, "몹 공용 프리팹에 그림 부품이 배치돼 있다");
            Assert.IsNotNull(anim.Skin, $"{region}지역에서 켜진다");
            CollectionAssert.Contains(grunt.SkinFor(region).move.frames, sr.sprite);
            Assert.AreEqual(Color.white, sr.color, "그림 색 그대로(종류색 안 칠함)");
            Assert.AreEqual(DotScale.Units(32f), sr.bounds.size.y, 1e-3f, "32px 그림 → 도트 배율 2(0.5유닛)");
            anim.Refresh(0.5f);
            CollectionAssert.Contains(grunt.SkinFor(region).move.frames, sr.sprite, "움직임은 되풀이");
        }

        var barrel = Spawn(Data(EnemyType.Brute), 1);
        Assert.AreEqual(1f, barrel.GetComponent<SpriteRenderer>().bounds.size.y, 1e-3f, "오크통은 도트 4(32px → 1.0유닛)");
    }

    /// <summary>그 그림들 중 가장 낮은 불투명 줄(아래 투명 줄 수) — 파일을 직접 읽는다.</summary>
    static int FeetGap(Sprite[] frames)
    {
        int best = int.MaxValue;
        foreach (var f in frames)
        {
            var tex = new Texture2D(2, 2);
            tex.LoadImage(System.IO.File.ReadAllBytes(UnityEditor.AssetDatabase.GetAssetPath(f.texture)));
            int gap = tex.height;
            for (int y = 0; y < tex.height && gap == tex.height; y++)
                for (int x = 0; x < tex.width; x++)
                    if (tex.GetPixel(x, y).a > 0.01f) { gap = y; break; }
            Object.DestroyImmediate(tex);
            best = Mathf.Min(best, gap);
        }
        return best;
    }

    /// <summary>
    /// 2026-11-17 사용자 "몬스터들 바닥에서 뜨는 거" — 땅에 서는 종류는 그림의 발(가장 낮은 불투명 줄)이 판정 바닥과 같은 높이다(엘리트도 — 판정만 ×1.35).
    /// 루트(= 판정 중심)는 그대로라 지면·발판 로직은 안 바뀐다.
    /// </summary>
    [Test]
    public void GroundedMonsters_FeetSitOnHitboxBottom_EliteToo()
    {
        foreach (var type in new[] { EnemyType.Grunt, EnemyType.Charger, EnemyType.Brute })
            foreach (bool elite in new[] { false, true })
            {
                var data = Data(type);
                RunState.Begin(1, RunMode.Normal);
                var go = Object.Instantiate(data.prefab);
                go.name = "TestSkin_" + type + (elite ? "_Elite" : "");
                EnemySetup.Apply(go, data, allowElite: elite, eliteChance: elite ? 1000f : 0f, shapeSprite: null);
                Assert.AreEqual(elite, go.GetComponent<EnemyElite>() != null, $"{type}: 엘리트 여부");
                var sr = go.GetComponent<SpriteRenderer>();
                var col = go.GetComponent<CircleCollider2D>();
                float scale = go.transform.localScale.y;
                float colBottom = go.transform.position.y + (col.offset.y - col.radius) * scale; // 물리 동기화 전이라 bounds 대신 계산
                var skin = data.SkinFor(1);
                float px = sr.bounds.size.y / sr.sprite.rect.height;
                float feet = sr.bounds.min.y + FeetGap(skin.move.frames) * px;
                Assert.AreEqual(colBottom, feet, 1e-3f, $"{type}{(elite ? " 엘리트" : "")}: 발 = 판정 바닥");
                CollectionAssert.Contains(skin.MoveFor(elite).frames, sr.sprite, "엘리트면 엘리트 기준점 그림");
            }
    }

    [Test]
    public void Hit_ShowsHitFrameBriefly_AndFacesWalkDirection()
    {
        var data = Data(EnemyType.Grunt);
        var go = Spawn(data, 2);
        var anim = go.GetComponent<EnemySkinAnimator>();
        var sr = go.GetComponent<SpriteRenderer>();

        // 실제 경로로 때린다 — 맞은 몹의 EnemyHealth가 자기 애니메이터에 직접 알린다(2026-12-09 최적화 2번, 전역 이벤트 구독 없음)
        go.GetComponent<EnemyMove>().SetSpawnProtection(0f);
        go.GetComponent<EnemyHealth>().TakeTickDamage(1f);
        anim.Refresh(0.01f);
        Assert.IsFalse(anim.ShowingHit, "지속 피해(틱)는 피격 그림을 안 띄운다");
        int raised = 0;
        System.Action<GameObject> count = g => { if (g == go) raised++; };
        CombatEvents.EnemyDamaged += count;
        try { go.GetComponent<EnemyHealth>().TakeDamage(1f, null); }
        finally { CombatEvents.EnemyDamaged -= count; }
        Assert.AreEqual(1, raised, "전역 피격 알림은 다른 구독자(타격음·카메라 흔들림 등)에게 그대로 간다");
        anim.Refresh(0.01f);
        Assert.AreSame(data.SkinFor(2).hit, sr.sprite, "맞으면 피격 그림");
        anim.Refresh(EnemySkinAnimator.HitDuration);
        Assert.IsFalse(anim.ShowingHit);
        CollectionAssert.Contains(data.SkinFor(2).move.frames, sr.sprite, "잠깐 뒤 움직임으로");

        var other = Spawn(data, 2);
        other.GetComponent<EnemyMove>().SetSpawnProtection(0f);
        other.GetComponent<EnemyHealth>().TakeDamage(1f, null);
        Assert.IsTrue(other.GetComponent<EnemySkinAnimator>().ShowingHit, "맞은 몹은 피격 그림");
        var otherAnim = other.GetComponent<EnemySkinAnimator>();
        otherAnim.Refresh(EnemySkinAnimator.HitDuration);
        otherAnim.enabled = false;
        other.GetComponent<EnemyHealth>().TakeDamage(1f, null);
        Assert.IsFalse(otherAnim.ShowingHit, "애니메이터가 꺼져 있으면 피격 알림을 안 받는다(예전 구독 해제와 같게)");
        otherAnim.enabled = true;
        anim.Refresh(0.01f);
        Assert.IsFalse(anim.ShowingHit, "다른 몹이 맞은 건 상관없다");

        var dirField = typeof(EnemyMove).GetField("dir", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        dirField.SetValue(go.GetComponent<EnemyMove>(), 1);
        anim.Refresh(0f);
        Assert.IsTrue(sr.flipX, "왼쪽을 본 그림 — 오른쪽으로 갈 땐 뒤집는다");
        dirField.SetValue(go.GetComponent<EnemyMove>(), -1);
        anim.Refresh(0f);
        Assert.IsFalse(sr.flipX);
    }
#endif
}
}
