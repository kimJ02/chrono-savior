using System.Collections.Generic;
using UnityEngine;

namespace ChronoSavior.World
{
    /// <summary>
    /// 1스테이지 그림 — Figma "스테이지 HUD"(124:3)의 배경·땅·발판을 **원본 파일 그대로**(2026-10-24 C안).
    ///
    /// **전투 맵은 프리팹이다(2026-12-08)**: `Assets/Prefabs/Maps/Map_Forest.prefab`의 루트가 이 컴포넌트이고, 그 아래에 땅·발판 두 묶음·
    /// 보스 포탈이 있으며 **타일 그림이 이미 구워져 저장돼 있다**(메뉴 `ChronoSavior/맵 프리팹/타일 다시 굽기`, `Editor/BakeMapPrefabs`).
    /// 그래서 에디터에서 Play 없이도 맵이 보이고, 실행 중엔 이미 깔린 타일을 건너뛰고 배경만 새로 붙인다.
    /// 판정 상자 크기나 그림 묶음을 바꾸면 그 메뉴로 다시 굽는다. 발판 좌표는 아직 `FieldLayout`에도 있어서 둘이 같아야 한다
    /// (`Tests/PlayMode/World/MapPrefabTests`가 본다). 로비(`10_Lobby`)는 프리팹이 아니라 실행 중에 땅 타일을 깐다 — 아래 설명은 그 경로와 굽기 둘 다 같다.
    /// 생성물은 전부 이 오브젝트나 발판의 자식이다:
    /// - **땅**(`Ground`): 선(LineRenderer)을 끄고 64px 타일(원본 32px을 Figma처럼 2배) 세 줄 — 맨 위가 풀, 아래는 흙.
    ///   타일은 한 장씩 놓는다(<see cref="TileStrip"/>).
    /// - **발판**(`PlatformSet` 아래 `Platform_*`): 선을 끄고 16px 풀 타일(Figma가 32px을 반으로 줄인 그림).
    ///   발판 오브젝트의 자식이라 보스 무대로 바뀔 때(전투 담당 `CombatDirector`가 무대에 맞는 `PlatformSet`을 켜고 끈다) 같이 켜지고 꺼진다.
    /// - **배경**: 원본 640×360을 정수 3배로 깔고 카메라를 따라가되 천천히 움직인다(시차). 카메라가 필드 끝에서 끝까지
    ///   가도 그림 가장자리가 안 보이게, 카메라 위치를 그림 안쪽 범위로 옮겨 계산한다(<see cref="BackgroundRawCenter"/>).
    /// - **보스 포탈**: 그림 묶음의 포탈 그림으로 바꾼다 — <see cref="BossPortal.ApplyArt"/>.
    /// 그림은 **스테이지 그림 묶음(<see cref="StageArtSet"/>)에서 직렬화로** 받는다(2026-11-06 에셋 교체 경계 — 예전엔 `Resources/Art/Figma/Stage1/`을 경로 문자열로 읽었다).
    /// 그림을 바꿀 땐 그 에셋만 바꾼다. 그림 파일 가져오기 설정은 `Editor/FigmaArtImporter`.
    /// </summary>
    [DefaultExecutionOrder(100)] // 카메라(`CameraFollow2D.LateUpdate`)가 움직인 뒤에 배경을 맞춘다
    public class StageVisuals : MonoBehaviour
    {
        public const int BackgroundOrder = -100;
        public const int GroundOrder = -5;
        /// <summary>땅 줄 수 — 타일이 0.25유닛(도트 1, PPU 128)이라 6줄 = 깊이 1.5유닛(예전 0.5유닛 타일 3줄과 같은 깊이, 2026-11-18).</summary>
        public const int GroundRows = 6;

        [Tooltip("이 스테이지의 그림 묶음(Assets/Data/Stages/) — 땅·발판·배경·포탈 그림과 그 그림에 딸린 배율·범위.")]
        [SerializeField] StageArtSet art;

        /// <summary>씬 검증과 테스트가 읽고 넣는다.</summary>
        public StageArtSet Art { get => art; set => art = value; }

        [Tooltip("지역별 그림 묶음 — n번째 칸 = n지역, 비거나 범위 밖이면 위의 그림 묶음(구워 둔 것). 사냥이 시작될 때 지금 지역(RunState.Region) 묶음이 " +
                 "구워 둔 것과 다르면 타일을 지우고 그 묶음으로 다시 깐다(2026-12-08 사용자 \"2지역은 파괴된 도시\").")]
        [SerializeField] StageArtSet[] regionArt;

        /// <summary><paramref name="region"/>지역에 쓸 그림 묶음.</summary>
        public StageArtSet ArtForRegion(int region) =>
            regionArt != null && region >= 1 && region <= regionArt.Length && regionArt[region - 1] != null ? regionArt[region - 1] : art;

        [Header("같은 씬의 판정 상자 — 그 위에 그림을 깐다")]
        [Tooltip("땅(LineRenderer가 그려진 판정 상자).")]
        [SerializeField] Transform ground;
        [Tooltip("발판 세트(일반·보스) — 그 아래 Platform_* 마다 타일을 깐다.")]
        [SerializeField] PlatformSet[] platformSets;
        [Tooltip("보스 포탈 — Figma 포탈 그림으로 바꾼다.")]
        [SerializeField] BossPortal portal;

        [Tooltip("이 묶음의 배경(art.background)도 깔지 여부 — 기본 켜짐(전투와 같음). 로비(`10_Lobby`)는 땅·발판 타일만 이 묶음(숲 그림)에서 " +
                 "재사용하고 배경은 `LobbyWorld`가 따로(원본 그림 7장 중 3겹) 그리므로 꺼둔다(2026-11-08 — 꺼두지 않으면 이 숲 배경이 배율 3으로 " +
                 "`LobbyWorld`의 배경 뒤에 깔려서, 로비 배경이 화면보다 작을 때 틈으로 비쳐 보이는 '구버전 배경'처럼 보였다).")]
        [SerializeField] bool includeBackground = true;

        /// <summary>씬 검증(`Editor/SceneSetupValidator`)과 테스트가 읽고 넣는다(2026-11-05 2b — 예전엔 이름·타입으로 씬을 뒤졌다).</summary>
        public Transform Ground { get => ground; set => ground = value; }
        public PlatformSet[] PlatformSets { get => platformSets; set => platformSets = value; }
        public BossPortal Portal { get => portal; set => portal = value; }
        public bool IncludeBackground { get => includeBackground; set => includeBackground = value; }

        Transform background;

        int builtRegion = -1;

        void Start()
        {
            UseRegion(Core.RunState.Region);
            Build();
        }

        /// <summary>
        /// 그 지역의 그림 묶음으로 바꿔 깐다. 사냥 씬은 먼저 뜨고 지역은 그 뒤에 정해지므로(`GameFlow.StartRunAt`이 씬을 부른 뒤 `RunState.Begin`)
        /// 시작할 때 한 번이 아니라 지역이 바뀔 때마다(LateUpdate) 본다.
        /// </summary>
        void UseRegion(int region)
        {
            builtRegion = region;
            var want = ArtForRegion(region);
            if (want == art) return;
            ClearMapArt();
            if (background != null) { Destroy(background.gameObject); background = null; }
            art = want;
            Build();
        }

        /// <summary>깔린 땅·발판 타일을 지운다(바로 — 같은 프레임에 다시 깔 수 있게). 맵 굽기 메뉴도 쓴다.</summary>
        public void ClearMapArt()
        {
            var g = transform.Find("GroundTiles");
            if (g != null) DestroyImmediate(g.gameObject);
            if (platformSets == null) return;
            foreach (var set in platformSets)
                if (set != null)
                    foreach (Transform p in set.transform)
                    {
                        var tiles = p.Find("Tiles");
                        if (tiles != null) DestroyImmediate(tiles.gameObject);
                    }
        }

        /// <summary>
        /// 땅·발판 타일·포탈 그림(<see cref="BuildMapArt"/>)과 배경을 붙인다. 두 번 불러도 한 번만 깐다.
        /// 전투 맵 프리팹(`Assets/Prefabs/Maps/Map_*.prefab`)은 타일이 이미 구워져 있어 실행 중엔 배경만 새로 생긴다.
        /// </summary>
        public void Build()
        {
            if (!BuildMapArt()) return;
            if (includeBackground && background == null) BuildBackground(art.background);
        }

        /// <summary>
        /// 땅·발판 타일과 포탈 그림 — 배경(카메라를 따라 움직임)은 빼고. 이미 깔린 타일은 건너뛴다.
        /// 맵 프리팹 굽기 메뉴(`Editor/BakeMapPrefabs`, 2026-12-08)가 에디터에서 이걸 불러 타일을 프리팹에 저장한다.
        /// </summary>
        public bool BuildMapArt()
        {
            // 포탈 그림은 포탈이 있는 씬(전투)에서만 필요하다 — 로비엔 포탈이 없다. 배경도 `includeBackground`가 꺼져 있으면(로비) 필요 없다.
            if (art == null || art.groundTop == null || art.groundDirt == null || art.platformTile == null
                || (includeBackground && art.background == null)
                || (portal != null && art.portal == null))
            {
                Debug.LogError("[StageVisuals] 스테이지 그림 묶음(StageArtSet)이 비었거나 칸이 빠졌다 — 메뉴 ChronoSavior/씬 구성 검증", this);
                return false;
            }
            Sprite top = art.groundTop, dirt = art.groundDirt;

            if (ground != null) BuildGround(ground.gameObject, top, dirt, art.SurfaceLift);

            if (platformSets != null)
                foreach (var set in platformSets)
                    if (set != null)
                        foreach (Transform child in set.transform)
                            BuildPlatform(child, art);

            if (portal != null) portal.ApplyArt(art.portal, art.portalScale);
            return true;
        }

        void BuildGround(GameObject ground, Sprite top, Sprite dirt, float lift)
        {
            if (transform.Find("GroundTiles") != null) return;
            var lr = ground.GetComponent<LineRenderer>();
            if (lr != null) lr.enabled = false;

            var col = ground.GetComponent<BoxCollider2D>();
            float width = col.size.x * Mathf.Abs(ground.transform.lossyScale.x);
            float centerX = ground.transform.TransformPoint(col.offset).x;
            float surface = Core.FieldBounds.GroundY + lift;
            float tile = top.bounds.size.y; // 0.25유닛(16px 원본, 픽셀/유닛 64 = 도트 2, 2026-12-08)

            var root = new GameObject("GroundTiles").transform;
            root.SetParent(transform, false);
            for (int row = 0; row < GroundRows; row++)
                TileStrip("Row" + row, root, row == 0 ? top : dirt, centerX - width / 2f, surface - tile * row, width, GroundOrder);
        }

        /// <summary>
        /// 발판 그림 — 한 줄(풀 + 밑이 둥근 흙, 양 끝 마감)을 판정 윗면에 단다(2026-12-08 사용자 "떠 있는 땅덩이처럼" → "너무 뚱뚱, 절반으로").
        /// </summary>
        static void BuildPlatform(Transform platform, StageArtSet art)
        {
            var col = platform.GetComponent<BoxCollider2D>();
            if (col == null || platform.Find("Tiles") != null) return;
            var lr = platform.GetComponent<LineRenderer>();
            if (lr != null) lr.enabled = false;

            float width = col.size.x * Mathf.Abs(platform.lossyScale.x);
            // 비활성(보스 무대) 오브젝트는 콜라이더 bounds가 비어 있어서 크기·위치를 직접 계산한다.
            Vector3 topCenter = platform.TransformPoint(col.offset + new Vector2(0f, col.size.y / 2f));
            float left = topCenter.x - width / 2f, surfaceY = topCenter.y + art.SurfaceLift;
            CapRow("Tiles", platform, art.platformLeft, art.platformTile, art.platformRight, left, surfaceY, width);
        }

        /// <summary>한 줄 — 양 끝에 마감 그림, 그 사이는 가운데 타일. 끝 그림이 없으면 가운데 타일만.</summary>
        static void CapRow(string name, Transform parent, Sprite leftCap, Sprite mid, Sprite rightCap, float left, float top, float width)
        {
            if (leftCap == null || rightCap == null) { TileStrip(name, parent, mid, left, top, width, GroundOrder); return; }
            float capW = leftCap.rect.width / leftCap.pixelsPerUnit;
            float midW = width - 2f * capW;
            var row = TileStrip(name, parent, mid, left + capW, top, midW, GroundOrder);
            Cap(row, "L", leftCap, left + capW / 2f, top);
            // 가운데가 정수 픽셀로 잘려 끝나는 자리에 바로 붙인다 — 판정 폭이 픽셀 배수가 아니면 틈이 보였다(2.8유닛 = 179.2px)
            float midEnd = left + capW + Mathf.RoundToInt(midW * mid.pixelsPerUnit) / mid.pixelsPerUnit;
            Cap(row, "R", rightCap, midEnd + capW / 2f, top);
        }

        static void Cap(Transform row, string name, Sprite sprite, float centerX, float top)
        {
            var go = new GameObject(name);
            go.transform.SetParent(row, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = GroundOrder;
            go.transform.position = new Vector3(centerX, top - sprite.rect.height / sprite.pixelsPerUnit / 2f, 0f);
        }

        /// <summary>
        /// 타일을 한 장씩 왼쪽부터 늘어놓는다. `SpriteRenderer`의 타일 모드는 쓰지 않는다 — 2026-10-24 캡처에서 타일 모드로
        /// 그린 것만 다른 그림(배경)이 찍혔다. 폭이 타일 배수가 아니면 마지막 장은 그림을 남는 픽셀만큼 잘라 붙여서
        /// 그림 끝이 판정 끝과 맞는다.
        /// </summary>
        static Transform TileStrip(string name, Transform parent, Sprite tile, float left, float top, float width, int order)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            float ppu = tile.pixelsPerUnit;
            int tilePx = Mathf.RoundToInt(tile.rect.width);
            int widthPx = Mathf.RoundToInt(width * ppu);
            float tileH = tile.rect.height / ppu;
            for (int i = 0, x = 0; x < widthPx; i++, x += tilePx)
            {
                int px = Mathf.Min(tilePx, widthPx - x);
                var go = new GameObject(i.ToString());
                go.transform.SetParent(root, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = px == tilePx ? tile : Partial(tile, px);
                sr.sortingOrder = order;
                go.transform.position = new Vector3(left + (x + px / 2f) / ppu, top - tileH / 2f, 0f);
            }
            return root;
        }

        static readonly Dictionary<(Sprite, int), Sprite> partials = new Dictionary<(Sprite, int), Sprite>();

        /// <summary>타일 그림의 왼쪽 px칸만 잘라 낸 그림(같은 텍스처, 같은 픽셀/유닛).</summary>
        static Sprite Partial(Sprite tile, int px)
        {
            if (partials.TryGetValue((tile, px), out var s) && s != null) return s;
            var r = tile.rect;
            s = Sprite.Create(tile.texture, new Rect(r.x, r.y, px, r.height), new Vector2(0.5f, 0.5f),
                              tile.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            s.name = tile.name + "_" + px;
            partials[(tile, px)] = s;
            return s;
        }

        void BuildBackground(Sprite bg)
        {
            var go = new GameObject("Background");
            go.transform.SetParent(transform, false);
            go.transform.localScale = new Vector3(art.backgroundScale, art.backgroundScale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = bg;
            sr.sortingOrder = BackgroundOrder;
            background = go.transform;
            LateUpdate();
        }

        void LateUpdate()
        {
            if (Core.RunState.Region != builtRegion) UseRegion(Core.RunState.Region);
            if (background == null) return;
            var cam = CameraFollow2D.CurrentCamera; // 카메라는 다른 씬(00_Persistent)이라 등록으로 읽는다
            if (cam == null) return;
            Vector3 c = cam.transform.position;
            background.position = BackgroundPosition(art, c.x, c.y);
        }

        /// <summary>
        /// 카메라 중심이 (camX, camY)일 때의 자리로 배경을 옮긴다 — 편집기 캡처 도구(`CaptureUiPreview`·`CaptureStagePreview`)가 쓴다
        /// (도구가 `Background` 자식 이름을 몰라도 되게, 2026-11-10 Codex 상의). 배경을 안 쓰는 무대(로비 — `includeBackground` 꺼짐, 배경은 다른 경로)는
        /// 아무것도 안 한다. 켜져 있는데 아직 안 세웠으면(`Build` 전) 잘못된 캡처가 성공처럼 보이지 않게 예외.
        /// </summary>
        public void PlaceBackground(float camX, float camY)
        {
            if (!includeBackground) return;
            if (background == null)
                throw new System.InvalidOperationException($"[StageVisuals] {name}: 배경을 쓰는 무대인데 배경이 아직 없다 — Build()를 먼저 부를 것");
            background.position = BackgroundPosition(art, camX, camY);
        }

        /// <summary>카메라 중심이 (camX, camY)일 때 배경 그림의 위치(그림 가운데 기준).</summary>
        public static Vector3 BackgroundPosition(StageArtSet art, float camX, float camY)
        {
            Vector2 raw = BackgroundRawCenter(art, camX, camY);
            var rect = art.background.rect;
            float k = art.backgroundScale / art.background.pixelsPerUnit; // 원본 1px = 유닛
            float dx = (raw.x - rect.width / 2f) * k;
            float dy = -(raw.y - rect.height / 2f) * k; // 그림은 위에서 아래로, 월드는 아래에서 위로
            return new Vector3(camX - dx, camY - dy, 0f);
        }

        /// <summary>
        /// 카메라 중심이 가리키는 배경 원본의 점(px, 왼쪽 위 기준). 카메라가 움직일 수 있는 범위 전체를 그림 안쪽 범위로
        /// 비례해 옮기므로, 어디에 있어도 화면에 그림 가장자리가 안 걸린다.
        /// </summary>
        public static Vector2 BackgroundRawCenter(StageArtSet art, float camX, float camY)
        {
            float halfW = StageArtConfig.ViewHalfWidth, halfH = StageArtConfig.ViewHalfHeight;
            float minX = Core.FieldBounds.MinX + halfW, maxX = Core.FieldBounds.MaxX - halfW;
            float tx = maxX > minX ? Mathf.InverseLerp(minX, maxX, camX) : 0.5f;
            float u = Mathf.Lerp(art.backgroundViewLeftPx, art.backgroundViewRightPx, tx);

            // 땅에 섰을 때(카메라 최저) 그림 속 풀밭이 지면 높이에 오게: 지면은 화면 아래에서 GroundScreenFractionAtFloor.
            float pxPerUnitRaw = art.background.pixelsPerUnit / art.backgroundScale;
            float halfHRaw = halfH * pxPerUnitRaw;
            float vLow = art.backgroundGrassYPx - (1f - StageArtConfig.GroundScreenFractionAtFloor) * 2f * halfHRaw + halfHRaw;
            float vHigh = art.backgroundTopPx + halfHRaw; // 맨 위 발판에 섰을 때 — 그림 윗변(테두리 아래)이 화면 윗변
            float minY = CameraFollow2D.MinY, maxY = CameraFollow2D.MaxY;
            float ty = maxY > minY ? Mathf.InverseLerp(minY, maxY, camY) : 0f;
            float v = Mathf.Lerp(vLow, vHigh, ty);
            // 그림 위·아래 가장자리가 화면에 걸리지 않게(2026-11-09 배경 배율 3→2 — 풀밭 맞춤보다 가장자리 숨김이 먼저)
            v = Mathf.Clamp(v, art.backgroundTopPx + halfHRaw, art.background.rect.height - halfHRaw);
            return new Vector2(u, v);
        }
    }
}
