using System.Linq;
using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Core;
using ChronoSavior.Enemies;
using ChronoSavior.Systems;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 챕터 몬스터 구성(2026-12-02 팀 스테이지 기획서 "스산한 들판·파괴된 마을" + 사용자 확정).
/// 챕터마다 ①②③④ — 1스테이지 ①②, 2스테이지 ③④, 3·4·5스테이지 ①②③ / ①②④ / ①③④. 3챕터부터는 구성이 없어 원래 지역 확률표.
/// </summary>
public class ChapterRosterTests
{
    [SetUp]
    public void Setup() { RunState.Reset(); ProfileService.Reset(); CombatModifiers.Reset(); }

    [TearDown]
    public void Teardown()
    {
        foreach (var go in Object.FindObjectsByType<EnemyMove>(FindObjectsSortMode.None))
            if (go.name.StartsWith("TestRoster")) Object.DestroyImmediate(go.gameObject);
        RunState.Reset(); ProfileService.Reset(); CombatModifiers.Reset();
    }

#if UNITY_EDITOR
    static MonsterCatalog Catalog() => UnityEditor.AssetDatabase.LoadAssetAtPath<MonsterCatalog>("Assets/Data/Enemies/MonsterCatalog.asset");

    static readonly string[][] Ch1 = { new[] { "Slime", "Dandelion" }, new[] { "Sprout", "Boar" }, new[] { "Slime", "Dandelion", "Sprout" }, new[] { "Slime", "Dandelion", "Boar" }, new[] { "Slime", "Sprout", "Boar" } };
    static readonly string[][] Ch2 = { new[] { "Rat", "Crow" }, new[] { "Barrel", "Chest" }, new[] { "Rat", "Crow", "Barrel" }, new[] { "Rat", "Crow", "Chest" }, new[] { "Rat", "Barrel", "Chest" } };

    [Test]
    public void Stages_ShowTheAgreedMonsters()
    {
        var cat = Catalog();
        for (int stage = 1; stage <= ChapterConfig.StagesPerChapter; stage++)
        {
            CollectionAssert.AreEqual(Ch1[stage - 1], cat.RosterOf(1, stage).Select(m => m.art).ToArray(), $"1-{stage}");
            CollectionAssert.AreEqual(Ch2[stage - 1], cat.RosterOf(2, stage).Select(m => m.art).ToArray(), $"2-{stage}");
        }
        Assert.IsNull(cat.RosterOf(3, 1), "3챕터는 구성 없음 — 원래 확률표");
    }

    [Test]
    public void EveryRosterMonster_HasArtAndBehaviour()
    {
        var cat = Catalog();
        var expect = new System.Collections.Generic.Dictionary<string, EnemyType>
        {
            ["Slime"] = EnemyType.Grunt, ["Dandelion"] = EnemyType.Flyer, ["Sprout"] = EnemyType.Grunt, ["Boar"] = EnemyType.Charger,
            ["Rat"] = EnemyType.Grunt, ["Crow"] = EnemyType.Flyer, ["Barrel"] = EnemyType.Brute, ["Chest"] = EnemyType.Charger,
        };
        foreach (var r in cat.rosters)
            foreach (var m in r.monsters)
            {
                Assert.AreEqual(expect[m.art], m.type, $"{m.art}의 행동 종류");
                Assert.IsNotNull(cat.Find(m.type), $"{m.art}: {m.type} 데이터");
                Assert.AreEqual(4, m.skin.move.Count, $"{m.art}: 움직임 4장");
                Assert.IsNotNull(m.skin.hit, $"{m.art}: 피격 그림");
                Assert.IsNotNull(m.skin.eliteMove, $"{m.art}: 엘리트 그림");
                StringAssert.StartsWith($"Enemy_{m.art}_Move_", m.skin.move.frames[0].name);
                Assert.AreEqual(m.art == "Barrel" ? 4 : DotScale.Value, m.skin.dotScale, $"{m.art}: 도트 배율");
            }
    }

    /// <summary>구성에서 고른 그림이 몹에 입혀지고, 땅에 서는 몹은 발이 판정 바닥에 닿는다(새 그림 슬라임·새싹·상자 포함).</summary>
    [Test]
    public void RosterSkin_IsWorn_FeetOnHitboxBottom()
    {
        var cat = Catalog();
        foreach (var r in cat.rosters)
            foreach (var m in r.monsters)
            {
                RunState.Begin(r.chapter, RunMode.Normal, 1);
                var data = cat.Find(m.type);
                var go = Object.Instantiate(data.prefab);
                go.name = "TestRoster_" + m.art;
                EnemySetup.Apply(go, data, allowElite: false, eliteChance: 0f, shapeSprite: null, skinOverride: m.skin);
                var sr = go.GetComponent<SpriteRenderer>();
                CollectionAssert.Contains(m.skin.move.frames, sr.sprite, $"{m.art} 그림을 입었다");
                Assert.AreSame(m.skin, go.GetComponent<EnemySkinAnimator>().Skin, $"{m.art}: 움직임도 그 그림");
                if (m.type == EnemyType.Flyer) continue;
                var col = go.GetComponent<CircleCollider2D>();
                float colBottom = go.transform.position.y + (col.offset.y - col.radius) * go.transform.localScale.y;
                float px = sr.bounds.size.y / sr.sprite.rect.height;
                float feet = sr.bounds.min.y + FeetGap(m.skin.move.frames) * px;
                Assert.AreEqual(colBottom, feet, 1e-3f, $"{m.art}: 발 = 판정 바닥");
            }
    }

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
#endif
}

}
