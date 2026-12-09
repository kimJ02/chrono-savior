using UnityEngine;
using UnityEngine.UI;
using ChronoSavior.Core;
using ChronoSavior.Systems;

namespace ChronoSavior.UI
{
    /// <summary>
    /// 전시회 체험 설정 창(2026-12-09, 브랜치 `Exhibition_mode` 전용 — 사용자 "캐릭터 선택 → 빌드 선택 → 육성 상태 선택" → 로비 → 던전에 들어가면 1-5 → 1-보스 → 2-5 → 2-보스).
    /// 타이틀 "체험 시작"이 연다. 한 창에 세 줄(캐릭터 3 · 빌드 2 · 육성 상태 3)과 [뒤로]·[체험 시작] — 고르면 <see cref="ExhibitionRun.Begin"/>.
    ///
    /// **모양을 코드로 짓는다(프리팹 없음)** — 하루짜리 전시용이라 세이브 슬롯 창의 직업 테스트 줄(`SaveSlotScreen`)과 같은 방식으로 기존 창 그림
    /// (설정 창 틀·제목판·버튼, 세이브 슬롯 창과 같은 자리·크기)을 재사용한다. 전시가 끝나고 계속 쓰게 되면 다른 화면처럼 프리팹으로 옮길 것.
    /// 키보드: 격자 3칸(↑↓←→), Enter·Space·Z로 고르기, ESC 닫기.
    /// </summary>
    public class ExhibitionScreen : PxScreen
    {
        static ExhibitionScreen instance;
        bool open;

        /// <summary>판에 이 화면이 붙어 있나 — 없으면 타이틀이 경고를 띄운다(메뉴 "Chrono Savior/판에 빠진 화면 붙이기").</summary>
        public static bool Available => instance != null;
        public static bool IsOpen => instance != null && instance.open;
        public static void Open() { if (instance != null) instance.open = true; }
        public static void Close() { if (instance != null) instance.open = false; }

        protected override bool Modal => true;
        protected override bool WantsVisible => open && ExhibitionRun.Enabled && GameState.Current == GameScene.Title;
        protected override NavLayout Layout => NavLayout.Grid;
        protected override int NavColumns => 3;

        static readonly CharacterId[] Characters = { CharacterId.Mage, CharacterId.Gunner, CharacterId.Blade };
        static readonly string[] CharacterNames = { "마법사", "메카닉", "살수" };
        /// <summary>갈래 이름 — 번호는 <see cref="SavePresets.BuildClassTest"/>와 같다(0·1).</summary>
        static readonly string[,] BranchNames = { { "폭발", "중력" }, { "레이저", "설치" }, { "집중", "폭풍" } };

        /// <summary>고른 것 — 테스트가 읽는다.</summary>
        public int CharacterIndex { get; private set; }
        public int Branch { get; private set; }
        public int Growth { get; private set; } = 1; // 기본 "중반"

        readonly PxButton[] characterButtons = new PxButton[3];
        readonly PxButton[] branchButtons = new PxButton[2];
        readonly PxButton[] growthButtons = new PxButton[3];
        Text summary;

        static readonly Color Picked = Px.Hex(0xfac70e);
        static readonly Color Normal = Color.white;
        static readonly Color Ink = Px.Hex(0x3b2414);

        protected override void Awake()
        {
            base.Awake();
            instance = this;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (instance == this) instance = null;
        }

        // 세이브 슬롯 창(SaveSlotScreenView)과 같은 틀 자리·크기 — 그림이 늘어나지 않게
        const float FrameX = 65f, FrameY = 29f, FrameW = 512f, FrameH = 304f;
        const float LabelX = 90f, LabelW = 86f;
        const float Col0 = 185f, ColStep = 106f, BtnW = 96f, BtnH = 32f;
        const float RowChar = 58f, RowBranch = 104f, RowGrowth = 150f, RowButtons = 286f;

        protected override void Build()
        {
            if (instance == null) instance = this;
            Px.FullFill(Root, "Dim", new Color(0f, 0f, 0f, 0.6f));
            var board = Px.Board(Root);
            Px.Image(board, "Frame", PxArt.Get("Settings/window"), FrameX, FrameY, FrameW, FrameH).raycastTarget = true;
            Px.Image(board, "TitlePlate", PxArt.Get("Common/title_plate"), 250f, 7f, 128f, 32f);
            Px.Text(board, "Title", "체험 설정", 250f, 7f, 128f, 32f, 14, Color.white).WithOutline(Px.Ink);

            RowLabel(board, "캐릭터", RowChar);
            RowLabel(board, "빌드", RowBranch);
            RowLabel(board, "육성 상태", RowGrowth);

            // 격자 3칸 — 줄마다 3칸씩 넣어야 ↑↓가 같은 칸으로 간다(빌드 줄·버튼 줄의 셋째 칸은 숨긴 빈칸)
            for (int i = 0; i < 3; i++)
            {
                int k = i;
                characterButtons[i] = AddNav(Choice(board, "Character" + i, CharacterNames[i], i, RowChar, () => PickCharacter(k)));
            }
            for (int i = 0; i < 2; i++)
            {
                int k = i;
                branchButtons[i] = AddNav(Choice(board, "Branch" + i, "", i, RowBranch, () => Branch = k));
            }
            AddNav(Hidden(board, "BranchPad", RowBranch));
            for (int i = 0; i < 3; i++)
            {
                int k = i;
                growthButtons[i] = AddNav(Choice(board, "Growth" + i, SavePresets.ExhibitionGrowthNames[i], i, RowGrowth, () => Growth = k));
            }

            summary = Px.Text(board, "Summary", "", FrameX + 24f, 192f, FrameW - 48f, 58f, 11, Ink, TextAnchor.UpperCenter);
            Px.Text(board, "Keys", "← → 이동 · C 점프 · Z 공격 · X 스킬 · ↓ 발판 아래로 · ESC 일시정지",
                    FrameX + 24f, 254f, FrameW - 48f, 20f, 10, Ink);

            AddNav(Choice(board, "Back", "뒤로", 0, RowButtons, Close));
            AddNav(Choice(board, "Start", "체험 시작", 1, RowButtons, StartExhibition));
            AddNav(Hidden(board, "ButtonPad", RowButtons));
        }

        static void RowLabel(RectTransform board, string text, float y) =>
            Px.Text(board, "Label_" + text, text, LabelX, y, LabelW, BtnH, 13, Ink, TextAnchor.MiddleLeft);

        static PxButton Choice(RectTransform board, string name, string label, int col, float y, System.Action onClick) =>
            Px.TextButton(board, name, PxArt.Get("Common/button"), Col0 + col * ColStep, y, BtnW, BtnH, label, 13, Normal, onClick);

        static PxButton Hidden(RectTransform board, string name, float y)
        {
            var b = Px.TextButton(board, name, PxArt.Get("Common/button"), Col0 + 2 * ColStep, y, BtnW, BtnH, "", 13, Normal, null);
            b.Interactable = false;
            b.gameObject.SetActive(false);
            return b;
        }

        void PickCharacter(int k)
        {
            CharacterIndex = k;
            Branch = Mathf.Clamp(Branch, 0, 1);
        }

        protected override void OnShown() => SelectNav(0);

        protected override void OnEscape() => Close();

        protected override void Refresh()
        {
            for (int i = 0; i < 3; i++) SetColor(characterButtons[i], i == CharacterIndex);
            for (int i = 0; i < 2; i++)
            {
                var t = LabelOf(branchButtons[i]);
                if (t != null) t.text = BranchNames[CharacterIndex, i];
                SetColor(branchButtons[i], i == Branch);
            }
            for (int i = 0; i < 3; i++) SetColor(growthButtons[i], i == Growth);

            summary.text = $"{CharacterNames[CharacterIndex]} · {BranchNames[CharacterIndex, Branch]} · {SavePresets.ExhibitionGrowthNames[Growth]}\n" +
                           $"{SavePresets.ExhibitionGrowthBlurbs[Growth]}\n" +
                           "로비 → 던전 입장 → 1-5 → 1-보스 → 2-5 → 2-보스";
        }

        static Text LabelOf(PxButton b) => b != null ? b.GetComponentInChildren<Text>(true) : null;

        static void SetColor(PxButton b, bool picked)
        {
            var t = LabelOf(b);
            if (t != null) t.color = picked ? Picked : Normal;
        }

        /// <summary>지금 고른 것으로 만든 체험 프로필 — 테스트가 쓴다.</summary>
        public PlayerProfile BuildProfile() => SavePresets.BuildExhibition(Characters[CharacterIndex], Branch, Growth);

        void StartExhibition()
        {
            var flow = Flow;
            Close();
            if (!ExhibitionRun.Begin(flow, BuildProfile(), CommonPopup.AlertIfTransitionFails("체험 시작")))
                CommonPopup.Alert("체험 시작", "체험을 시작하지 못했다.\n다시 시도해 줘.");
        }
    }
}
