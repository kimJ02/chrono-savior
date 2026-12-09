using System.IO;
using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Systems
{
    /// <summary>
    /// 전시회 체험 모드(2026-12-09, 브랜치 `Exhibition_mode` 전용 — 사용자 "내일 전시회, 체험용 5~10분 빌드").
    /// 타이틀 "체험 시작" → 캐릭터 → 빌드 → 육성 상태를 고르고(`UI/Screens/ExhibitionScreen`) **로비로** 간다(사용자 "체험 시작하면 일단 로비로").
    /// 로비에서 던전(스테이지 고르기)에 들어가면 어느 칸을 골랐든 아래 네 단계를 처음부터 잇는다
    /// (사용자 2026-12-09 "1-5 → 1스테이지 보스 → 2-5 → 2스테이지 보스 하고 끝, 5분 정도"):
    /// **1-5 사냥(90초) → 1-보스 → 2-5 사냥(90초) → 2-보스** → 타이틀.
    ///
    /// - 사냥(5스테이지)에서 100마리를 잡고 포탈(F)을 타면 **중간 보스를 건너뛰고** 그 챕터 보스로 바로 간다(<see cref="PortalToBoss"/>, 사용자 결정).
    /// - 사냥에서 쓰러지거나 시간이 다 돼도 결과 화면에서 다음 단계(보스)로 간다.
    /// - 보스에서 지면(쓰러짐·시간 초과) **한 번만** "다시 도전"을 고를 수 있고, 두 번째도 지면 다음 단계로(사용자 결정).
    /// - 스테이지 잠금과 멸망 날짜는 건너뛴다 — <see cref="GameFlow.StartStage"/>를 바로 부르고 날짜를 안 쓴다. 로비는 시작할 때 한 번만(단계 사이엔 결과 화면 → 다음 단계).
    /// - 프로필은 체험마다 새로 만들어 전용 슬롯(<see cref="ProfileSlot"/>)에 덮어쓴다 — 앞사람 진행이 안 남는다. 슬롯 1~3(교수님 시나리오)은 안 건드린다.
    /// - 결과 화면 버튼은 <see cref="ResultButtons"/>가 정한다(`RunResultScreen`). 일시정지 "나가기"는 체험을 끝내고 타이틀로(`PauseMenu`).
    /// </summary>
    public static class ExhibitionRun
    {
        /// <summary>체험 모드 스위치 — 이 브랜치의 게임은 켜져 있다. 테스트는 끄고 돈다(<c>TestSaveSandbox</c>) — 켜짐은 <c>ExhibitionRunTests</c>가 본다.</summary>
        public static bool Enabled = true;

        /// <summary>체험 프로필을 쓰는 슬롯 파일 번호(slot_8.json) — 슬롯 1~3·직업 테스트(9)와 안 겹친다.</summary>
        public const int ProfileSlot = 8;

        /// <summary>체험 순서 — (챕터, 스테이지). 보스 스테이지 = <see cref="ChapterConfig.BossStage"/>.</summary>
        public static readonly (int chapter, int stage)[] Steps =
        {
            (1, ChapterConfig.StagesPerChapter), (1, ChapterConfig.BossStage),
            (2, ChapterConfig.StagesPerChapter), (2, ChapterConfig.BossStage),
        };

        /// <summary>체험 중인가(타이틀에서 시작해 타이틀로 돌아갈 때까지).</summary>
        public static bool Active { get; private set; }
        /// <summary>지금 단계(<see cref="Steps"/> 칸 번호).</summary>
        public static int StepIndex { get; private set; }
        /// <summary>체험을 시작해 로비에 있고 아직 던전에 안 들어갔나 — 들어가는 순간 <see cref="StartFromLobby"/>가 1-5로 보낸다.</summary>
        public static bool WaitingInLobby { get; private set; }

        /// <summary>
        /// 로비 스테이지 고르기가 이걸로 물어본다 — 체험 로비에서 던전에 들어가면 고른 칸 대신 체험 순서로.
        /// 체험 슬롯(<see cref="ProfileSlot"/>)을 쓰고 있을 때만(체험 중에 타이틀로 나가 다른 슬롯을 불러오면 평소대로).
        /// </summary>
        public static bool ShouldStartFromLobby => Active && WaitingInLobby && SaveService.Slot == ProfileSlot;

        /// <summary>지금 보스에서 재도전을 이미 썼나 — 다음 단계로 넘어가면 다시 false.</summary>
        public static bool BossRetryUsed { get; private set; }

        public static bool IsBossStep => Active && Steps[StepIndex].stage == ChapterConfig.BossStage;
        public static bool IsLastStep => StepIndex >= Steps.Length - 1;

        /// <summary>"1-5" · "1-보스" — 그 단계 이름.</summary>
        public static string StepLabel(int index) =>
            index >= 0 && index < Steps.Length ? ChapterConfig.StageLabel(Steps[index].chapter, Steps[index].stage) : "";

        /// <summary>이 끝남에 "다시 도전"을 줄 수 있나 — 보스 단계에서 졌고(격파가 아니고) 아직 재도전을 안 썼을 때만.</summary>
        public static bool CanRetry(RunEndReason reason) => IsBossStep && reason != RunEndReason.BossDead && !BossRetryUsed;

        public enum ResultAction { Next, Retry, Title }

        /// <summary>
        /// 결과 화면 버튼 둘(왼쪽 = 다시 입장 칸, 오른쪽 = 마을로 칸)의 글자와 동작.
        /// 오른쪽(기본 선택)은 늘 앞으로(다음 단계 / 마지막이면 체험 끝), 왼쪽은 재도전이 되면 "다시 도전", 아니면 "처음으로".
        /// </summary>
        public static ((string label, ResultAction action) left, (string label, ResultAction action) right) ResultButtons(RunEndReason reason)
        {
            var right = IsLastStep ? ("체험 끝", ResultAction.Title) : ($"다음: {StepLabel(StepIndex + 1)}", ResultAction.Next);
            var left = CanRetry(reason) ? ("다시 도전", ResultAction.Retry) : ("처음으로", ResultAction.Title);
            return (left, right);
        }

        /// <summary>
        /// 체험을 시작한다 — 프로필을 전용 슬롯에 쓰고 그 슬롯으로 로비에 들어간다. 받아들이지 않으면(전환 중·쓰기 실패) false.
        /// </summary>
        public static bool Begin(GameFlow flow, PlayerProfile profile, System.Action<bool> done = null)
        {
            if (flow == null || profile == null || flow.IsTransitioning) return false;
            profile.exhibitionUnlock = true; // 날짜를 안 쓰고 1·2챕터가 열린 프로필
            try { File.WriteAllText(SaveService.SlotPath(ProfileSlot), JsonUtility.ToJson(profile, true)); }
            catch (System.Exception e) { Debug.LogWarning($"[ExhibitionRun] 체험 프로필을 쓰지 못했다: {e.Message}"); return false; }
            Active = true;
            WaitingInLobby = true;
            StepIndex = 0;
            BossRetryUsed = false;
            if (flow.EnterSlot(ProfileSlot, done)) return true; // 타이틀 "불러오기"와 같은 길 — 로비 씬을 불러온 뒤 이 슬롯을 읽는다
            Active = false;
            WaitingInLobby = false;
            return false;
        }

        /// <summary>체험 로비에서 던전에 들어갔다(`StageSelectScreen.TryEnter`) — 고른 칸과 상관없이 첫 단계(1-5)부터.</summary>
        public static bool StartFromLobby(GameFlow flow, System.Action<bool> done = null)
        {
            if (flow == null || !ShouldStartFromLobby) return false;
            StepIndex = 0;
            BossRetryUsed = false;
            if (!StartStep(flow, done)) return false;
            WaitingInLobby = false;
            return true;
        }

        /// <summary>
        /// 사냥 단계에서 포탈을 탔다(`GameFlow`가 부른다) — 다음 단계(그 챕터 보스)로 바로 간다. 체험 중 사냥 단계가 아니면 false(평소 포탈 처리로).
        /// </summary>
        public static bool PortalToBoss(GameFlow flow, System.Action<bool> done = null)
        {
            if (flow == null || !Active || IsBossStep || IsLastStep) return false;
            StepIndex++;
            BossRetryUsed = false;
            return StartStep(flow, done);
        }

        /// <summary>결과 화면 버튼이 부른다.</summary>
        public static bool Do(GameFlow flow, ResultAction action, System.Action<bool> done = null)
        {
            if (flow == null || !Active) return false;
            switch (action)
            {
                case ResultAction.Retry:
                    if (!IsBossStep || BossRetryUsed) return false;
                    BossRetryUsed = true;
                    return StartStep(flow, done);
                case ResultAction.Next:
                    if (IsLastStep) return End(flow, done);
                    StepIndex++;
                    BossRetryUsed = false;
                    return StartStep(flow, done);
                default:
                    return End(flow, done);
            }
        }

        /// <summary>체험을 끝내고 타이틀로(일시정지 메뉴의 나가기도 여기로 오면 다음 사람이 바로 시작할 수 있다).</summary>
        public static bool End(GameFlow flow, System.Action<bool> done = null)
        {
            Active = false;
            WaitingInLobby = false;
            StepIndex = 0;
            BossRetryUsed = false;
            return flow != null && flow.EnterTitle(done);
        }

        static bool StartStep(GameFlow flow, System.Action<bool> done)
        {
            var s = Steps[StepIndex];
            return flow.StartStage(s.chapter, s.stage, done, spendDay: false); // 체험은 멸망 날짜를 안 쓴다
        }

        /// <summary>테스트용 — 상태를 처음으로.</summary>
        public static void ResetForTests()
        {
            Active = false;
            WaitingInLobby = false;
            StepIndex = 0;
            BossRetryUsed = false;
        }

        /// <summary>테스트용 — 파일·전환 없이 체험 중 상태로(결과 버튼 규칙만 볼 때).</summary>
        public static void SetStateForTests(int step, bool retryUsed)
        {
            Active = true;
            WaitingInLobby = false;
            StepIndex = Mathf.Clamp(step, 0, Steps.Length - 1);
            BossRetryUsed = retryUsed;
        }
    }
}
