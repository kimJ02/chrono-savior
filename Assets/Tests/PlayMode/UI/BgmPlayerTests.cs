using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ChronoSavior.Core;
using ChronoSavior.UI;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>배경음(2026-12-05 사운드팩) — 어느 화면에서 어느 곡을 고르는지, 징글(격파·사망)이 곡을 바꾸고 새 판에서 놓이는지, 파일이 실제로 있는지.</summary>
public class BgmPlayerTests
{
    int savedMaster, savedBgm;
    BgmPlayer player;

    [SetUp]
    public void Setup()
    {
        savedMaster = GameSettings.MasterVolume;
        savedBgm = GameSettings.BgmVolume;
        GameSettings.MasterVolume = GameSettings.VolumeMax;
        GameSettings.BgmVolume = 8;
        GameState.Reset();
        RunEvents.Reset();
        CombatEvents.Reset();
        RunState.Reset();
    }

    [TearDown]
    public void Teardown()
    {
        if (player != null) Object.DestroyImmediate(player.gameObject);
        GameSettings.MasterVolume = savedMaster;
        GameSettings.BgmVolume = savedBgm;
        GameState.Reset();
        RunEvents.Reset();
        CombatEvents.Reset();
        RunState.Reset();
    }

    BgmPlayer NewPlayer() => player = new GameObject("TestBgmPlayer").AddComponent<BgmPlayer>();

    // ───────── 곡 고르는 표 ─────────

    [Test]
    public void Plan_TitleAndLobby_HaveTheirOwnTracks()
    {
        Assert.AreEqual("title", BgmPlan.For(GameScene.Title, 1, RunMode.Normal, false));
        Assert.AreEqual("lobby", BgmPlan.For(GameScene.Lobby, 2, RunMode.Normal, false));
    }

    [Test]
    public void Plan_Run_StageTrackByChapter_BossTrackOnlyOnBossStage()
    {
        Assert.AreEqual("stage_1", BgmPlan.For(GameScene.Run, 1, RunMode.Normal, false));
        // 사냥 곡은 1챕터 것뿐이라 2챕터도 같은 곡(2챕터 곡이 오면 MaxStageChapter를 올린다)
        Assert.AreEqual(BgmPlan.Stage(BgmPlan.MaxStageChapter), BgmPlan.For(GameScene.Pause, 2, RunMode.Normal, false));
        Assert.AreEqual("boss_1", BgmPlan.For(GameScene.Run, 1, RunMode.Boss, false));
        Assert.AreEqual("boss_2", BgmPlan.For(GameScene.Pause, 2, RunMode.Boss, false));
        // 중간 보스(N-5 포탈)는 일반 스테이지 곡이 이어진다.
        Assert.AreEqual(BgmPlan.Stage(2), BgmPlan.For(GameScene.Run, 2, RunMode.Boss, true));
    }

    [Test]
    public void Plan_ResultIsSilent_AndLockedChaptersReuseLastTrack()
    {
        Assert.IsNull(BgmPlan.For(GameScene.Result, 1, RunMode.Normal, false));
        Assert.AreEqual("stage_" + BgmPlan.MaxStageChapter, BgmPlan.Stage(5));
        Assert.AreEqual("boss_" + BgmPlan.MaxBossChapter, BgmPlan.Boss(3));
        Assert.AreEqual("clear_1", BgmPlan.Clear(0));
    }

    [Test]
    public void Plan_Stingers()
    {
        Assert.IsTrue(BgmPlan.IsStinger("dead"));
        Assert.IsTrue(BgmPlan.IsStinger("clear_1"));
        Assert.IsFalse(BgmPlan.IsStinger("lobby"));
        Assert.IsFalse(BgmPlan.IsStinger("boss_1"));
        Assert.IsFalse(BgmPlan.IsStinger(null));
    }

    /// <summary>키가 가리키는 파일이 실제로 `Resources/Audio/Bgm/`에 있어야 한다 — 파일 이름이 틀리면 조용히 안 나서 여기서 잡는다.</summary>
    [Test]
    public void AllTracks_ExistInResources()
    {
        string[] keys = { BgmPlan.Title, BgmPlan.Lobby, BgmPlan.Dead };
        foreach (var k in keys) Assert.IsNotNull(Resources.Load<AudioClip>("Audio/Bgm/" + k), k);
        for (int c = 1; c <= BgmPlan.MaxStageChapter; c++) Assert.IsNotNull(Resources.Load<AudioClip>("Audio/Bgm/" + BgmPlan.Stage(c)), BgmPlan.Stage(c));
        for (int c = 1; c <= BgmPlan.MaxBossChapter; c++) Assert.IsNotNull(Resources.Load<AudioClip>("Audio/Bgm/" + BgmPlan.Boss(c)), BgmPlan.Boss(c));
        for (int c = 1; c <= BgmPlan.MaxClearChapter; c++) Assert.IsNotNull(Resources.Load<AudioClip>("Audio/Bgm/" + BgmPlan.Clear(c)), BgmPlan.Clear(c));
    }

    // ───────── 재생기 ─────────

    [UnityTest]
    public IEnumerator Player_FollowsScreens_Lobby_Run_Boss_Result()
    {
        var p = NewPlayer();
        GameState.Set(GameScene.Title);
        Assert.AreEqual("title", p.WantedKey);

        GameState.Set(GameScene.Lobby);
        yield return null;
        Assert.AreEqual("lobby", p.PlayingKey, "아무것도 안 울리던 중이면 첫 프레임에 바로 걸린다");

        RunState.Begin(2, RunMode.Normal, 3);
        GameState.Set(GameScene.Run);
        Assert.AreEqual("stage_1", p.WantedKey, "2챕터도 사냥 곡은 1챕터 것(2챕터 곡이 오기 전까지)");

        GameState.Set(GameScene.Pause);
        Assert.AreEqual("stage_1", p.WantedKey, "일시정지는 곡을 바꾸지 않는다(음량만 줄인다)");
        GameState.Set(GameScene.Run);

        RunState.Begin(1, RunMode.Boss, ChapterConfig.BossStage);
        RunEvents.RaiseBossFieldEntered();
        Assert.AreEqual("boss_1", p.WantedKey);

        GameState.Set(GameScene.Result);
        Assert.IsNull(p.WantedKey, "결과 화면은 조용히");
    }

    [Test]
    public void Player_BossDefeated_PlaysClearStinger_HoldsThroughResult_ReleasedByNewRun()
    {
        var p = NewPlayer();
        RunState.Begin(2, RunMode.Boss, ChapterConfig.BossStage);
        GameState.Set(GameScene.Run);
        Assert.AreEqual("boss_2", p.WantedKey);

        RunEvents.RaiseBossDefeated();
        Assert.AreEqual("clear_2", p.WantedKey);
        Assert.IsTrue(p.StingerHold);

        GameState.Set(GameScene.Result); // 1.6초 뒤 결과 화면 — 징글은 그대로
        Assert.AreEqual("clear_2", p.WantedKey);

        // 결과 → 새 판: 징글을 놓고 새 판 곡으로
        RunState.Begin(1, RunMode.Normal, 1);
        GameState.Set(GameScene.Run);
        Assert.IsFalse(p.StingerHold);
        Assert.AreEqual("stage_1", p.WantedKey);
    }

    [Test]
    public void Player_PlayerDied_PlaysDead_ReleasedByLobby()
    {
        var p = NewPlayer();
        RunState.Begin(1, RunMode.Normal, 2);
        GameState.Set(GameScene.Run);

        CombatEvents.RaisePlayerDied();
        // 사망 곡은 2026-12-05 꺼 둠(BgmPlan.PlayDeathTrack) — 켜져 있으면 "dead", 꺼져 있으면 조용히(예전 사망 효과음만).
        string expected = BgmPlan.PlayDeathTrack ? "dead" : null;
        Assert.AreEqual(expected, p.WantedKey);
        Assert.IsTrue(p.StingerHold, "사망 뒤엔 새 판·로비 전까지 곡을 새로 고르지 않는다");
        GameState.Set(GameScene.Result);
        Assert.AreEqual(expected, p.WantedKey, "사망 직후 결과 화면이 떠도 그대로");

        GameState.Set(GameScene.Lobby);
        Assert.IsFalse(p.StingerHold);
        Assert.AreEqual("lobby", p.WantedKey);
    }

    [Test]
    public void Player_PauseDuringStinger_DoesNotChangeTrack()
    {
        var p = NewPlayer();
        RunState.Begin(1, RunMode.Boss, ChapterConfig.BossStage);
        GameState.Set(GameScene.Run);
        RunEvents.RaiseBossDefeated();
        GameState.Set(GameScene.Pause);
        GameState.Set(GameScene.Run); // 일시정지에서 돌아오는 건 새 판이 아니다
        Assert.AreEqual("clear_1", p.WantedKey);
        Assert.IsTrue(p.StingerHold);
    }

    [UnityTest]
    public IEnumerator Player_TrackChange_FadesOutThenSwitches_AndVolumeFollowsSetting()
    {
        var p = NewPlayer();
        GameState.Set(GameScene.Lobby);
        yield return null;
        Assert.AreEqual("lobby", p.PlayingKey);

        RunState.Begin(1, RunMode.Normal, 1);
        GameState.Set(GameScene.Run);
        yield return new WaitForSecondsRealtime(1.0f); // 줄이는 0.6초 + 새 곡 걸기
        Assert.AreEqual("stage_1", p.PlayingKey);

        yield return new WaitForSecondsRealtime(1.2f); // 키우는 1초
        Assert.Greater(p.CurrentVolume, 0f);

        GameSettings.BgmVolume = 0;
        yield return null;
        Assert.AreEqual(0f, p.CurrentVolume, 1e-4f, "배경음 설정 0이면 소리가 안 난다");
    }
}

}
