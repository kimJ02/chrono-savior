using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ChronoSavior.Characters;
using ChronoSavior.Core;
using ChronoSavior.Systems;
using ChronoSavior.UI;
using ChronoSavior.World;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 로비 씬(`10_Lobby`, 2026-11-05 씬 분할 2차 3-2) — **씬 파일 자체**를 불러와 구성을 본다(흐름 없이 씬만). 게임 흐름이 이 씬을 불러오고 내리는 건 `GameBootTests`가 본다(3-4).
/// 로비 월드·그림만 있는 아바타·땅 그림이 있고, 전투 것(플레이어·스포너·전투 담당)은 없다. 내리면 로비 창구가 빈다.
/// </summary>
public class LobbySceneTests
{
    const string LobbyScene = "10_Lobby";

    [UnitySetUp]
    public IEnumerator Setup()
    {
        ProfileService.Reset();
        WorldView.Reset();
        FieldLayout.SetBossArena(false);
        GameState.Set(GameScene.Lobby);
        yield return SceneManager.LoadSceneAsync(LobbyScene, LoadSceneMode.Additive);
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator Teardown()
    {
        var scene = SceneManager.GetSceneByName(LobbyScene);
        if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        GameState.Reset();
        WorldView.Reset();
        ProfileService.Reset();
    }

    static T[] InLobby<T>() where T : Component =>
        SceneManager.GetSceneByName(LobbyScene).GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToArray();

    [Test]
    public void LobbyScene_HasTheLobbyWorld_AndNoCombatObjects()
    {
        var world = InLobby<LobbyWorld>().Single();
        var avatar = InLobby<LobbyAvatar>().Single();
        Assert.AreSame(avatar.transform, world.Player, "로비 월드가 걷게 하는 건 그림만 있는 아바타");
        Assert.AreSame(world, WorldView.Lobby, "로비 월드가 화면 창구에 꽂힌다");
        Assert.IsEmpty(InLobby<PlayerRig>(), "로비엔 전투의 플레이어가 없다");
        Assert.IsEmpty(InLobby<EnemySpawner>());
        Assert.IsEmpty(InLobby<CombatDirector>());
        Assert.IsEmpty(InLobby<PlatformSet>(), "로비엔 발판이 없다");
        Assert.IsEmpty(InLobby<Camera>(), "카메라는 상주 씬 하나뿐");
    }

    [Test]
    public void LobbyScene_DrawsItsGround_FromAnInertCollider()
    {
        var visuals = InLobby<StageVisuals>().Single();
        Assert.IsNotNull(visuals.transform.Find("GroundTiles"), "땅 그림을 깐다");
        var ground = visuals.Ground.GetComponent<BoxCollider2D>();
        Assert.IsFalse(ground.enabled, "땅 판정은 꺼 둔다 — 그림 크기 입력용(로비엔 물리가 없다)");
    }

    [Test]
    public void Avatar_WearsTheProfileCharacter()
    {
        var avatar = InLobby<LobbyAvatar>().Single();
        Assert.AreEqual(ProfileService.Current.character, avatar.Shown);
        var set = avatar.Art.AnimSetOf(ProfileService.Current.character);
        Assert.IsNotNull(set, "그 캐릭터는 애니메이션이 있다");
        Assert.AreSame(set, avatar.GetComponent<ChronoSavior.Characters.CharacterFlipbook>().Set, "로비 아바타의 플립북이 그 캐릭터 묶음을 돈다(2026-11-17)");
        CollectionAssert.Contains(set.idle.frames, avatar.GetComponent<SpriteRenderer>().sprite, "가만히 있으면 서기 그림");
    }

    /// <summary>복도(2026-12-12) — 카메라가 어디에 있어도 배경 네 층과 땅이 화면을 빈틈없이 덮는다. 산까지는 한 장이라 뒤집어 이은 자국이 없다.</summary>
    [Test]
    public void LobbyCorridor_BackgroundAndGroundCoverTheViewEverywhere()
    {
        var world = InLobby<LobbyWorld>().Single();
        var background = world.transform.Find("Background");
        Assert.AreEqual(4, background.childCount, "하늘·먼 산·가까운 산·들판");
        for (int i = 0; i < 3; i++) Assert.AreEqual(1, background.GetChild(i).childCount, background.GetChild(i).name + "는 한 장으로 끝까지 덮는다");

        var ground = InLobby<StageVisuals>().Single().transform.Find("GroundTiles").GetComponentsInChildren<SpriteRenderer>();
        for (float x = FieldBounds.MinX; x <= FieldBounds.MinX + LobbyWorld.CorridorWidth; x += 0.5f)
        {
            world.Player.position = new Vector3(x, world.Player.position.y, 0f);
            world.FollowCamera();
            float left = LobbyWorld.CameraX(x) - StageArtConfig.ViewHalfWidth, right = LobbyWorld.CameraX(x) + StageArtConfig.ViewHalfWidth;
            foreach (Transform layer in background)
            {
                var parts = layer.GetComponentsInChildren<SpriteRenderer>();
                Assert.LessOrEqual(parts.Min(p => p.bounds.min.x), left, $"{layer.name} 왼쪽 틈 (x={x})");
                Assert.GreaterOrEqual(parts.Max(p => p.bounds.max.x), right, $"{layer.name} 오른쪽 틈 (x={x})");
            }
            Assert.LessOrEqual(ground.Min(p => p.bounds.min.x), left + 0.001f, "땅 왼쪽");
            Assert.GreaterOrEqual(ground.Max(p => p.bounds.max.x), right - 0.001f, "땅 오른쪽");
        }
    }

    /// <summary>건물은 월드 도트 배율(2)대로 그려지고 밑동이 땅에 닿는다 — 그림 PPU와 `BuildingSize`가 어긋나면 뜨거나 묻힌다.</summary>
    [Test]
    public void LobbyBuildings_UseTheWorldDotScale()
    {
        var parts = InLobby<LobbyWorld>().Single().transform.Find("LobbyBuildings").GetComponentsInChildren<SpriteRenderer>();
        Assert.AreEqual(LobbyWorld.Buildings.Length, parts.Length);
        foreach (var p in parts)
        {
            Assert.AreEqual(DotScale.Units(p.sprite.rect.height), p.bounds.size.y, 0.001f, p.name + " 도트 배율");
            Assert.AreEqual(LobbyWorld.BuildingSize, p.bounds.size.y, 0.001f, p.name + " 크기");
        }
    }

    /// <summary>마을 소품 — 그림이 다 있고, 월드 도트 배율대로 그려지고, 배경 앞·건물 뒤다.</summary>
    [Test]
    public void LobbyProps_AllDrawnBehindBuildings()
    {
        var parts = InLobby<LobbyWorld>().Single().transform.Find("LobbyProps").GetComponentsInChildren<SpriteRenderer>();
        Assert.AreEqual(LobbyWorld.Props.Length, parts.Length, "그림을 못 찾은 소품이 있다");
        foreach (var p in parts)
        {
            Assert.AreEqual(DotScale.Units(p.sprite.rect.height), p.bounds.size.y, 0.001f, p.name + " 도트 배율");
            Assert.GreaterOrEqual(p.bounds.min.y, FieldBounds.GroundY - 0.001f, p.name + " 땅에 묻혔다");
            Assert.That(p.sortingOrder, Is.GreaterThan(LobbyWorld.FieldOrder).And.LessThan(-50), p.name + " 정렬");
        }
    }

    [UnityTest]
    public IEnumerator UnloadingTheLobby_EmptiesTheLobbyView()
    {
        yield return SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName(LobbyScene));
        Assert.IsNull(WorldView.Lobby, "로비 씬을 내리면 로비 창구가 빈다");
    }
}

}
