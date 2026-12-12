using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Core;
using ChronoSavior.World;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// **화면의 도트 크기는 하나다**(2026-11-09 사용자, 배율 2 — `Core.DotScale`). 월드에 그려지는 실제 그림이 모두 같은 도트 배율인지 에셋 값으로 확인한다.
/// 그림 없는 임시 도형 몹(128px 매끈한 도형)은 그림이 들어올 때 맞춘다(제외). 이펙트는 `MageVfxTests`·`MechanicAssassinVfxTests`가 배율을 본다.
/// </summary>
public class DotScaleTests
{
#if UNITY_EDITOR
    static T Load<T>(string path) where T : Object
    {
        var a = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
        Assert.IsNotNull(a, path);
        return a;
    }

    /// <summary>그림 높이(유닛)가 그 그림을 화면 도트 배율로 그린 높이인가.</summary>
    static void AssertDot(string what, Sprite sprite, float worldHeight) =>
        Assert.AreEqual(DotScale.Units(sprite.rect.height), worldHeight, 1e-3f, $"{what}: 도트 배율 {DotScale.Value}이 아니다");

    /// <summary>캐릭터는 배율 1로 그리므로(PlayerRig·LobbyAvatar) 그림 크기가 곧 화면 크기 — 자세 그림과 마법사 손 오브까지 전부 도트 2(2026-12-12 사용자 "모든 사이즈를 2배로").</summary>
    [Test]
    public void Characters_AreDrawnAtDotScale()
    {
        var art = Load<CharacterArtSet>("Assets/Data/Characters/CharacterArtSet.asset");
        foreach (var s in art.sprites) if (s != null) AssertDot(s.name, s, s.bounds.size.y);
        int frames = 0;
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:SpriteFlipbook", new[] { "Assets/Data/Characters/Anim" }))
            foreach (var f in Load<SpriteFlipbook>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid)).frames) { AssertDot(f.name, f, f.bounds.size.y); frames++; }
        Assert.Greater(frames, 0);
    }

    [Test]
    public void EnemiesWithRealArt_AreDrawnAtDotScale()
    {
        var catalog = Load<MonsterCatalog>("Assets/Data/Enemies/MonsterCatalog.asset");
        int checkedCount = 0;
        foreach (var data in catalog.types)
        {
            if (data == null) continue;
            // 지역 그림(2026-11-17 팀원 몬스터 8종) — 칸마다 모든 프레임이 PPU 128이고 높이 = 픽셀 × 그 칸의 도트 배율(보통 2, 오크통 4 — 덩치 큰 종류 예외).
            if (data.regionSkins != null && data.regionSkins.Length > 0)
            {
                foreach (var skin in data.regionSkins)
                {
                    Assert.IsTrue(skin.dotScale == DotScale.Value || data.type == EnemyType.Brute, $"몹 {data.name}: 도트 {skin.dotScale} — 2가 아닌 건 오우거 자리만");
                    var frames = new System.Collections.Generic.List<Sprite>(skin.move.frames) { skin.hit };
                    foreach (var f in frames)
                    {
                        Assert.IsNotNull(f, $"몹 {data.name}: 빈 프레임");
                        Assert.AreEqual(DotScale.GridPixelsPerUnit, f.pixelsPerUnit, 1e-4f, $"몹 {data.name} {f.name}: PPU 128");
                        Assert.AreEqual(skin.move.frames[0].rect.size, f.rect.size, $"몹 {data.name} {f.name}: 프레임 크기가 같아야 움직일 때 안 흔들린다");
                    }
                    Assert.AreEqual(skin.move.frames[0].rect.height * skin.dotScale / DotScale.GridPixelsPerUnit, skin.VisualHeight, 1e-4f);
                    checkedCount++;
                }
                continue; // 지역 그림이 모든 지역을 덮으면 옛 sprite는 안 쓰인다
            }
            if (data.sprite == null) continue; // 임시 도형 몹은 그림이 들어올 때
            AssertDot("몹 " + data.name, data.sprite, data.visualHeight);
            checkedCount++;
        }
        Assert.Greater(checkedCount, 0, "그림 있는 몹이 하나는 있어야 한다");
    }

    [Test]
    public void Stage_BackgroundPortalAndTiles_AreAtDotScale()
    {
        var art = Load<StageArtSet>("Assets/Data/Stages/StageArt_Forest.asset");
        foreach (var l in art.backgroundLayers)
            Assert.AreEqual(DotScale.Value * l.sprite.pixelsPerUnit / DotScale.GridPixelsPerUnit, art.backgroundScale, 1e-4f, l.sprite.name);
        Assert.AreEqual(DotScale.Value * art.portal.pixelsPerUnit / DotScale.GridPixelsPerUnit, art.portalScale, 1e-4f, "포탈");
        foreach (var tile in new[] { art.groundTop, art.groundDirt, art.platformTile })
            Assert.AreEqual(DotScale.GridPixelsPerUnit / DotScale.Value, tile.pixelsPerUnit, 1e-4f, tile.name + ": 타일은 PPU 64(그대로 깔면 도트 2 — 2026-12-08 사용자, 배경·캐릭터와 같은 굵기)");
    }

    /// <summary>캐릭터 그림 발이 판정 원 바닥(발)에 맞는다 — 기준점이 아래에서 (판정 반지름 ÷ 그림 높이).</summary>
    [Test]
    public void CharacterSprite_FeetSitOnTheGround()
    {
        var art = Load<CharacterArtSet>("Assets/Data/Characters/CharacterArtSet.asset");
        var s = art.SpriteOf(CharacterId.Mage);
        float pivotFromBottom = s.pivot.y / s.pixelsPerUnit;
        Assert.AreEqual(EntitySizeConfig.PlayerRadius, pivotFromBottom, 0.01f, "그림 발 = 판정 원 바닥");
    }
#endif
}

}
