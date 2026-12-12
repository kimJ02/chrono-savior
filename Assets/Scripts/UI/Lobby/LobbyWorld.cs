using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Core;
using ChronoSavior.Systems;
using ChronoSavior.World;

namespace ChronoSavior.UI
{
    /// <summary>
    /// 걸어 다니는 로비 — Figma "Page 1"(로비 뼈대): 땅 위에 건물 넷(환생 · 가챠 · 훈련소 · 던전), 캐릭터가 걸어가서 들어간다
    /// (사용자 2026-10-24 "ㅇㅇ 바꾸고"). 원본·예전 로비는 탭 화면이었다.
    ///   - 환생 → 시간 회귀 · 가챠 → 유물 개방 · 훈련소 → 각성창(전문화·원정 강화) · 던전 → 스테이지 선택.
    ///   - **로비는 지금처럼 시간이 멈춘 채(timeScale 0)** 캐릭터만 실제 시간으로 좌우로 걷는다 — 공격·몹·스포너가 전부 "로비에선 시간이
    ///     멈춘다"는 전제로 돌아가서(로비에서 Z를 눌러도 아무것도 안 나가게), 물리 이동 대신 위치만 옮긴다.
    ///   - **점프는 순전히 꾸밈이다**(2026-11-18, 사용자 "로비에서 점프가 안 되는데 점프할 수 있게 해줄래") — 로비엔 발판이
    ///     없고 바닥 한 줄뿐이라 점프로 갈 수 있는 곳이 따로 없다. 그래도 **C(점프 키)를 눌렀을 때 전투와 똑같이 반응은 해야
    ///     한다**고 판단해, 물리(Rigidbody2D) 없이 <see cref="UpdateJump"/>가 직접 포물선(원본 점프 속도·전투 중력과 같은 값)으로
    ///     `player.position.y`를 올렸다 내렸다 한다 — 물리 시뮬레이션이 아니라 좌우 걷기와 같은 방식(시간이 멈춘 채 실제 시간으로).
    ///     땅에 내려오면 끝, 그 사이 Animator의 Grounded만 꺼서(<see cref="LobbyAvatar.SetGrounded"/>) JumpFall 클립이 돈다.
    ///   - **건물·배경 그림은 사용자가 올린 로비 그림 7장**(2026-11-06, <see cref="Buildings"/>·<see cref="BuildBackground"/>) — 건물 넷(환생=우주
    ///     성당, 가챠=수정 분수, 훈련소=과녁 사격장, 던전=해골 게이트) + 배경 3겹(하늘·먼 산·가까운 산). **전부 `SpriteRenderer`·Transform 배율 1**로
    ///     통일했다(2026-11-06 팀 지적 — 건물은 UI 캔버스(100 PPU)였고 배경은 Transform 배율 3이라 그림마다 규격이 따로였다). 배경 그림은 그래서
    ///     룰: **PPU를 맞추고 Transform 배율은 건드리지 않는다.** 배경 그림 크기는 **점 보간 2배(640×360→1280×720, 배율은 1 그대로)** —
    ///     3배(1920×1080, 전투 배경 베낌, "작업환경을 크게 잡았다" 지적) → 2배 → 팀 요청으로 원본 640×360(배율 1)까지 줄여봤는데, 원본은
    ///     화면(7.5×4.22유닛)보다 작아서(5×2.8125유닛) 가장자리에 빈 틈이 생겼다(그 틈에 비치던 `StageVisuals`의 구버전 숲 배경도 2026-11-08에
    ///     꺼버려서 — `StageVisuals.IncludeBackground` — 이젠 틈이 그냥 빈 화면으로 보인다). 그래서 **다시 2배로** — 화면을 여유 있게(가로 1.25·
    ///     세로 0.7유닛) 덮으면서도 정수 배라 도트는 고르다. ⚠️ 땅 타일·건물(PPU 64)과 도트 굵기가 같다(건물은 2026-12-12에 맞췄다).
    ///     건물은 이전엔 Figma 공용 창 틀에 이름·아이콘만 붙인 자리표시였다(뼈대의 회색 상자 자리) — 이제 실제 그림을 그대로 쓴다.
    ///   - 로비는 자기 씬(`10_Lobby`)이라 발판이 없다(2026-11-05 씬 분할 2차 3단계 — 예전엔 전투 씬의 발판을 숨겼다). 들어가기: 건물 앞에서 F 또는 ↑.
    ///   - **씬이 켜지면 스스로 준비한다**(<see cref="EnterLobby"/>, `OnEnable`) — 흐름(`GameFlow`, 3층)은 이 화면(4층)을 모르므로 부르지 않는다.
    ///     전환이 실패해 멈췄던 로비가 다시 켜져도 같은 준비를 한 번 더 할 뿐이다(건물은 한 번만 세우고, 캐릭터 시작 자리도 처음 한 번만).
    ///   - **옆으로 긴 복도**(2026-12-12 사용자): 왼쪽에서 나와 건물을 지나 오른쪽 끝 던전으로 간다. 카메라가 캐릭터를 따라가고 배경은 층마다 느리게 흐른다.
    ///     2026-10-28의 "한 화면에 다 보이게"를 뒤집은 결정이다 — 대신 던전까지 약 6초로 묶었다. 건물은 도트 배율 2로 키웠다
    ///     ("건물이 다닥다닥, 화면에 빈 공간이 많다"는 지적 — 배율 1일 땐 화면 높이의 1/4뿐이라 위가 다 하늘이었다).
    /// </summary>
    /// <remarks>로비 화면(`LobbyHud`)이 읽는 창구(<see cref="ILobbyView"/>, `WorldView.Lobby`)도 이 컴포넌트다(2026-11-05 2b — 예전엔 정적 `Instance`).</remarks>
    public class LobbyWorld : MonoBehaviour, ILobbyView
    {
        public struct Building { public string Name, Art; public float X; public float NameFromTop; public System.Action Open; }

        /// <summary>로비 그림(건물·배경) 자리 — `Assets/Resources/Art/Figma/Lobby/`(UI 아님·128 PPU·`FigmaArtImporter`). 가운데 피벗.</summary>
        public const string ArtFolder = "Art/Figma/Lobby/";

        /// <summary>건물 자리 — 월드 x(유닛), 복도 왼쪽→오른쪽 순서.
        /// <see cref="Building.Art"/>는 <see cref="ArtFolder"/> 아래 파일 이름(확장자 빼고).</summary>
        public static readonly Building[] Buildings =
        {
            new Building { Name = "환생", Art = "building_regression", X = 4.5f, NameFromTop = -5, Open = RegressionScreen.Open },
            new Building { Name = "가챠", Art = "building_gacha", X = 9f, NameFromTop = -5, Open = RelicScreen.Open },
            new Building { Name = "훈련소", Art = "building_awaken", X = 13.5f, NameFromTop = 24, Open = AwakenScreen.Open },
            new Building { Name = "던전", Art = "building_dungeon", X = 18f, NameFromTop = 18, Open = StageSelectScreen.Open },
        };

        /// <summary>마을 소품(2026-12-12 사용자 "소품 채우기") — 그림 이름(<see cref="ArtFolder"/> 아래 `prop_*`), 가운데 x, 땅에서 띄운 높이(그림 도트).
        /// 꾸밈뿐이라 판정이 없다. 앞에 적은 것이 뒤에 그려진다. 건물을 가리지 않게 건물 사이 빈칸에만 둔다.</summary>
        public static readonly (string art, float x, float lift)[] Props =
        {
            // 시작 자리
            ("prop_tree", 0.6f, 0), ("prop_bush", 2.65f, 0), ("prop_sign", 2.3f, 0), ("prop_lamp", 3f, 0),
            // 환생 ~ 가챠
            ("prop_fence", 6.1f, 0), ("prop_fence", 7.1f, 0), ("prop_tree", 6.75f, 0), ("prop_bush", 6.05f, 0), ("prop_bush", 7.5f, 0),
            // 가챠 ~ 훈련소: 가로등 둘 사이에 깃발 줄
            ("prop_garland", 11.2f, 48), ("prop_lamp", 10.35f, 0), ("prop_lamp", 12.05f, 0), ("prop_crates", 11.2f, 0),
            // 훈련소 ~ 던전
            ("prop_fence", 15.3f, 0), ("prop_fence", 16.3f, 0), ("prop_tree_small", 15.8f, 0), ("prop_banner", 15.1f, 0), ("prop_banner", 16.4f, 0), ("prop_bush", 16.2f, 0),
            // 오른쪽 끝
            ("prop_tree", 20.3f, 0), ("prop_lamp", 19.5f, 0),
        };

        /// <summary>복도 길이(유닛) — 왼쪽 끝은 <see cref="FieldBounds.MinX"/>. 땅 그림(일반 무대 26유닛)보다 짧아야 한다.</summary>
        public const float CorridorWidth = 20.5f;
        /// <summary>캐릭터가 나오는 곳 — 복도 왼쪽.</summary>
        public const float StartX = 1.75f;
        public static float XOf(int index) => Buildings[index].X;
        /// <summary>이만큼 가까우면 건물 앞이다(유닛) — 건물 반폭 안쪽.</summary>
        public const float EnterRange = 1f;
        /// <summary>복도 양 끝에서 이만큼 안쪽까지만 걷는다 — 캐릭터가 화면 끝에 잘리지 않게.</summary>
        public const float WalkMargin = 0.5f;

        /// <summary>캐릭터가 x에 있을 때 카메라 가로 자리 — 복도 밖이 안 보이게 양 끝에서 멈춘다.</summary>
        public static float CameraX(float x) =>
            Mathf.Clamp(x, FieldBounds.MinX + StageArtConfig.ViewHalfWidth, FieldBounds.MinX + CorridorWidth - StageArtConfig.ViewHalfWidth);

        /// <summary>로비 점프 초기 속도 — 전투 <see cref="ChronoSavior.Characters.CharacterMover2D.jumpSpeed"/> 기본값과 같다(원본 960px/s÷100).
        /// 로비는 물리를 안 쓰므로 숫자를 따로 들고 있다 — 전투 점프와 체감이 달라지면 둘 다 같이 바꿀 것.</summary>
        public const float JumpSpeed = 9.6f;
        /// <summary>서 있을 때 바닥 높이 — 점프가 돌아오는 기준. <see cref="EnterLobby"/>가 캐릭터를 처음 놓는 높이와 같다.</summary>
        static float GroundStandY => FieldBounds.GroundY + EntitySizeConfig.PlayerRadius;
        /// <summary>건물 그림 크기(유닛) — 160×160px · 64 PPU = 2.5×2.5유닛(2026-12-12 다시 그림 — 예전 128px는 문이 2배가 된 캐릭터보다 낮았다), 땅 타일·배경과 같은 도트 배율 2(`docs/pixel-standard.md`).</summary>
        public const float BuildingSize = 2.5f;
        /// <summary>건물 글씨 자리 — 건물 위쪽에서 이만큼(그림 도트) 내려온 곳("F / ↑"). 이름은 지붕 높이가 건물마다 달라 <see cref="Building.NameFromTop"/>에 따로 둔다. **"F / ↑"는 2026-11-08에 내렸다** — 원래 102(문 높이 흉내)였는데 건물 중간쯤이라 그림에
        /// 묻혀서 가독성이 떨어진다는 지적(사용자) — 건물마다 문 위치가 달라 "문"에 맞추는 대신, 아예 바닥 타일 바로 위(150 = 아래에서
        /// 10px)로 통일해서 어느 건물이든 땅 가까이 또렷하게 뜨게 했다.</summary>
        public const float DoorFromTop = 150f;
        const float BuildingPx = 160f; // 건물 그림 한 변(도트) — 글씨 자리 계산용

        /// <summary>배경(-100, `StageVisuals`가 재사용하던 숲 그림) 위·건물(-50) 아래 — 가까운 산이 제일 앞.</summary>
        public const int SkyOrder = -99, MountainsFarOrder = -98, MountainsNearOrder = -97, FieldOrder = -96;
        /// <summary>소품 — 배경 앞, 건물 뒤. 목록 순서대로 이 값 바로 아래에 쌓는다(개수만큼).</summary>
        public const int PropsOrder = -60;
        /// <summary>들판 레이어만 올리는 높이(유닛) — 가운데에 두면 풀밭이 땅 타일 뒤에 숨어 나무 끝만 보였다(2026-12-08 캡처). 0.375 = 그림 24px × 배율 2.</summary>
        public const float FieldLift = 0.375f;

        /// <summary>
        /// 배경 층이 카메라를 따라가는 비율(1 = 화면에 붙음, 작을수록 빨리 흐름). 산까지는 그림 한 장(10유닛)으로 복도 끝까지 덮이는 값이다 —
        /// 좌우를 뒤집어 이으면 산이 대칭이라 얼굴처럼 보였다(2026-12-12 목업). 들판만 두 장이다. 복도를 늘리면 `LobbyCorridor` 테스트가 알려 준다.
        /// </summary>
        public const float SkyFollow = 0.96f, MountainsFarFollow = 0.9f, MountainsNearFollow = 0.83f, FieldFollow = 0.4f;
        /// <summary>배경 층을 화면 가장자리보다 더 까는 여유(유닛) — 픽셀 맞춤 때 끝에 틈이 비치지 않게.</summary>
        public const float LayerBleed = 0.05f;

        /// <summary>i번째 건물에서 위쪽으로부터 `fromTop`도트 내려온 곳의 월드 좌표 — 로비 표시가 글씨를 겹쳐 그린다.</summary>
        public static Vector2 LabelWorldPos(int index, float fromTop) =>
            new Vector2(XOf(index), FieldBounds.GroundY + (BuildingPx - fromTop) / BuildingPx * BuildingSize);

        /// <summary>캐릭터가 앞에 서 있는 건물 번호 — 없으면 -1.</summary>
        public int NearIndex { get; private set; } = -1;

        int ILobbyView.NearBuilding => NearIndex;
        Vector2? ILobbyView.AvatarPosition => player != null ? (Vector2)player.position : (Vector2?)null;

        [Tooltip("로비에서 걸어 다닐 캐릭터 — 같은 씬(10_Lobby)의 로비 아바타(LobbyAvatar).")]
        [SerializeField] Transform player;

        /// <summary>씬 검증(`Editor/SceneSetupValidator`)과 테스트가 읽고 넣는다(2026-11-05 2b — 예전엔 Player 태그로 찾았다).</summary>
        public Transform Player { get => player; set => player = value; }

        GameObject root;
        Transform background;
        readonly List<(Transform layer, float follow, float width)> layers = new List<(Transform, float, float)>();
        bool placed;
        bool jumping;
        float jumpVy;

        void OnEnable() => EnterLobby();

        void OnDisable()
        {
            WorldView.Detach(this);
            if (cameraAnchor != null) CameraFollow2D.Untrack(cameraAnchor);
        }

        /// <summary>
        /// 로비 카메라가 붙는 자리 — 가로는 캐릭터를 따라가고(<see cref="FollowCamera"/>) 세로는 땅에 섰을 때 높이 그대로(점프에 화면이 출렁이지 않게).
        /// 10_Lobby에 이 오브젝트의 자식으로 놓여 있다(2026-11-05 생성 책임 2-1 — 예전엔 실행 중에 만들었다). 위치는 준비할 때 지금 무대 기준으로 맞춘다.
        /// </summary>
        [Tooltip("같은 씬(10_Lobby)의 카메라 기준점 — 이 오브젝트의 자식. 위치는 실행 중에 캐릭터를 따라 옮긴다.")]
        [SerializeField] Transform cameraAnchor;

        /// <summary>씬 검증과 테스트가 읽고 넣는다.</summary>
        public Transform CameraAnchor { get => cameraAnchor; set => cameraAnchor = value; }

        void Update()
        {
            // 로비 화면일 때만 걷고 들어간다 — 씬을 불러오는 중(아직 타이틀·전환 중)엔 입력을 받지 않는다.
            if (GameState.Current != GameScene.Lobby || GameState.IsTransitioning) { NearIndex = -1; return; }

            if (player == null) return;
            bool windowOpen = UiModal.Open;
            if (!windowOpen)
            {
                int dir = (GameInput.Right ? 1 : 0) - (GameInput.Left ? 1 : 0);
                if (dir != 0)
                {
                    var pos = player.position;
                    pos.x = Mathf.Clamp(pos.x + dir * PlayerMoveConfig.BaseSpeed * Time.unscaledDeltaTime, FieldBounds.MinX + WalkMargin, FieldBounds.MinX + CorridorWidth - WalkMargin);
                    player.position = pos;
                    if (player.TryGetComponent(out Rigidbody2D rb)) rb.position = pos; // 다음 물리 단계가 되돌리지 않게
                }
                // 전투의 GameInput.JumpDown이 아니라 LobbyJumpDown이다 — JumpDown은 "사냥 중에만" 게이트에 걸려
                // 로비(GameScene.Lobby)에서는 항상 false다(2026-11-18, 아래 GameInput.LobbyJumpDown 주석 참고).
                if (!jumping && GameInput.LobbyJumpDown) { jumping = true; jumpVy = JumpSpeed; }
            }
            UpdateJump(windowOpen);
            FollowCamera();
            NearIndex = Nearest(player.position.x);
            if (!windowOpen && NearIndex >= 0 && (GameInput.InteractDown || GameInput.MenuUpDown)) Buildings[NearIndex].Open();
        }

        /// <summary>
        /// 꾸밈용 점프 포물선 — 물리 없이 직접 적분한다(원본 점프 속도(<see cref="JumpSpeed"/>) + 전투 중력(<see cref="Physics2D.gravity"/>,
        /// 좌우 걷기와 같은 자리에서 쓰는 설정값이라 여기서도 그대로 읽는다 — 로비는 물리 시뮬레이션 자체가 안 돌아서 Rigidbody2D로는 안 됨).
        /// 창이 열려 있으면 좌우 걷기처럼 그대로 멈춰 있는다(진행 중인 점프도 같이 멈춘다 — 다시 닫히면 그 높이에서 이어서 떨어진다).
        /// </summary>
        void UpdateJump(bool windowOpen)
        {
            if (player.TryGetComponent(out LobbyAvatar avatar)) avatar.SetGrounded(!jumping);
            if (!jumping || windowOpen) return;

            jumpVy += Physics2D.gravity.y * Time.unscaledDeltaTime;
            var pos = player.position;
            pos.y += jumpVy * Time.unscaledDeltaTime;
            float groundY = GroundStandY;
            if (pos.y <= groundY) { pos.y = groundY; jumping = false; jumpVy = 0f; }
            player.position = pos;
            if (player.TryGetComponent(out Rigidbody2D rb)) rb.position = pos;
        }

        /// <summary>그 자리에서 들어갈 수 있는 건물(없으면 -1).</summary>
        public static int Nearest(float x)
        {
            int best = -1;
            float bestD = EnterRange;
            for (int i = 0; i < Buildings.Length; i++)
            {
                float d = Mathf.Abs(XOf(i) - x);
                if (d <= bestD) { bestD = d; best = i; }
            }
            return best;
        }


        /// <summary>
        /// 로비 준비 — 창구 등록, 건물 세우기(한 번), 카메라를 캐릭터 자리에, 캐릭터를 시작 자리 땅 위에(처음 한 번).
        /// 씬이 켜질 때(`OnEnable`) 부른다. 몇 번 불러도 같다. 공개인 건 편집 모드 캡처(`Editor/CaptureUiPreview`)가 OnEnable 없이 부르려고.
        /// </summary>
        public void EnterLobby()
        {
            if (!ReferenceEquals(WorldView.Lobby, this)) WorldView.Attach(this);
            if (root == null) Build();
            root.SetActive(true);
            if (player != null && !placed)
            {
                placed = true;
                var pos = new Vector3(StartX, GroundStandY, player.position.z);
                player.position = pos;
                if (player.TryGetComponent(out Rigidbody2D rb)) { rb.position = pos; rb.linearVelocity = Vector2.zero; }
            }
            FollowCamera();
        }

        /// <summary>카메라 기준점과 배경을 지금 캐릭터 자리에 맞춘다. 로비는 시간이 멈춰 있어 부드럽게 옮길 수 없으니 매번 바로 붙인다.</summary>
        public void FollowCamera()
        {
            float camX = CameraX(player != null ? player.position.x : StartX);
            if (cameraAnchor != null) // 씬엔 늘 있다(씬 검증이 본다) — 기준점 없이 도는 테스트용
            {
                cameraAnchor.position = new Vector3(camX, GroundStandY, 0f);
                CameraFollow2D.Track(cameraAnchor, snap: true);
            }
            foreach (var (layer, follow, width) in layers)
                layer.position = new Vector3(LayerLeft(camX, follow) + width / 2f, layer.position.y, 0f);
        }

        /// <summary>
        /// 카메라가 camX일 때 배경 층의 왼쪽 끝. 복도 시작에선 화면 왼쪽 끝보다 <see cref="LayerBleed"/>만큼 바깥이고, 카메라가 갈수록 (1 - follow)만큼 뒤로 흐른다.
        /// </summary>
        public static float LayerLeft(float camX, float follow)
        {
            float travelled = camX - CameraX(FieldBounds.MinX);
            return camX - StageArtConfig.ViewHalfWidth - LayerBleed - travelled * (1f - follow);
        }

        /// <summary>그 층이 복도 끝까지 화면을 덮는 데 필요한 그림 장수.</summary>
        public static int LayerCopies(float follow, float width)
        {
            float end = CameraX(FieldBounds.MinX + CorridorWidth);
            return Mathf.CeilToInt((end + StageArtConfig.ViewHalfWidth + LayerBleed - LayerLeft(end, follow)) / width);
        }

        void Build()
        {
            BuildBackground();
            root = new GameObject("LobbyBuildings");
            root.transform.SetParent(transform, false); // 이 오브젝트(월드 씬)의 자식 — 씬을 내리면 같이 사라진다
            for (int i = 0; i < Buildings.Length; i++) BuildBuilding(Buildings[i], XOf(i));
            BuildProps();
        }

        void BuildProps()
        {
            var parent = new GameObject("LobbyProps").transform;
            parent.SetParent(transform, false);
            for (int i = 0; i < Props.Length; i++)
            {
                var (art, x, lift) = Props[i];
                var sprite = Resources.Load<Sprite>(ArtFolder + art);
                if (sprite == null)
                {
                    Debug.LogWarning("[LobbyWorld] 소품 그림을 못 찾았다 — Resources/" + ArtFolder + art);
                    continue;
                }
                var go = new GameObject(art);
                go.transform.SetParent(parent, false);
                go.transform.position = new Vector3(x, FieldBounds.GroundY + sprite.bounds.extents.y + DotScale.Units(lift), 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = PropsOrder - Props.Length + i;
            }
        }

        /// <summary>
        /// 배경 4겹(하늘·먼 산·가까운 산·들판)을 한 번 세운다 — 가로 자리는 <see cref="FollowCamera"/>가 층마다 다른 빠르기로 옮긴다. Transform 배율은 쓰지 않는다(2026-11-06 팀 지적: PPU를 맞추고 배율은
        /// 건드리지 말 것). **그림 크기 변천**: 3배(1920×1080, 전투 배경 베낌, "작업환경을 크게 잡았다") → 2배 → 원본 640×360(화면보다
        /// 작아 틈 생김) → **다시 2배(1280×720)로 확정(2026-11-08)** — 화면(7.5×4.22유닛)을 여유 있게 덮는 가장 작은 정수 배.
        /// </summary>
        void BuildBackground()
        {
            if (background != null) return;
            var sky = Resources.Load<Sprite>(ArtFolder + "bg_sky");
            var far = Resources.Load<Sprite>(ArtFolder + "bg_mountains_far");
            var near = Resources.Load<Sprite>(ArtFolder + "bg_mountains_near");
            var field = Resources.Load<Sprite>(ArtFolder + "bg_field"); // 맨 앞 들판 언덕·나무(2026-12-08 사용자 배경)
            if (sky == null || far == null || near == null || field == null)
            {
                Debug.LogWarning("[LobbyWorld] 로비 배경 그림을 못 찾았다 — Resources/" + ArtFolder);
                return;
            }

            background = new GameObject("Background").transform;
            background.SetParent(transform, false);
            float y = FieldBounds.GroundY + StageArtConfig.CameraOffsetAt(0f); // 카메라 높이 — 로비는 늘 땅이라 안 변한다
            BackgroundLayer("Sky", sky, SkyOrder, y, SkyFollow);
            BackgroundLayer("MountainsFar", far, MountainsFarOrder, y, MountainsFarFollow);
            BackgroundLayer("MountainsNear", near, MountainsNearOrder, y, MountainsNearFollow);
            BackgroundLayer("Field", field, FieldOrder, y + FieldLift, FieldFollow);
        }

        void BackgroundLayer(string name, Sprite sprite, int order, float y, float follow)
        {
            float width = sprite.bounds.size.x; // 배율은 1(건드리지 않는다) — 그림 자체가 필요한 픽셀 수로 들어온다
            var layer = new GameObject(name).transform;
            layer.SetParent(background, false);
            layer.position = new Vector3(0f, y, 0f);
            int copies = LayerCopies(follow, width);
            for (int i = 0; i < copies; i++)
            {
                var go = new GameObject(name + i);
                go.transform.SetParent(layer, false);
                go.transform.localPosition = new Vector3(i * width, 0f, 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = order;
                sr.flipX = (copies - i) % 2 == 0; // 그림 좌우 끝이 안 맞아 번갈아 뒤집는다 — 마지막 장이 원본이라 두 장이면 왼쪽 끝끼리 만난다(오른쪽 끝끼리는 나무가 고양이 귀처럼 보였다)
            }
            layers.Add((layer, follow, width));
        }

        void BuildBuilding(Building b, float x)
        {
            // SpriteRenderer 하나 = 건물 하나. 160×160px·64 PPU(`FigmaArtImporter`)·Transform 배율 1 = 2.5×2.5유닛. 그림은 가운데 피벗(`pixel-standard.md` 5절 — 임포트 기본값).
            var sprite = Resources.Load<Sprite>(ArtFolder + b.Art);
            if (sprite == null)
            {
                Debug.LogWarning("[LobbyWorld] 건물 그림을 못 찾았다 — Resources/" + ArtFolder + b.Art);
                return;
            }
            var go = new GameObject("Building_" + b.Name);
            go.transform.SetParent(root.transform, false);
            float y = FieldBounds.GroundY + BuildingSize / 2f; // 가운데 피벗 — 그림 밑에 여백이 없어 밑동이 땅에 닿는다
            go.transform.position = new Vector3(x, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = -50; // 배경(-97~-99) 위, 땅(-5)·캐릭터 아래
        }
    }
}
