using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ChronoSavior.Core;
using ChronoSavior.World;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 1스테이지 Figma 그림 + C안 카메라(2026-10-24, `StageArtConfig`). 화면은 배치 테스트로 못 보니
/// "선명하게 보이려면 반드시 맞아야 하는 숫자"(픽셀/유닛·정수배·크기)와 "가장자리가 안 보이는 범위"를 잰다.
/// </summary>
public class StageVisualsTests
{
    [SetUp]
    public void Setup()
    {
        // 다른 테스트가 남긴 "Ground"가 있으면 `GameObject.Find`가 그쪽을 집는다
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (go != null && go.transform.parent == null && (go.name == "Ground" || go.name == "StageVisuals"))
                Object.DestroyImmediate(go);
        FieldLayout.SetBossArena(false);
    }

    [TearDown]
    public void Teardown()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (go != null && go.transform.parent == null &&
                (go.name.StartsWith("Test") || go.name == "Ground" || go.name == "StageVisuals"))
                Object.DestroyImmediate(go);
        }
        FieldLayout.SetBossArena(false);
    }

    // ---------------- 카메라 ----------------

    // 카메라의 PixelPerfectCamera 값(128PPU·960×540)은 씬에 저장된 값이라 실제 씬을 부팅하는
    // `Systems/GameBootTests.SharedCamera_IsPixelPerfect960x540_AsSavedInTheScene`이 본다(2026-11-05).

    [Test]
    public void ViewSize_Is960x540px_At128PixelsPerUnit()
    {
        Assert.AreEqual(2.109375f, StageArtConfig.ViewHalfHeight, 1e-6f);
        Assert.AreEqual(3.75f, StageArtConfig.ViewHalfWidth, 1e-6f);
    }

    [Test]
    public void CameraY_StandingOnGround_PutsGroundAtFloorFraction()
    {
        // 2026-11-17: 위로밖에 못 가는 땅에선 비율이 작다(GroundScreenFractionAtFloor) — 옛 27.5% 고정값에서
        // 바닥~맨 위 발판 보간으로 바뀌었다(사용자가 실제로 플레이해보고 "바닥이 2~30%를 차지한다"고 지적).
        float y = CameraFollow2D.NextFollowY(5f, FieldBounds.GroundY, standing: true);
        float viewBottom = y - StageArtConfig.ViewHalfHeight;
        float fraction = (FieldBounds.GroundY - viewBottom) / (StageArtConfig.ViewHalfHeight * 2f);
        Assert.AreEqual(StageArtConfig.GroundScreenFractionAtFloor, fraction, 1e-4f, "땅(더 내려갈 데 없음)에 섰을 때 지면 비율이 GroundScreenFractionAtFloor와 다르다");
    }

    [Test]
    public void CameraY_StandingOnTopPlatform_PutsItAtTopFraction()
    {
        // 위 테스트의 반대쪽 — 더 올라갈 데 없는 맨 위 발판에선 비율이 크다(아래를 넉넉히 보여준다).
        float topY = CameraFollow2D.TopPlatformSurfaceY();
        float y = CameraFollow2D.NextFollowY(5f, topY, standing: true);
        float viewBottom = y - StageArtConfig.ViewHalfHeight;
        float fraction = (topY - viewBottom) / (StageArtConfig.ViewHalfHeight * 2f);
        Assert.AreEqual(StageArtConfig.GroundScreenFractionAtTop, fraction, 1e-4f, "맨 위 발판(더 올라갈 데 없음)에 섰을 때 비율이 GroundScreenFractionAtTop과 다르다");
    }

    [Test]
    public void CameraY_StandingOnPlatform_FollowsUp_AndClampsAtTop()
    {
        float layer1 = FieldLayout.PlatformTopY(0); // 1층 발판 윗면
        float t = Mathf.InverseLerp(FieldBounds.GroundY, CameraFollow2D.TopPlatformSurfaceY(), layer1);
        Assert.AreEqual(layer1 + StageArtConfig.CameraOffsetAt(t), CameraFollow2D.NextFollowY(0f, layer1, true), 1e-4f);
        Assert.AreEqual(CameraFollow2D.MaxY, CameraFollow2D.NextFollowY(0f, 50f, true), 1e-4f, "맨 위 발판보다 위로는 안 간다");
        Assert.AreEqual(CameraFollow2D.MinY, CameraFollow2D.NextFollowY(9f, -5f, true), 1e-4f, "땅보다 아래로는 안 간다");
    }

    [Test]
    public void CameraY_InAir_MovesOnlyWhenLeavingTheScreen()
    {
        float follow = CameraFollow2D.MinY;
        // 땅에서 1.0 점프 — 머리(1.5)는 화면 위 여유 안이라 그대로
        Assert.AreEqual(follow, CameraFollow2D.NextFollowY(follow, 1.0f, standing: false), 1e-4f, "작은 점프마다 화면이 출렁인다");
        // 높이 날아오름 — 머리가 위 여유를 넘은 만큼만 올라간다
        float feet = 3.0f;
        float head = feet + EntitySizeConfig.PlayerHeight;
        float top = follow + StageArtConfig.ViewHalfHeight - StageArtConfig.CameraAirTopMargin;
        Assert.AreEqual(follow + (head - top), CameraFollow2D.NextFollowY(follow, feet, false), 1e-4f);
        // 위에서 떨어짐 — 발이 아래 여유 밖으로 나간 만큼만 내려간다
        float high = 4.0f;
        float bottom = high - StageArtConfig.ViewHalfHeight + StageArtConfig.CameraAirBottomMargin;
        Assert.AreEqual(high - (bottom - 1.0f), CameraFollow2D.NextFollowY(high, 1.0f, false), 1e-4f);
    }

    /// <summary>발판이 낮은 보스 무대에서 위 한계가 아래 한계보다 낮아져, 공중에서 카메라 목표가 매 프레임 위아래로 튀었다(2026-12-12 사용자 "보스전때 점프하면 카메라 이상하게 움직임").</summary>
    [Test]
    public void CameraY_JumpInBossArena_StaysStill()
    {
        FieldLayout.SetBossArena(true);
        try
        {
            Assert.GreaterOrEqual(CameraFollow2D.MaxY, CameraFollow2D.MinY, "카메라 위 한계가 아래 한계보다 낮다");
            float follow = CameraFollow2D.NextFollowY(0f, FieldBounds.GroundY, standing: true);
            for (int i = 0; i <= 20; i++)
            {
                float feet = 1.6f * Mathf.Sin(Mathf.PI * i / 20f);
                float next = CameraFollow2D.NextFollowY(follow, feet, standing: false);
                Assert.AreEqual(follow, next, 1e-4f, $"점프 중(발 {feet:F2}) 카메라 목표가 튄다");
                follow = next;
            }
        }
        finally { FieldLayout.SetBossArena(false); }
    }

    /// <summary>맨 위 발판에서 점프해도 캐릭터 그림(0.75유닛)이 화면 위로 잘리지 않는다 — 사냥·보스 무대 둘 다.</summary>
    [Test]
    public void CameraY_JumpFromTopPlatform_KeepsThePlayerOnScreen([Values(false, true)] bool boss)
    {
        FieldLayout.SetBossArena(boss);
        try
        {
            float top = CameraFollow2D.TopPlatformSurfaceY();
            float follow = CameraFollow2D.NextFollowY(0f, top, standing: true);
            float feet = top + 1.7f; // 점프 최고점(9.6 속도)
            follow = CameraFollow2D.NextFollowY(follow, feet, standing: false);
            Assert.LessOrEqual(feet + 0.75f, follow + StageArtConfig.ViewHalfHeight + 1e-4f, "캐릭터 머리가 화면 위로 잘린다");
            Assert.AreEqual(CameraFollow2D.DesiredY(top), CameraFollow2D.NextFollowY(follow, top, standing: true), 1e-4f, "착지하면 원래 높이로 돌아온다");
        }
        finally { FieldLayout.SetBossArena(false); }
    }

    // ---------------- 배경 ----------------

    [Test]
    public void Background_EveryLayerCoversTheScreen_AndNearerLayersMoveMore([Values("Forest", "Ruins")] string stage, [Values(false, true)] bool boss)
    {
        var art = UnityEditor.AssetDatabase.LoadAssetAtPath<StageArtSet>($"Assets/Data/Stages/StageArt_{stage}.asset");
        FieldLayout.SetBossArena(boss);
        var visuals = new GameObject("StageVisuals").AddComponent<StageVisuals>();
        visuals.Art = art;
        visuals.Build();
        var root = visuals.transform.Find("Background");
        Assert.AreEqual(art.backgroundLayers.Length, root.childCount);

        float minX = FieldBounds.MinX + StageArtConfig.ViewHalfWidth, maxX = FieldBounds.MaxX - StageArtConfig.ViewHalfWidth;
        const float shake = 0.2f; // 화면 흔들림으로 끝을 조금 넘어갈 때도
        for (int i = 0; i <= 10; i++)
        for (int j = 0; j <= 10; j++)
        {
            float x = Mathf.Lerp(minX - shake, maxX + shake, i / 10f);
            float y = Mathf.Lerp(CameraFollow2D.MinY - shake, CameraFollow2D.MaxY + 1.5f, j / 10f); // 맨 위 발판에서 점프하면 더 올라간다
            visuals.PlaceBackground(x, y);
            foreach (Transform layer in root)
            {
                var b = layer.GetComponentInChildren<SpriteRenderer>().bounds;
                foreach (var sr in layer.GetComponentsInChildren<SpriteRenderer>()) b.Encapsulate(sr.bounds);
                string at = $"{layer.name} (카메라 {x:F2},{y:F2})";
                Assert.LessOrEqual(b.min.x, x - StageArtConfig.ViewHalfWidth + 1e-3f, "왼쪽 끝이 보인다 " + at);
                Assert.GreaterOrEqual(b.max.x, x + StageArtConfig.ViewHalfWidth - 1e-3f, "오른쪽 끝이 보인다 " + at);
                Assert.LessOrEqual(b.min.y, y - StageArtConfig.ViewHalfHeight + 1e-3f, "아래 끝이 보인다 " + at);
                Assert.GreaterOrEqual(b.max.y, y + StageArtConfig.ViewHalfHeight - 1e-3f, "위 끝이 보인다 " + at);
            }
        }

        float before = 0f;
        for (int n = 0; n < art.backgroundLayers.Length; n++)
        {
            float f = art.backgroundLayers[n].follow;
            float moved = StageVisuals.LayerOffset(minX, f) - StageVisuals.LayerOffset(maxX, f);
            Assert.Greater(moved, before, $"{art.backgroundLayers[n].sprite.name}: 앞 겹이 뒤 겹보다 빨리 흘러야 한다");
            before = moved;
        }
    }

    // ---------------- 그림 깔기 ----------------

    [Test]
    public void Build_TilesGroundAndBothPlatformSets_AndHidesOldLines()
    {
        var ground = new GameObject("Ground");
        var gcol = ground.AddComponent<BoxCollider2D>();
        gcol.size = new Vector2(26f, FieldLayout.PlatformThickness * 2f);
        ground.transform.position = new Vector3(13f, FieldBounds.GroundY - FieldLayout.PlatformThickness, 0f);
        var glr = ground.AddComponent<LineRenderer>();

        var normal = NewPlatformSet("TestPlatforms_Normal", boss: false, width: 2.8f, pos: new Vector2(3.2f, 1.35f));
        var boss = NewPlatformSet("TestPlatforms_Boss", boss: true, width: 3.0f, pos: new Vector2(8.9f, 2.7f));
        boss.SetActive(false); // 실제 씬처럼 보스 무대는 꺼진 채 시작

        var visuals = new GameObject("StageVisuals").AddComponent<StageVisuals>();
        visuals.Art = TestPrefabs.StageArt; // 게임 씬과 같은 그림 묶음
        // 실제 씬에선 직렬화 참조(2026-11-05 2b — 예전엔 이름·타입으로 씬을 뒤졌다)
        visuals.Ground = ground.transform;
        visuals.PlatformSets = new[] { normal.GetComponent<PlatformSet>(), boss.GetComponent<PlatformSet>() };
        visuals.Build();
        visuals.Build(); // 두 번 불러도 한 번만 깔린다

        Assert.IsFalse(glr.enabled, "땅의 옛 선이 그대로 보인다");
        var rows = visuals.transform.Find("GroundTiles");
        Assert.IsNotNull(rows);
        Assert.AreEqual(StageVisuals.GroundRows, rows.childCount);
        var (gl, gr, gt) = Extent(rows.GetChild(0));
        Assert.AreEqual(0f, gl, Px, "땅 타일 왼쪽 끝");
        Assert.AreEqual(26f, gr, Px, "땅 타일이 필드 폭을 다 안 덮는다");
        Assert.AreEqual(FieldBounds.GroundY + TestPrefabs.StageArt.SurfaceLift, gt, Px, "땅 타일 윗면이 지면이 아니다");
        Assert.AreEqual(104, rows.GetChild(0).childCount, "땅 한 줄 = 0.25유닛 타일 104장");

        foreach (var set in new[] { normal, boss })
        {
            var platform = set.transform.GetChild(0);
            Assert.IsFalse(platform.GetComponent<LineRenderer>().enabled, $"{set.name} 발판의 옛 선이 그대로다");
            var tiles = platform.Find("Tiles");
            Assert.IsNotNull(tiles, $"{set.name} 발판에 타일이 없다(꺼진 보스 무대도 깔아 둬야 한다)");
            Assert.AreEqual(1, platform.childCount, "두 번 깔렸다");
            var col = platform.GetComponent<BoxCollider2D>();
            var (l, r, t) = Extent(tiles);
            Assert.AreEqual(platform.position.x - col.size.x / 2f, l, Px, "발판 그림 왼쪽 끝이 판정과 다르다");
            Assert.AreEqual(platform.position.x + col.size.x / 2f, r, Px, "발판 그림 오른쪽 끝이 판정과 다르다(마지막 장 자르기)");
            Assert.AreEqual(platform.position.y + col.size.y / 2f + TestPrefabs.StageArt.SurfaceLift, t, Px, "발판 그림 윗면이 밟는 높이와 다르다");
        }

        var bg = visuals.transform.Find("Background");
        Assert.IsNotNull(bg);
        Assert.AreEqual(TestPrefabs.StageArt.backgroundLayers.Length, bg.childCount, "배경이 두 번 깔렸거나 겹이 빠졌다");
        Assert.AreEqual(StageVisuals.BackgroundOrder, bg.GetChild(0).GetComponentInChildren<SpriteRenderer>().sortingOrder);
        Assert.AreEqual((float)TestPrefabs.StageArt.backgroundScale, bg.localScale.x, 1e-6f, "배경이 정수배가 아니다");
    }

    const float Px = 1f / StageArtConfig.PixelsPerUnit; // 1픽셀

    /// <summary>한 줄로 놓인 타일들의 왼쪽·오른쪽 끝과 윗면(그림 크기로 계산 — 꺼진 오브젝트도 잴 수 있게).</summary>
    static (float left, float right, float top) Extent(Transform strip)
    {
        float l = float.MaxValue, r = float.MinValue, t = float.MinValue;
        foreach (var sr in strip.GetComponentsInChildren<SpriteRenderer>(true)) // 발판은 Tiles 아래 끝 마감(L·R)이 가운데 줄 안에 있다(2026-12-08)
        {
            var c = sr.transform;
            Vector3 s = sr.sprite.bounds.size;
            l = Mathf.Min(l, c.position.x - s.x / 2f);
            r = Mathf.Max(r, c.position.x + s.x / 2f);
            t = Mathf.Max(t, c.position.y + s.y / 2f);
        }
        return (l, r, t);
    }

    static GameObject NewPlatformSet(string name, bool boss, float width, Vector2 pos)
    {
        var parent = new GameObject(name);
        parent.AddComponent<PlatformSet>().bossArena = boss;
        var p = new GameObject("Platform_0");
        p.transform.SetParent(parent.transform, false);
        p.transform.position = pos;
        p.AddComponent<BoxCollider2D>().size = new Vector2(width, FieldLayout.PlatformThickness);
        p.AddComponent<LineRenderer>();
        return parent;
    }

    // ---------------- 그림 파일 ----------------

    [Test]
    public void FigmaArt_IsImportedPixelExact()
    {
        var set = TestPrefabs.StageArt; // 게임 씬의 StageVisuals가 쓰는 그림 묶음
        AssertSprite(set.groundTop, "ground_top", 64f, new Vector2(0.25f, 0.25f));
        AssertSprite(set.groundDirt, "ground_dirt", 64f, new Vector2(0.25f, 0.25f));
        AssertSprite(set.platformTile, "platform_tile", 64f, new Vector2(0.25f, 0.25f)); // 2026-12-08 사용자 — 타일 16px·PPU 64 = 도트 2(11-18엔 도트 1이었다)
        var names = new[] { "bg_sky", "bg_mountains_far", "bg_mountains_near", "bg_field" };
        for (int i = 0; i < names.Length; i++) AssertSprite(set.backgroundLayers[i].sprite, names[i], 128f, new Vector2(5f, 2.8125f));
        AssertSprite(set.portal, "portal", 128f, new Vector2(0.25f, 0.5f));
    }

    [Test]
    public void Portal_GetsFigmaArt_AtDotScale_StandingOnGround_KeepsItsArtColors()
    {
        var go = new GameObject("TestPortal");
        go.transform.position = new Vector3(FieldLayout.BossPortalX, FieldBounds.GroundY + FieldLayout.BossPortalHeight / 2f, 0f);
        go.transform.localScale = new Vector3(0.7f, 1.56f, 1f); // 예전 흰 원을 문 모양으로 늘린 배율
        go.AddComponent<SpriteRenderer>();
        var portal = go.AddComponent<BossPortal>();
        var set = TestPrefabs.StageArt;
        var art = set.portal;

        portal.ApplyArt(art, set.portalScale);

        var sr = go.GetComponent<SpriteRenderer>();
        Assert.AreSame(art, sr.sprite);
        Assert.AreEqual(new Vector3(DotScale.Value, DotScale.Value, 1f), go.transform.localScale, "포탈은 공통 도트 배율(2026-11-09 — 예전 1.5배는 사용자 2026-10-24 결정, 도트 통일로 2배)");
        Assert.AreEqual(FieldBounds.GroundY, go.transform.position.y - art.bounds.size.y * set.portalScale / 2f, 1e-4f,
            "포탈이 땅 위에 안 서 있다");
        Assert.AreEqual(FieldLayout.BossPortalX, go.transform.position.x, 1e-4f);
        Assert.AreEqual(Color.white, portal.unlockedColor, "열린 포탈은 그림 색 그대로(밝기만 깜빡) — 보라를 곱하면 탁해진다");
        Assert.AreEqual(BossPortal.LockedArtColor, portal.lockedColor);
    }

    static void AssertSprite(Sprite s, string name, float ppu, Vector2 size)
    {
        Assert.IsNotNull(s, name + " 그림이 없다");
        Assert.AreEqual(name, s.name, "그림 묶음의 칸에 다른 그림이 들어갔다");
        Assert.AreEqual(ppu, s.pixelsPerUnit, 1e-4f, name + " 픽셀/유닛");
        Assert.AreEqual(FilterMode.Point, s.texture.filterMode, name + "이 흐리게(Bilinear) 들어왔다");
        Assert.AreEqual(size.x, s.bounds.size.x, 1e-4f, name + " 가로 크기");
        Assert.AreEqual(size.y, s.bounds.size.y, 1e-4f, name + " 세로 크기");
    }

    [Test]
    public void CharacterArt_IsDrawnOneToOne()
    {
        // 캐릭터 그림은 PPU 64 = 배율 1로 도트 2(2026-12-12).
        foreach (var name in new[] { "char_mage", "char_gunner", "char_blade", "char_druid" })
        {
            string meta = File.ReadAllText(Path.Combine(Application.dataPath, "Sprites", "Prototype", name + ".png.meta"));
            StringAssert.Contains("spritePixelsToUnits: 64", meta, name);
            StringAssert.Contains("filterMode: 0", meta, name + " — 흐림 필터(Bilinear)면 도트가 번진다");
            StringAssert.DoesNotContain("textureCompression: 1", meta, name + " — 압축하면 도트에 얼룩이 생긴다");
        }
        Assert.AreEqual(0.5f, EntitySizeConfig.PlayerHeight, 1e-6f, "판정 높이가 바뀌면 캐릭터 그림 배율도 같이 봐야 한다");
    }
}

}
