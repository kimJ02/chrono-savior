using UnityEngine;

namespace ChronoSavior.Core
{
    /// <summary>
    /// 적 종류. 원본 `CONFIG.enemyBase`(project_test.html:707~714)의 키 7종 그대로.
    /// </summary>
    public enum EnemyType { Flyer, Grunt, Brute, Charger, Shooter, Splitter, Splitlet }

    /// <summary>
    /// 적 한 종류의 **수치**. 원본 `CONFIG.enemyBase[type]` 한 줄에 해당한다.
    ///
    /// CLAUDE.md "데이터(밸런스 값)" 규칙대로 **SO는 수치만 책임진다** — 행동이 다른 종류
    /// (wisp 비행 / charger 돌진 / shooter 사격 / splitter 분열)는 전용 스크립트로 나누고,
    /// 그 스크립트들이 이 데이터를 공통으로 읽는다. 반대로 `bigOni`처럼 **이동/AI는 고블린과 완전히 같고
    /// 수치와 넉백 저항만 다른 종류**는 새 스크립트 없이 이 데이터만 다르게 주면 된다(원본도 그렇다 —
    /// `updateEnemies()`에 bigOni 전용 이동 분기가 없고 `:1678`의 넉백 배율만 갈린다).
    ///
    /// 에셋 위치는 `Assets/Data/Enemies/`(CLAUDE.md 규칙). 에셋은 손으로 만들지 말고
    /// `Assets/Editor/BuildEnemyData.cs`가 원본 수치대로 생성한다 — 원본과 어긋나면 그 파일을 고칠 것.
    /// </summary>
    /// <summary>
    /// 몹 한 종류의 지역별 그림(2026-11-17, 사용자 "2스테이지 몬스터 적용" — 팀원 그림 32×32: 움직임 4장 + 피격 1장).
    /// 행동·수치는 그대로고 그림만 바뀐다(예: 고블린 자리 = 쥐). 사용자가 처음엔 2지역만 → "1스테이지도 바꿔라"로 지금은 1지역부터.
    /// 지역별로 다른 그림이 필요해지면 fromRegion이 더 큰 칸을 추가한다.
    /// </summary>
    [System.Serializable]
    public class RegionSkin
    {
        [Tooltip("이 지역부터 쓴다(1 = 1지역).")]
        public int fromRegion = 2;
        [Tooltip("움직임 — 되풀이(SpriteFlipbook).")]
        public SpriteFlipbook move;
        [Tooltip("맞았을 때 잠깐 보이는 그림(없으면 움직임 그대로 + 흰 깜빡임만).")]
        public Sprite hit;
        [Tooltip("엘리트용 — 같은 그림이되 기준점만 엘리트 판정(×1.35) 바닥에 발이 오게 잡은 것(그림은 안 커지고 판정만 커져서). 비면 위 move/hit.")]
        public SpriteFlipbook eliteMove;
        public Sprite eliteHit;
        [Tooltip("그림이 왼쪽을 보고 그려졌나 — 그러면 오른쪽으로 갈 때 뒤집는다.")]
        public bool facesLeft = true;
        [Tooltip("도트 배율 — 보통 Core.DotScale(2). 덩치 큰 종류(오우거 자리 오크통)만 4: 그림 높이 = 판정 지름 관례(BuildEnemyData)에 가장 가까운 정수 배율.")]
        [Min(1)] public int dotScale = DotScale.Value;

        /// <summary>엘리트면 엘리트용 묶음(없으면 일반).</summary>
        public SpriteFlipbook MoveFor(bool elite) => elite && eliteMove != null && eliteMove.Count > 0 ? eliteMove : move;
        public Sprite HitFor(bool elite) => elite && eliteHit != null ? eliteHit : hit;

        /// <summary>화면 높이(유닛) = 그림 픽셀 × 도트 배율 ÷ 격자 PPU(128).</summary>
        public float VisualHeight => move != null && move.Count > 0 && move.frames[0] != null
            ? move.frames[0].rect.height * dotScale / DotScale.GridPixelsPerUnit : 0f;
    }

    [CreateAssetMenu(menuName = "ChronoSavior/Enemy Data", fileName = "EnemyData")]
    public class EnemyData : ScriptableObject
    {
        [Header("종류")]
        public EnemyType type = EnemyType.Grunt;
        [Tooltip("표시용 이름(원본에 대응하는 우리말 이름).")]
        public string displayName = "고블린";
        [Tooltip("이 종류의 프리팹 — 종류마다 다른 행동 부품(비행·돌진·사격·분열)이 들어 있다(Assets/Prefabs/Enemies/). 행동이 같은 종류(고블린·오우거·꼬마 슬라임)는 Enemy_Base.")]
        public GameObject prefab;

        [Header("기본 스탯 (원본 CONFIG.enemyBase — 지역 배율은 스폰 때 곱한다)")]
        [Tooltip("기본 체력. 지역당 ×2.15가 스폰 시 곱해진다.")]
        public float maxHp = 38f;
        [Tooltip("접촉 피해. 지역당 ×1.4가 스폰 시 곱해진다.")]
        public float attackPower = 13f;
        [Tooltip("이동 속도. 원본 px/s ÷100 (고블린 76 → 0.76).")]
        public float moveSpeed = 0.76f;

        [Header("처치 보상 (지역당 ×1.42가 곱해진다)")]
        public float exp = 8f;
        [Tooltip("골드 드랍 범위(포함 상한). 원본 gold: [min, max].")]
        public int goldMin = 5;
        public int goldMax = 10;

        [Header("피격 반응")]
        [Tooltip("넉백 배율. 원본 :1678 — 오우거만 0.4(덜 밀린다), 나머지는 1. 보스는 0.08.")]
        public float knockbackMultiplier = 1f;

        [Header("몸집")]
        [Tooltip("원형 콜라이더 반지름. 원본은 사각형(w×h)이라 1:1 대응이 없어서, **고블린을 현재 값(0.5)에 고정**하고 나머지는 원본 높이 비율로 환산했다(예: 오우거 h=80 → 0.5×80/46≈0.87).")]
        public float colliderRadius = 0.5f;
        [Tooltip("그림의 화면 높이(월드 유닛) — 판정(colliderRadius)과 따로 정한다(2026-11-06 3.5-d). 그림을 바꾸면 이것만 맞춘다. " +
                 "지금 임시 그림은 판정 지름과 같다(BuildEnemyData가 colliderRadius×2로 굽는다). 엘리트는 둘 다 EliteScale배. " +
                 "0(비어 있음)이면 판정 지름을 쓴다 — 실제 데이터의 빈 칸은 씬 구성 검증이 알린다.")]
        public float visualHeight;
        [Tooltip("때리는(몸통 접촉 피해) 판정 상자 크기(월드 유닛) — 맞는 판정(colliderRadius)과 따로(2026-12-08). " +
                 "0이면 몸 원과 같다(예전 방식). 엘리트는 EliteScale배. 몹의 EnemyContactBox에 스폰 때 들어간다.")]
        public Vector2 contactSize;
        [Tooltip("그 상자의 가운데 위치(월드 유닛, 몸 가운데 기준) — x는 보는 쪽이 +. 엘리트는 EliteScale배.")]
        public Vector2 contactOffset;
        public Color color = new Color(0.85f, 0.2f, 0.2f);

        /// <summary>
        /// 이 종류의 **정식 그림**. 들어 있으면 색을 덧칠하지 않고 그대로 그린다.
        ///
        /// ⚠️ **지금은 비어 있다** — 사용자 지시(2026-09-16) "일단 스킨 씌우지 말고 네모 세모
        /// 동그라미로만". 대신 아래 <see cref="shape"/>의 도형을 <see cref="color"/>로 칠해 쓴다.
        /// 프로토타입에서 구워둔 그림(`Assets/Sprites/Prototype/`, 절차는
        /// `docs/prototype-sprites.md`)은 파일이 그대로 남아 있고 `BuildEnemyData`가 대입만 안 한다.
        /// </summary>
        public Sprite sprite;

        [Header("지역 그림 (2026-11-17~ — 이 지역부터는 위 sprite 대신 움직이는 그림)")]
        [Tooltip("지역별 움직이는 그림. 지금 지역 이하에서 fromRegion이 가장 큰 칸을 쓴다(없으면 위 sprite·도형 그대로). " +
                 "에디터 메뉴 ChronoSavior/몬스터 지역 그림 연결이 채운다(Editor/BuildEnemySkins의 목록이 원본).")]
        public RegionSkin[] regionSkins = new RegionSkin[0];

        /// <summary>그 지역에서 쓸 그림 — fromRegion ≤ region 중 가장 큰 칸(없으면 null = 예전 그대로).</summary>
        public RegionSkin SkinFor(int region)
        {
            RegionSkin best = null;
            if (regionSkins == null) return null;
            foreach (var s in regionSkins)
                if (s != null && s.move != null && s.move.Count > 0 && s.fromRegion <= region && (best == null || s.fromRegion > best.fromRegion))
                    best = s;
            return best;
        }

        [Header("임시 도형 (정식 아트 전까지)")]
        [Tooltip("이 종류를 어떤 도형으로 그릴지. 배정 기준은 Core.PrimitiveShape 주석 참고 — " +
                 "'플레이어가 다르게 대응해야 하는 것끼리' 갈랐다. 색은 위 color를 그대로 쓴다.")]
        public PrimitiveShape shape = PrimitiveShape.Circle;

        [Header("원본 기록용 (환산 근거 — 로직에서 읽지 않는다)")]
        public float originalWidthPx = 42f;
        public float originalHeightPx = 46f;
    }
}
