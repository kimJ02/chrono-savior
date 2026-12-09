using NUnit.Framework;
using ChronoSavior.Core;
using ChronoSavior.Systems;

namespace ChronoSavior.Tests.PlayMode
{
    /// <summary>
    /// 전시회 체험 모드(2026-12-09, 브랜치 `Exhibition_mode`) — 육성 상태별 프로필(초반·중반·후반), 체험 프로필은 1·2챕터를 열되 각 챕터는 1스테이지부터(깬 기록 없음), 날짜를 안 쓴다.
    /// 순서(1-5 → 1-보스 → 2-5 → 2-보스)와 결과 화면 버튼 규칙도 본다. 실제 씬 전환(`Begin`·`PortalToBoss`가 `GameFlow.StartStage`를 부름)은 에디터에서 직접 확인.
    /// </summary>
    public class ExhibitionRunTests
    {
        [TearDown]
        public void Teardown() => ExhibitionRun.ResetForTests();

        [Test]
        public void Steps_AreStage5ThenBoss_ForBothChapters()
        {
            Assert.AreEqual(4, ExhibitionRun.Steps.Length);
            Assert.AreEqual((1, ChapterConfig.StagesPerChapter), ExhibitionRun.Steps[0]);
            Assert.AreEqual((1, ChapterConfig.BossStage), ExhibitionRun.Steps[1]);
            Assert.AreEqual((2, ChapterConfig.StagesPerChapter), ExhibitionRun.Steps[2]);
            Assert.AreEqual((2, ChapterConfig.BossStage), ExhibitionRun.Steps[3]);
            Assert.AreEqual("1-5", ExhibitionRun.StepLabel(0));
            Assert.AreEqual("1-보스", ExhibitionRun.StepLabel(1));
        }

        [Test]
        public void HuntStep_AlwaysGoesOnToBoss()
        {
            ExhibitionRun.SetStateForTests(0, false);
            var b = ExhibitionRun.ResultButtons(RunEndReason.Dead);
            Assert.AreEqual(ExhibitionRun.ResultAction.Next, b.right.action);
            Assert.AreEqual("다음: 1-보스", b.right.label);
            Assert.AreEqual(ExhibitionRun.ResultAction.Title, b.left.action, "사냥은 재도전이 없다");
            Assert.AreEqual(ExhibitionRun.ResultAction.Next, ExhibitionRun.ResultButtons(RunEndReason.Timeout).right.action);
        }

        [Test]
        public void BossStep_RetryOnce_ThenNext()
        {
            ExhibitionRun.SetStateForTests(1, false);
            Assert.AreEqual(ExhibitionRun.ResultAction.Retry, ExhibitionRun.ResultButtons(RunEndReason.Dead).left.action, "보스에서 쓰러지면 다시 도전");
            Assert.AreEqual(ExhibitionRun.ResultAction.Retry, ExhibitionRun.ResultButtons(RunEndReason.Timeout).left.action, "시간 초과도 진 것");
            Assert.AreEqual(ExhibitionRun.ResultAction.Title, ExhibitionRun.ResultButtons(RunEndReason.BossDead).left.action, "이겼으면 재도전 없음");
            Assert.AreEqual("다음: 2-5", ExhibitionRun.ResultButtons(RunEndReason.BossDead).right.label);

            ExhibitionRun.SetStateForTests(1, true);
            Assert.AreEqual(ExhibitionRun.ResultAction.Title, ExhibitionRun.ResultButtons(RunEndReason.Dead).left.action, "재도전은 한 번뿐");
            Assert.AreEqual(ExhibitionRun.ResultAction.Next, ExhibitionRun.ResultButtons(RunEndReason.Dead).right.action, "져도 다음 단계로는 간다");
        }

        [Test]
        public void LastStep_EndsExhibition()
        {
            ExhibitionRun.SetStateForTests(3, false);
            var b = ExhibitionRun.ResultButtons(RunEndReason.BossDead);
            Assert.AreEqual(ExhibitionRun.ResultAction.Title, b.right.action);
            Assert.AreEqual("체험 끝", b.right.label);
        }

        [Test]
        public void WithoutFlow_NothingMoves()
        {
            Assert.IsFalse(ExhibitionRun.Do(null, ExhibitionRun.ResultAction.Next));
            ExhibitionRun.SetStateForTests(0, false);
            Assert.IsFalse(ExhibitionRun.PortalToBoss(null));
            Assert.AreEqual(0, ExhibitionRun.StepIndex, "흐름이 없으면 단계가 안 넘어간다");
        }

        [Test]
        public void LobbyHook_OnlyWhileWaitingInExhibitionLobby()
        {
            Assert.IsFalse(ExhibitionRun.ShouldStartFromLobby, "체험 중이 아니면 평소 스테이지 입장");
            ExhibitionRun.SetStateForTests(0, false);
            Assert.IsFalse(ExhibitionRun.ShouldStartFromLobby, "이미 단계를 돌고 있으면 로비 대기 아님");
            Assert.IsFalse(ExhibitionRun.StartFromLobby(null));
        }

        [Test]
        public void PortalToBoss_NotWhenInactive()
        {
            Assert.IsFalse(ExhibitionRun.Active);
            Assert.IsFalse(ExhibitionRun.PortalToBoss(null), "체험 중이 아니면 평소 포탈 처리");
        }

        [Test]
        public void GrowthNames_AreEarlyMidLate()
        {
            CollectionAssert.AreEqual(new[] { "초반", "중반", "후반" }, SavePresets.ExhibitionGrowthNames);
            Assert.AreEqual(SavePresets.ExhibitionGrowthNames.Length, SavePresets.ExhibitionGrowthBlurbs.Length);
        }

        [Test]
        public void Profiles_ByGrowth()
        {
            var early = SavePresets.BuildExhibition(CharacterId.Mage, 0, 0);
            Assert.AreEqual(6, early.level);
            Assert.AreEqual(MageBranch.Explosion, early.mageBranch);
            Assert.AreEqual(2, early.mageTier, "Lv.6 = SP 5 → 1+2층");

            var mid = SavePresets.BuildExhibition(CharacterId.Gunner, 1, 1);
            Assert.AreEqual(16, mid.level);
            Assert.AreEqual(GunnerBranch.Installer, mid.gunnerBranch);
            Assert.AreEqual(5, mid.gunnerTier);
            Assert.AreEqual(0, mid.upgrades.atk, "중반은 강화 없음");

            var late = SavePresets.BuildExhibition(CharacterId.Blade, 1, 2);
            Assert.AreEqual(BladeBranch.Storm, late.bladeBranch);
            Assert.AreEqual(5, late.bladeTier);
            Assert.AreEqual(15, late.upgrades.atk);
            int relics = 0;
            foreach (var s in late.items.stacks) if (s.count > 0) relics++;
            Assert.Greater(relics, 0, "후반은 유물 각성");
        }

        [Test]
        public void EveryGrowth_OpensBothChapters_FromStageOne()
        {
            for (int g = 0; g < 3; g++)
            {
                var p = SavePresets.BuildExhibition(CharacterId.Mage, 0, g);
                Assert.IsTrue(p.exhibitionUnlock, $"육성 {g}");
                for (int c = 1; c <= ChapterConfig.PlayableChapters; c++)
                {
                    Assert.IsTrue(p.IsRegionOpen(c), $"육성 {g} 챕터 {c}");
                    for (int st = 1; st <= ChapterConfig.StagesPerChapter; st++)
                    {
                        Assert.AreEqual(st == 1, p.IsStageOpen(c, st), $"육성 {g} {c}-{st} — 1스테이지만 열림(나머지는 포탈로)");
                        Assert.IsFalse(p.IsStageCleared(c, st), $"육성 {g} {c}-{st} 깬 기록 없음(잠금만 해제)");
                    }
                    Assert.IsFalse(p.IsStageOpen(c, ChapterConfig.BossStage), $"육성 {g} {c}-보스는 1~5를 깨야 열림");
                    Assert.IsFalse(p.IsBossCleared(c), $"육성 {g} 챕터 {c} 보스 깬 기록 없음");
                }
                Assert.IsFalse(p.IsRegionOpen(ChapterConfig.PlayableChapters + 1), "아직 없는 챕터는 그대로 닫힘");
            }
        }

        [Test]
        public void ExhibitionProfile_NeverSpendsDays()
        {
            var p = SavePresets.BuildExhibition(CharacterId.Gunner, 0, 1);
            int before = p.doomDays;
            p.SpendDay();
            Assert.AreEqual(before, p.doomDays, "체험은 날짜를 안 쓴다");
            p.doomDays = 0;
            Assert.IsTrue(p.CanEnterStage, "날짜가 0이어도 들어간다");
        }

        [Test]
        public void NormalProfile_KeepsOriginalLocks()
        {
            var p = new PlayerProfile();
            Assert.IsFalse(p.exhibitionUnlock);
            Assert.IsFalse(p.IsStageOpen(1, 2), "평소 프로필은 1-1을 깨야 1-2");
            Assert.IsFalse(p.IsRegionOpen(2));
            int before = p.doomDays;
            p.SpendDay();
            Assert.AreEqual(before - 1, p.doomDays);
        }

        [Test]
        public void Begin_WithoutFlow_DoesNothing()
        {
            Assert.IsFalse(ExhibitionRun.Begin(null, new PlayerProfile()));
        }
    }
}
