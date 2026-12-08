using System.Linq;
using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Core;
using ChronoSavior.World;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 전투 맵 프리팹(`Assets/Prefabs/Maps/Map_Forest.prefab`, 2026-12-08)이 `FieldLayout`과 같은지.
/// 발판 좌표는 아직 두 곳(프리팹의 판정 상자 · `FieldLayout` 숫자 표 — 몹 스폰·착지 계산·미니맵이 읽는다)에 있어서,
/// 누가 프리팹에서 발판을 옮기면 몹이 옛 자리에 스폰된다. 그걸 여기서 잡는다. 그리고 타일 그림이 구워져 있는지
/// (예전처럼 Play 때마다 까는 게 아니라 프리팹에 저장돼 있는지)도 본다.
/// PlayMode 테스트는 이 프로젝트에서 에디터에서만 돈다 — 프리팹은 `AssetDatabase`로 읽는다(`TestPrefabs`와 같음).
/// </summary>
public class MapPrefabTests
{
    const string MapPath = "Assets/Prefabs/Maps/Map_Forest.prefab";
    const float Eps = 0.001f;
    const float Px = 1f / StageArtConfig.PixelsPerUnit;

    static StageVisuals LoadMap()
    {
        var go = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(MapPath);
        Assert.IsNotNull(go, $"{MapPath}가 없다");
        var visuals = go.GetComponent<StageVisuals>();
        Assert.IsNotNull(visuals, "맵 프리팹 루트에 StageVisuals가 없다");
        return visuals;
    }

    [Test]
    public void Platforms_MatchFieldLayout_BothArenas()
    {
        var map = LoadMap();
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
    public void GroundAndPortal_MatchFieldLayout()
    {
        var map = LoadMap();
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
    public void Tiles_AreBakedIntoThePrefab_AndMatchEveryPlatform()
    {
        var map = LoadMap();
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
                Assert.AreEqual(p.position.y + col.size.y / 2f + TestPrefabs.StageArt.SurfaceLift, t, Px, $"{p.name} 타일 윗면이 밟는 높이와 다르다 — 다시 굽기");
            }
    }

    static Vector2 Center(Transform p)
    {
        var col = p.GetComponent<BoxCollider2D>();
        return p.TransformPoint(col.offset);
    }

    /// <summary>2지역 사냥은 구워 둔 숲 타일·배경을 지우고 지역 그림 묶음(파괴된 도시)으로 다시 깐다(2026-12-08).</summary>
    [UnityEngine.TestTools.UnityTest]
    public System.Collections.IEnumerator Region2_RebuildsWithItsOwnArt()
    {
        var prefab = LoadMap();
        var ruins = prefab.ArtForRegion(2);
        Assert.AreNotSame(prefab.Art, ruins, "2지역 그림 묶음이 맵에 없다");
        // 실제 순서: 사냥 씬이 먼저 뜨고(Start — 아직 이전 지역) 그 뒤에 지역이 정해진다(GameFlow.StartRunAt)
        RunState.Begin(1, RunMode.Normal);
        var map = Object.Instantiate(prefab);
        try
        {
            yield return null; // Start — 1지역 그대로
            Assert.AreSame(prefab.Art, map.Art);
            RunState.Begin(2, RunMode.Normal);
            yield return null; // LateUpdate가 지역 바뀜을 본다
            yield return null; // 옛 배경 Destroy가 끝나게
            Assert.AreSame(ruins, map.Art);
            var top = map.transform.Find("GroundTiles/Row0").GetChild(0).GetComponent<SpriteRenderer>();
            Assert.AreSame(ruins.groundTop, top.sprite, "땅 타일이 2지역 그림이 아니다");
            foreach (var set in map.PlatformSets)
                foreach (Transform p in set.transform)
                    Assert.AreEqual(1, p.Cast<Transform>().Count(c => c.name == "Tiles"), $"{p.name} 타일이 두 벌이다");
            Assert.AreSame(ruins.background, map.transform.Find("Background").GetComponentInChildren<SpriteRenderer>().sprite, "배경이 2지역 그림이 아니다");
        }
        finally
        {
            Object.Destroy(map.gameObject);
            RunState.Begin(1, RunMode.Normal);
        }
    }
}

}
