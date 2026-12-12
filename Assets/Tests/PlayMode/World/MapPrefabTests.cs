using System.Linq;
using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Core;
using ChronoSavior.Systems;
using ChronoSavior.World;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 지역별 전투 맵 프리팹(`Assets/Prefabs/Maps/Map_*.prefab`)이 모두 `FieldLayout`과 같은지.
/// 발판 좌표는 아직 두 곳(프리팹의 판정 상자 · `FieldLayout` 숫자 표 — 몹 스폰·착지 계산·미니맵이 읽는다)에 있어서,
/// 누가 프리팹에서 발판을 옮기면 몹이 옛 자리에 스폰된다. 그걸 여기서 잡는다. 그리고 타일 그림이 구워져 있는지
/// (예전처럼 Play 때마다 까는 게 아니라 프리팹에 저장돼 있는지)도 본다.
/// PlayMode 테스트는 이 프로젝트에서 에디터에서만 돈다 — 프리팹은 `AssetDatabase`로 읽는다(`TestPrefabs`와 같음).
/// </summary>
public class MapPrefabTests
{
    const string MapsFolder = "Assets/Prefabs/Maps/";
    /// <summary>1지역(씬에 놓인 것) · 2지역(`CombatDirector.RegionMaps`).</summary>
    static readonly string[] Maps = { "Map_Forest", "Map_Ruins" };
    const float Eps = 0.001f;
    const float Px = 1f / StageArtConfig.PixelsPerUnit;

    static StageVisuals LoadMap(string name)
    {
        var go = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(MapsFolder + name + ".prefab");
        Assert.IsNotNull(go, $"{name} 맵 프리팹이 없다");
        var visuals = go.GetComponent<StageVisuals>();
        Assert.IsNotNull(visuals, "맵 프리팹 루트에 StageVisuals가 없다");
        return visuals;
    }

    [Test]
    public void Platforms_MatchFieldLayout_BothArenas([ValueSource(nameof(Maps))] string mapName)
    {
        var map = LoadMap(mapName);
        var sets = map.PlatformSets;
        Assert.AreEqual(2, sets.Length, "발판 세트는 일반·보스 두 개");
        foreach (var set in sets)
        {
            float[,] table = set.bossArena ? FieldLayout.BossPlatforms : FieldLayout.NormalPlatforms;
            var platforms = set.transform.Cast<Transform>().Where(t => t.GetComponent<BoxCollider2D>() != null).ToList();
            Assert.AreEqual(table.GetLength(0), platforms.Count, $"{set.name} 발판 수가 FieldLayout과 다르다");
            for (int i = 0; i < table.GetLength(0); i++)
            {
                // 순서가 아니라 자리로 짝짓는다(오브젝트 이름 순서는 의미 없음)
                float cx = table[i, 0], cy = table[i, 1], w = table[i, 2];
                var match = platforms.FirstOrDefault(p => Mathf.Abs(Center(p).x - cx) < Eps && Mathf.Abs(Center(p).y - cy) < Eps);
                Assert.IsNotNull(match, $"{set.name}: FieldLayout {i}번 발판({cx}, {cy})이 프리팹에 없다 — 프리팹과 FieldLayout 둘 다 고칠 것");
                var col = match.GetComponent<BoxCollider2D>();
                Assert.AreEqual(w, col.size.x * Mathf.Abs(match.lossyScale.x), Eps, $"{set.name}/{match.name} 폭");
                Assert.AreEqual(FieldLayout.PlatformThickness, col.size.y * Mathf.Abs(match.lossyScale.y), Eps, $"{set.name}/{match.name} 두께");
            }
        }
    }

    [Test]
    public void GroundAndPortal_MatchFieldLayout([ValueSource(nameof(Maps))] string mapName)
    {
        var map = LoadMap(mapName);
        var col = map.Ground.GetComponent<BoxCollider2D>();
        Assert.IsNotNull(col);
        Vector2 c = map.Ground.TransformPoint(col.offset);
        float top = c.y + col.size.y / 2f;
        Assert.AreEqual(FieldBounds.GroundY, top, Eps, "땅 윗면이 지면 높이가 아니다");
        Assert.AreEqual(FieldLayout.NormalMapWidth, col.size.x, Eps, "땅 폭이 일반 맵 폭이 아니다");
        Assert.AreEqual(FieldLayout.NormalMapWidth / 2f, c.x, Eps, "땅이 필드 가운데가 아니다");
        Assert.IsNotNull(map.Portal, "맵 프리팹에 보스 포탈이 없다");
        Assert.AreEqual(FieldLayout.BossPortalX, map.Portal.transform.position.x, Eps, "포탈 X가 FieldLayout.BossPortalX가 아니다");
    }

    [Test]
    public void Tiles_AreBakedIntoThePrefab_AndMatchEveryPlatform([ValueSource(nameof(Maps))] string mapName)
    {
        var map = LoadMap(mapName);
        var rows = map.transform.Find("GroundTiles");
        Assert.IsNotNull(rows, "땅 타일이 구워져 있지 않다 — 메뉴 ChronoSavior/맵 프리팹/타일 다시 굽기");
        Assert.AreEqual(StageVisuals.GroundRows, rows.childCount);

        foreach (var sr in map.GetComponentsInChildren<SpriteRenderer>(true))
            Assert.IsNotNull(sr.sprite, $"{sr.name} 그림이 비었다(잘라 낸 타일 에셋이 빠졌나?)");

        foreach (var set in map.PlatformSets)
            foreach (Transform p in set.transform)
            {
                var tiles = p.Find("Tiles");
                Assert.IsNotNull(tiles, $"{set.name}/{p.name} 타일이 구워져 있지 않다");
                var col = p.GetComponent<BoxCollider2D>();
                float l = float.MaxValue, r = float.MinValue, t = float.MinValue;
                foreach (var sr in tiles.GetComponentsInChildren<SpriteRenderer>(true)) // 발판은 Tiles 아래 끝 마감(L·R)이 가운데 줄 안에 있다(2026-12-08)
                {
                    var c = sr.transform;
                    Vector3 s = sr.sprite.bounds.size;
                    l = Mathf.Min(l, c.position.x - s.x / 2f);
                    r = Mathf.Max(r, c.position.x + s.x / 2f);
                    t = Mathf.Max(t, c.position.y + s.y / 2f);
                }
                Assert.AreEqual(p.position.x - col.size.x / 2f, l, Px, $"{p.name} 타일 왼쪽 끝이 판정과 다르다 — 다시 굽기");
                Assert.AreEqual(p.position.x + col.size.x / 2f, r, Px, $"{p.name} 타일 오른쪽 끝이 판정과 다르다 — 다시 굽기");
                Assert.AreEqual(p.position.y + col.size.y / 2f + map.Art.SurfaceLift, t, Px, $"{p.name} 타일 윗면이 밟는 높이와 다르다 — 다시 굽기");
            }
    }

    /// <summary>소품은 그림뿐이다 — 판정이 없고 땅·몹·캐릭터 뒤에 그려진다(2026-12-12).</summary>
    [Test]
    public void Props_AreBehindEverything_AndHaveNoColliders([ValueSource(nameof(Maps))] string mapName)
    {
        var groups = LoadMap(mapName).GetComponentsInChildren<Transform>(true).Where(t => t.name == StageVisuals.PropsName).ToList();
        Assert.Greater(groups.Count, 1, "맵 루트와 발판에 소품이 있어야 한다");
        foreach (var g in groups)
        {
            Assert.IsEmpty(g.GetComponentsInChildren<Collider2D>(true), "소품에 판정이 있다");
            foreach (var sr in g.GetComponentsInChildren<SpriteRenderer>(true))
                Assert.That(sr.sortingOrder, Is.InRange(StageVisuals.PropsOrder - 2, StageVisuals.PropsOrder), sr.name);
        }
    }

    static Vector2 Center(Transform p)
    {
        var col = p.GetComponent<BoxCollider2D>();
        return p.TransformPoint(col.offset);
    }

    /// <summary>사냥이 시작되면 그 지역의 맵만 켜지고, 전투 담당의 발판·포탈도 그 맵 것이다(2026-12-12 지역별 맵 프리팹).</summary>
    [UnityEngine.TestTools.UnityTest]
    public System.Collections.IEnumerator BeginField_UsesTheMapOfTheRegion()
    {
        var player = new GameObject("TestPlayer");
        var holder = new GameObject("TestDirector");
        var forest = Object.Instantiate(LoadMap("Map_Forest"));
        try
        {
            holder.SetActive(false); // 켜질 때(OnEnable) 플레이어를 봐야 한다
            var director = holder.AddComponent<CombatDirector>();
            director.Player = player;
            director.SceneMap = forest;
            director.RegionMaps = new[] { null, LoadMap("Map_Ruins") };
            holder.SetActive(true);

            RunState.Begin(2, RunMode.Normal);
            director.BeginField(RunMode.Normal);
            var ruins = director.GetComponentInChildren<StageVisuals>();
            Assert.IsNotNull(ruins, "2지역 맵이 안 나왔다");
            AssertInUse(director, ruins, player, "StageArt_Ruins");
            Assert.IsFalse(forest.gameObject.activeSelf, "1지역 맵이 같이 켜져 있다");
            Assert.IsTrue(director.NormalPlatforms.gameObject.activeSelf && !director.BossPlatforms.gameObject.activeSelf);

            RunState.Begin(2, RunMode.Boss);
            director.BeginField(RunMode.Boss);
            Assert.AreSame(ruins, director.GetComponentInChildren<StageVisuals>(), "같은 지역이면 맵을 다시 꺼내지 않는다");
            Assert.IsTrue(director.BossPlatforms.gameObject.activeSelf && !director.NormalPlatforms.gameObject.activeSelf, "2지역 맵의 보스 발판이 안 켜졌다");

            RunState.Begin(1, RunMode.Normal);
            director.BeginField(RunMode.Normal);
            yield return null;
            Assert.IsTrue(ruins == null, "2지역 맵이 남았다");
            AssertInUse(director, forest, player, "StageArt_Forest");
            Assert.IsTrue(forest.gameObject.activeSelf && director.NormalPlatforms.gameObject.activeSelf);
        }
        finally
        {
            Object.DestroyImmediate(holder);
            Object.DestroyImmediate(forest.gameObject);
            Object.DestroyImmediate(player);
            FieldLayout.SetBossArena(false);
            RunState.Reset();
        }
    }

    static void AssertInUse(CombatDirector director, StageVisuals map, GameObject player, string art)
    {
        Assert.AreEqual(art, map.Art.name);
        Assert.IsTrue(director.NormalPlatforms.transform.IsChildOf(map.transform), "일반 발판이 그 맵 것이 아니다");
        Assert.IsTrue(director.BossPlatforms.transform.IsChildOf(map.transform), "보스 발판이 그 맵 것이 아니다");
        Assert.AreSame(map.Portal, director.BossPortal, "포탈이 그 맵 것이 아니다");
        Assert.AreSame(player.transform, map.Portal.Player, "포탈이 플레이어를 모른다 — 다가가도 안 열린다");
    }
}

}
