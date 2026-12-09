using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Core;
using ChronoSavior.Combat;

namespace ChronoSavior.Enemies
{
    /// <summary>
    /// 적의 체력·피격 반응·사망. 원본 `dealDamage()`(project_test.html:1657)에서 **대상 쪽 처리**에 해당하는 부분
    /// (`e.hp -= dmg` / `e.flash = 1` / `e.kbx = ...` / `e.hp <= 0 → killEnemy`)을 옮긴 것이다.
    /// 피해량 계산(치명타·난수 변동) 자체는 공격 쪽(`Combat.DamageCalculator`)이 담당한다 — 원본도
    /// `dealDamage` 안에서 공격자 스탯으로 먼저 계산한 뒤 대상 체력을 깎는 순서다.
    ///
    /// 피해 경로에서 콤보 적립(`CombatModifiers.AddCombo`)과 히트스톱 요청(`CombatEvents.RequestHitstop`)도 한다.
    /// 분열은 `EnemySplitOnDeath`(프리팹 부품), 사망 시 골드·경험치는 <see cref="Died"/> 이벤트를 구독한 스포너가
    /// `Systems/EnemyRewards`로 지급한다 — 이 클래스 자체는 보상을 계산하지 않는다(Enemies 도메인이 Systems를 몰라야 하므로).
    /// 원본과 아직 다른 것은 `docs/original-parity.md`.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public class EnemyHealth : MonoBehaviour, IDamageable, IElementAfflictable, IVulnerable
    {
        [Header("스탯 (원본 CONFIG.enemyBase.oni — project_test.html:709)")]
        [Tooltip("최대 체력. 원본 고블린 38. 몹 종류가 늘면 EnemyData(SO)로 옮긴다(스프린트 4).")]
        public float maxHp = 38f;

        [Header("피격 반응 (원본 그대로)")]
        [Tooltip("기본 넉백 속도(무기별 kb 지정이 없을 때). 원본 kbBase 240px/s ÷100(project_test.html:1678).")]
        public float knockbackSpeed = 2.4f;
        [Tooltip("종류별 넉백 배율. 원본 :1678 — 오우거 0.4, 나머지 1. 스폰 시 EnemyData에서 주입된다.")]
        public float knockbackMultiplier = 1f;

        [Tooltip("보스인지. 레벨 페널티 하한이 25%가 아니라 50%가 된다(원본 :1652). " +
                 "`Boss` 컴포넌트는 Instantiate **뒤에** 붙기 때문에 Awake의 GetComponent로는 못 찾는다 — " +
                 "이 프로젝트 단골 함정이라 스포너가 직접 켜 준다.")]
        public bool isBoss;
        // 성소는 같은 체력 부품을 쓰는 구조물 — 처치 수처럼 "준 피해량"에서도 뺀다.
        bool isShrine;
        /// <summary>
        /// 성소인지 — 처치 처리(타격감·보상)가 처치마다 GetComponent로 찾지 않게(2026-12-09 최적화 9번). 성소를 코드로 붙이면 RequireComponent로
        /// 이 부품이 먼저 생겨 Awake 때는 아직 Shrine이 없으므로, 성소 부품이 붙을 때 알린다(<see cref="MarkShrine"/>, Shrine.Awake).
        /// 예전 첫 사용 때 굳히던 캐시는 그보다 먼저 읽히면 false로 굳을 수 있었다.
        /// </summary>
        public bool IsShrine => isShrine;
        public void MarkShrine() => isShrine = true;

        bool isElite;
        /// <summary>
        /// 엘리트인지 — 처치 처리·유물·보상이 처치마다 GetComponent로 찾지 않게(2026-12-09 최적화 9번). 엘리트 부품은 스폰 직후에 붙으므로
        /// 지연 캐시가 아니라 부품이 붙을 때 알린다(<see cref="MarkElite"/>, EnemyElite.Awake). 이미 붙어 있으면 이 부품 Awake에서 본다.
        /// </summary>
        public bool IsElite => isElite;
        public void MarkElite() => isElite = true;
        [Tooltip("피격 플래시 감쇠 속도. 원본 `e.flash -= dt*6`(project_test.html:4020) — 1에서 0까지 약 0.167초.")]
        public float flashDecay = 6f;
        [Tooltip("플래시 최대 강도. 원본은 흰색을 alpha `flash*0.75`로 덧그린다(project_test.html:4799).")]
        public float flashStrength = 0.75f;

        [Header("화상 (원본 CONFIG.elem.burn — project_test.html:692)")]
        public int maxBurnStacks = 10;
        public float burnDuration = 4.0f;   // 원본 life: 4.0 — 매 적용마다 리필(누적 아님)
        public float burnTickInterval = 0.5f;
        public float burnDamagePerStackPct = 0.08f; // statAtk × 이 값 × 스택 수, 0.5초마다

        /// <summary>현재 체력. UI/테스트가 읽는다.</summary>
        public float CurrentHp { get; private set; }
        public float MaxHp => maxHp;
        public bool IsDead => CurrentHp <= 0f;

        /// <summary>사망 직전(Destroy 전) 1회 발생 — 트랙 A(처치 보상)가 여기 구독해서 골드/EXP를 지급한다.</summary>
        public event System.Action<EnemyHealth> Died;

        SpriteRenderer sr;
        // 피격 플래시 — 몸 모양 그대로 흰빛을 덮는 자식 렌더러(2026-10-24). 예전엔 `sr.color`를 흰색 쪽으로 섞었는데,
        // (1) 흰색 그림(정식 아트)은 곱해도 더 밝아지지 않아 플래시가 안 보였고, (2) 되돌릴 "원래 색"을 Awake에서
        // 잡았는데 그땐 아직 프리팹 색(빨강)이라 — 스포너가 흰색·종류색을 칠하는 건 그 뒤다 — 한 번 맞으면 빨갛게 물들었다.
        SpriteRenderer flashSr;
        [Tooltip("피격 깜빡임 효과 머티리얼(Assets/Materials/SpriteFlash — 그림의 몸 모양(알파)만 살리고 색은 꼭짓점 색으로 칠하는 셰이더). 외주 효과로 바꿀 땐 이 칸만. — 몹 프리팹(Enemy_Base, 변형은 물려받음)에 들어 있다.")]
        [SerializeField] Material flashMaterial;

        /// <summary>프리팹 검증과 테스트가 읽고 넣는다(2026-11-06 3.5-e — 예전엔 `Resources`에서 셰이더를 읽었다).</summary>
        public Material FlashMaterial { get => flashMaterial; set => flashMaterial = value; }
        ISpawnProtectable spawnProtect;
        EnemyMove mover;
        EnemySkinAnimator skinAnim; // 맞으면 피격 그림 — 전역 이벤트 대신 직접 알린다(2026-12-09 최적화 2번)
        float flash;

        int burnStacks;
        float burnRemaining;
        float burnTickTimer;
        static readonly Color BurnOverlay = new Color(1f, 0f, 0f, 0.45f);
        VfxDots burnDots;

        /// <summary>지금 화상 스택(그림·테스트용).</summary>
        public int BurnStacks => burnStacks;

        // 원본 `e.vulnT` / `e.gravityExpose`(project_test.html:3968에서 0으로 시작).
        float vulnRemaining;
        float gravityExpose;

        /// <summary>
        /// 몹 레벨 — 원본 `enemyLv()`(project_test.html:3924, `regionBaseLv(region) + randInt(0,1)`).
        /// **난이도가 아니라 레벨 페널티 전용이다**(체력·피해 배율은 지역이 따로 정한다) —
        /// 내 레벨이 이보다 낮으면 레벨당 5%씩 내 피해가 깎인다(`levelFactor` `:1651`).
        /// 스포너가 스폰 시 넣어 준다. 안 넣으면 1로 남아 페널티가 없다.
        /// </summary>
        public int Level { get; private set; } = 1;

        /// <summary>스폰 시 1회. `SetMaxHp`와 같은 이유로 필드 대입이 아니라 메서드로 받는다.</summary>
        public void SetLevel(int level) => Level = Mathf.Max(1, level);

        static readonly List<EnemyHealth> active = new List<EnemyHealth>();

        /// <summary>
        /// 켜져 있는 적 전부(잡몹·소환·성소·보스) — 스스로 등록한다(2026-11-05 2b). 전투 담당(`Systems/CombatDirector`)이 미니맵·보스 체력바에 쓰려고
        /// 읽는다(예전엔 화면이 씬을 뒤져 찾았다). 밖에선 읽기만.
        /// </summary>
        public static IReadOnlyList<EnemyHealth> Active => active;

        void OnEnable() => active.Add(this);
        void OnDisable() => active.Remove(this);

        void Awake()
        {
            CurrentHp = maxHp;
            sr = GetComponent<SpriteRenderer>();
            // 같은 오브젝트의 EnemyMove가 둘 다 제공한다. 인터페이스로 받는 건 Core 규칙 때문이 아니라
            // (같은 도메인이라 직접 참조해도 되지만) 나중에 스폰 무적을 다른 컴포넌트가 맡아도 되게.
            spawnProtect = GetComponent<ISpawnProtectable>();
            mover = GetComponent<EnemyMove>();
            skinAnim = GetComponent<EnemySkinAnimator>();
            if (GetComponent<EnemyElite>() != null) isElite = true;
            if (GetComponent<Shrine>() != null) isShrine = true;
        }

        // 흰 깜빡임·화상 점을 스폰 때 꺼진 채 미리 만든다(2026-12-09 최적화 7·8번 — 광역기 첫 타·첫 화상에 맞은 몹 수만큼
        // 한 프레임에 오브젝트를 만들던 스파이크: 88마리 기준 깜빡임 ≈4.6ms, 화상 점 ≈13ms(에디터)). 웨이브는 프레임당 몇 마리씩 서므로
        // 생성 비용도 그만큼 나뉜다. Awake가 아니라 Start인 건 스포너·테스트가 생성 직후 넣는 값(재질·스케일·그림)을 기다리려고 —
        // 그 전에 맞거나 화상이 걸리면 예전처럼 그 자리에서 만든다.
        void Start()
        {
            EnsureFlash();
            EnsureBurnDots();
        }

        void EnsureFlash()
        {
            if (flashSr != null || flashMaterial == null || sr == null) return;
            var go = new GameObject("HitFlash");
            go.transform.SetParent(transform, false);
            flashSr = go.AddComponent<SpriteRenderer>();
            flashSr.sharedMaterial = flashMaterial;
            go.AddComponent<EnemyOverlayFollower>().Initialize(sr, flashSr);
            go.SetActive(false); // 켜질 때(OnEnable) 몸 그림·뒤집기·정렬을 다시 맞춘다
        }

        void EnsureBurnDots()
        {
            if (burnDots != null || sr == null) return;
            burnDots = VfxDots.AttachBodyRise(sr, Color.red, sr.sortingOrder + 2);
            burnDots.gameObject.SetActive(false);
        }

        void Update()
        {
            if (flash > 0f)
            {
                flash = Mathf.Max(0f, flash - Time.deltaTime * flashDecay);
                ShowFlash();
            }
            UpdateBurn(Time.deltaTime);
            // 원본 `e.vulnT = Math.max(0, e.vulnT - dt)`(project_test.html:1726).
            if (vulnRemaining > 0f) vulnRemaining = Mathf.Max(0f, vulnRemaining - Time.deltaTime);
            // 원본 `e.gravityExpose = Math.max(0, e.gravityExpose - dt * 0.35)`(:1727) — 중력점에서 벗어나면 노출이 빠진다.
            // 예전엔 이게 없어서, 한 번 끌려 본 적은 노출이 계속 남아 다음에 조금만 끌려도 바로 취약해졌다.
            if (gravityExpose > 0f)
                gravityExpose = Mathf.Max(0f, gravityExpose - Time.deltaTime * MageSpecConfig.GravityExposureDecayPerSecond);
        }

        // ---- IVulnerable (원본 vulnT, project_test.html:1663·:1726·:3818) ----

        public bool IsVulnerable => vulnRemaining > 0f;

        public void ApplyVulnerable(float duration) => vulnRemaining = Mathf.Max(vulnRemaining, duration);

        /// <summary>
        /// 원본 `e.gravityExpose += dt * (1 + stack*0.16); if (>= 1.25) e.vulnT = max(vulnT, 3.0)`(`:3817`).
        /// 누적치는 **줄어들지 않는다** — 한 번 임계치를 넘긴 적은 이후 중력점에 닿을 때마다 곧바로 다시 취약해진다.
        /// </summary>
        public void AddGravityExposure(float exposure)
        {
            if (IsDead) return;
            gravityExpose += exposure;
            if (gravityExpose >= MageSpecConfig.GravityVulnerableThreshold)
                ApplyVulnerable(MageSpecConfig.VulnerableDuration);
        }

        /// <summary>원본 `updateElements()`의 burn 분기(project_test.html:1729-1741) 그대로.</summary>
        void UpdateBurn(float dt)
        {
            if (burnStacks <= 0 || IsDead) return;
            burnRemaining -= dt;
            burnTickTimer += dt;
            if (burnTickTimer >= burnTickInterval)
            {
                burnTickTimer -= burnTickInterval;
                float atk = PlayerStatCalculator.ComputeAtk(ProfileService.Current);
                float raw = atk * burnDamagePerStackPct * burnStacks;
                // 화상 틱은 원본이 noCrit·noHitstop·kb:0으로 넘긴다 — 여기선 크리티컬 확률 0, 넉백 0.
                float dmg = DamageCalculator.Roll(raw, 0f, out _);
                burnTick = true; // 화상 틱은 타격 소리를 안 낸다(EnemyTickDamaged에서 빠짐)
                try { TakeTickDamage(dmg); }
                finally { burnTick = false; }
            }
            if (burnRemaining <= 0f)
            {
                burnStacks = 0;
                StopBurnDots();
                ShowFlash();
            }
        }

        public void ApplyBurn(int stacks)
        {
            if (IsDead) return;
            burnStacks = Mathf.Min(maxBurnStacks, burnStacks + stacks);
            burnRemaining = burnDuration; // 원본 `e.burnT = E.life` — 누적이 아니라 리필
            if (burnStacks > 0 && (burnDots == null || !burnDots.gameObject.activeSelf))
            {
                // 미리 만든 점을 켠다 — 몸 너비·배율·정렬은 지금 몸 그림 기준으로 다시 맞추고 점은 처음부터(예전 새로 붙이던 것과 같게).
                EnsureBurnDots();
                burnDots.Restart(sr.bounds.extents.x, sr.sortingOrder + 2);
                burnDots.gameObject.SetActive(true);
            }
            else if (burnStacks <= 0)
                StopBurnDots();
            ShowFlash();
        }

        void StopBurnDots()
        {
            // 지우지 않고 끈다 — 다시 걸리면 켜기만 한다(예전에도 끄는 즉시 사라졌다).
            if (burnDots != null) burnDots.gameObject.SetActive(false);
        }

        public void TakeDamage(float amount, GameObject source)
        {
            if (source == null)
            {
                TakeDamageWithKnockback(amount, null, 1f, knockbackSpeed);
                return;
            }
            // 원본 `sign(e.x - player.x)`(project_test.html:1679) — 가해자 반대 방향으로 밀린다.
            // 정확히 같은 X에 겹쳐 있으면 sign이 0이라 원본은 `|| player.facing`으로 대체하는데,
            // 우리는 가해자 방향 정보가 없어 오른쪽(+1)으로 고정한다(겹친 순간에만 생기는 예외).
            float dir = Mathf.Sign(transform.position.x - source.transform.position.x);
            if (Mathf.Approximately(dir, 0f)) dir = 1f;
            TakeDamageWithKnockback(amount, source, dir, knockbackSpeed);
        }

        // 지금 들어온 피해가 지속 피해 틱인지. 히트스톱만 이 값을 본다(위 주석 참고).
        bool inTickDamage;
        // 그 틱이 화상(지속 피해)인지 — 무기 틱(레이저 등)과 달리 타격 소리를 안 낸다.
        bool burnTick;

        /// <summary>
        /// 지속 피해 틱(화상·불길 장판·중력점). 넉백 0, 히트스톱 없음 — 원본 `dealDamage`의
        /// `kb: 0` + `!opts.isBurnTick` 조합(project_test.html:1678·:1686)에 대응한다.
        /// </summary>
        public void TakeTickDamage(float amount)
        {
            inTickDamage = true;
            try { TakeDamageWithKnockback(amount, null, 1f, 0f); }
            finally { inTickDamage = false; } // 중간에 죽어서 예외가 나도 플래그가 남지 않게
        }

        public float TakeDamageWithKnockback(float amount, GameObject source, float knockbackDirSign, float knockbackSpeedOverride,
                                            float hitstop = HitFeel.HitstopHit)
        {
            if (IsDead) return 0f;
            // 원본은 `dealDamage` 진입 즉시 스폰 무적을 확인하고 0을 반환한다(project_test.html:1659).
            // 공격 스크립트(MageProjectile)도 별도로 확인하는데, 그건 **관통 카운트를 소모하지 않기 위해서**라
            // 역할이 다르다 — 여기 검사는 "어떤 경로로 들어온 피해든 무적이면 무효"를 보장한다.
            if (spawnProtect != null && spawnProtect.IsSpawnProtected) return 0f;

            // 대상에 달린 배수 두 개를 여기서 곱한다(`DamageCalculator`는 대상 참조가 없다).
            //  - `vulnMult` — 취약한 적은 받는 피해 ×1.2 (원본 :1663)
            //  - `lvF`      — 내 레벨이 몹보다 낮으면 레벨당 -5%, 하한 25%(보스는 50%) (원본 `levelFactor` :1651)
            // **둘을 한 번에 곱하고 한 번만 반올림한다** — 따로 반올림하면 원본(곱셈을 다 모은 뒤
            // 한 번 반올림)과의 오차가 곱해진 만큼 커진다.
            float rolled = amount; // 치명타 색을 물을 때 쓴다(DamageCalculator.ConsumeCrit — 굴린 값 그대로 비교)
            float mult = 1f;
            // 원본 `vulnMult = 1.2 + itemPow('vuln')`(:1663) — 각인을 가지면 취약이 더 아프다.
            if (IsVulnerable) mult *= DamageCalculator.VulnerableMultiplier + ProfileService.Current.items.Pow("vuln");
            mult *= CombatModifiers.LevelFactor(ProfileService.Current.level, Level, isBoss);
            amount = Mathf.Max(1f, JsMath.Round(amount * mult)); // 원본 `max(1, round(...))` — 배수가 1이어도 여기서 한 번(굴림은 반올림 전 값을 넘긴다)

            // 원본은 `dealDamage` 안에서 조건 없이 `addCombo()`를 부른다(:1682) — 화상 틱도 포함이다.
            CombatModifiers.AddCombo();
            // 히트스톱은 **직접 타격만** 건다(원본 `!opts.isBurnTick`, :1686).
            if (inTickDamage && !burnTick) CombatEvents.RaiseEnemyTickDamaged(gameObject); // 레이저 등 무기 틱 — 타격 소리용
            if (!inTickDamage)
            {
                CombatEvents.RaiseEnemyDamaged(gameObject);
                if (skinAnim != null && skinAnim.isActiveAndEnabled) skinAnim.NotifyHit(); // 꺼져 있으면 예전(구독 해제)처럼 무시
                CombatEvents.RequestHitstop(hitstop); // 공격마다 다른 길이(원본 `opts.hitstop`, 없음 = `noHitstop`)
            }

            // 결과창 "준 피해량" — 사냥 중, 적에게(성소 구조물 제외), 넘친 몫은 빼고
            if (GameState.IsRunning && !isShrine) RunState.NoteDamageDealt(Mathf.Min(amount, Mathf.Max(0f, CurrentHp)));
            CurrentHp -= amount;
            PopDamageNumber(amount, DamageCalculator.ConsumeCrit(rolled));
            // 화상 틱은 지속 중인 빨간 덧칠로 표시한다. 칼선에 멈춘 몹은 흰 깜빡임 생략 — 집중 중 지나갈 때마다(0.5초) 깜빡여
            // '계속 반짝인다'(2026-12-08 사용자). 지나칠 때 표식은 살수 집중 그림(BladeFocusVfx)이 처음 한 번만 낸다.
            if (!burnTick && !(mover != null && mover.InStasis)) flash = 1f;
            ShowFlash();

            // 원본 `kbBase * (1 + itemPow('knockback')) * (e.type === 'bigOni' ? 0.4 : 1)`(:1678).
            if (mover != null && knockbackSpeedOverride > 0f)
            {
                float kb = knockbackSpeedOverride * knockbackMultiplier
                           * (1f + ProfileService.Current.items.Pow("knockback")); // 파쇄의 망치
                mover.ApplyKnockback(knockbackDirSign * kb);
            }

            // 균열의 각인 — 때린 적을 취약 상태로 만든다(원본 `if (itemPow('vuln') > 0) e.vulnT = max(vulnT, 3)` :1677).
            if (!inTickDamage && ProfileService.Current.items.Pow("vuln") > 0f)
                ApplyVulnerable(MageSpecConfig.VulnerableDuration);

            if (CurrentHp <= 0f) Die();
            return amount; // 실제로 준 피해(원본 `dealDamage`의 반환값)
        }

        // ── 피해 숫자(2026-12-02, 원본 `popDmg(e.x, e.y - e.h - 6, fmtNum(dmg), …)` :1680) ──
        // 색은 원본 그대로, 크기는 원본 1280×720 판의 글자 크기 ÷2(우리 판 640×360) — 화상 14→7은 도트 글꼴에서 안 읽혀 8로 올렸다.
        public static readonly Color DamageNumberColor = new Color32(0xff, 0xff, 0xff, 0xff);     // 일반 '#ffffff'
        public static readonly Color CritNumberColor = new Color32(0xff, 0xb3, 0x40, 0xff);       // 치명타 '#ffb340'
        public static readonly Color BurnTickNumberColor = new Color32(0x8e, 0xf0, 0x8a, 0xff);   // 화상 틱 tickColor '#8ef08a'(:1735)
        public const int DamageNumberSize = 10, CritNumberSize = 14, BurnTickNumberSize = 8;      // 원본 19 / 27 / 14
        /// <summary>머리 위 여백 — 원본 `e.y - e.h - 6`의 6px ÷100.</summary>
        public const float DamageNumberHeadGap = 0.06f;

        Collider2D bodyCollider;

        void PopDamageNumber(float amount, bool crit)
        {
            // 원본 e.h(판정 높이)에 해당하는 건 콜라이더 — 없으면 그림 테두리로.
            if (bodyCollider == null) bodyCollider = GetComponent<Collider2D>();
            float top = bodyCollider != null ? bodyCollider.bounds.max.y : sr.bounds.max.y;
            var at = new Vector2(transform.position.x, top + DamageNumberHeadGap);
            Color color = burnTick ? BurnTickNumberColor : crit ? CritNumberColor : DamageNumberColor;
            int size = burnTick ? BurnTickNumberSize : crit ? CritNumberSize : DamageNumberSize;
            CombatEvents.RaisePopup(at, NumberFormat.Short(amount), color, size);
        }

        /// <summary>지금 플래시 세기(1 → 0). 테스트·연출이 읽는다.</summary>
        public float FlashAmount => flash;

        /// <summary>플래시를 그리는 자식 렌더러(처음 맞을 때 만든다). 테스트가 읽는다.</summary>
        public SpriteRenderer FlashRenderer => flashSr;

        /// <summary>
        /// 원본 `if (e.flash > 0) { globalAlpha = flash × 0.75; 흰색 }`(:4798) — 몸 모양 흰 실루엣을 같은 세기로 덮는다.
        /// 원본은 흰 타원인데 그림 몹에선 몸 모양이 자연스러워 바꿨다(의도적 편차, `docs/original-parity.md` 9절).
        /// </summary>
        void ShowFlash()
        {
            bool burning = burnStacks > 0 && !IsDead;
            if (!burning && flash <= 0f)
            {
                if (flashSr != null)
                {
                    flashSr.enabled = false;
                    flashSr.gameObject.SetActive(false);
                }
                return;
            }
            if (flashSr == null)
            {
                EnsureFlash(); // Start 전에 맞았을 때만 — 보통은 스폰 때 이미 만들어져 있다
                if (flashSr == null) return;
            }
            flashSr.gameObject.SetActive(true);
            var whiteFlash = new Color(1f, 1f, 1f, flashStrength);
            var resting = burning ? BurnOverlay : new Color(1f, 1f, 1f, 0f);
            flashSr.color = Color.Lerp(resting, whiteFlash, flash);
        }

        void Die()
        {
            CurrentHp = 0f;
            StopBurnDots();
            // 도메인을 가로지르는 알림(히트스톱 등). 처치 보상은 아래 `Died` 구독자가 따로 처리한다.
            CombatEvents.RaiseEnemyKilled(gameObject);
            // 원본 killEnemy(project_test.html:1793)의 골드·경험치는 Died 구독자(트랙 A)가 처리.
            // 연쇄처치 보너스·슬라임 분열은 아직 범위 밖 — 나중 스프린트에서 붙인다.
            Died?.Invoke(this);
            // 2026-11-16, 보스 '덩어리 지배자' 사망 그림 8장 — 즉시 Destroy하면 한 프레임도 못 보여준다.
            // IDeathAnimated를 구현한 적만 자기 연출을 맡고(끝나면 스스로 Destroy), 나머지(고블린 등)는 그대로 즉시 Destroy.
            var animated = GetComponent<IDeathAnimated>();
            // 죽는 그림(2026-12-02) — 영혼 입자는 모두(원본 :1845), 몸이 흐려지는 시체는 자기 사망 연출이 없는 몹만.
            if (bodyCollider == null) bodyCollider = GetComponent<Collider2D>();
            Vector2 center = bodyCollider != null ? (Vector2)bodyCollider.bounds.center : (Vector2)sr.bounds.center;
            EnemyDeathVfx.Play(sr, center, isBoss ? BossSoulColor : SoulColor, isBoss, fadeBody: animated == null, flashMaterial);
            if (animated != null) animated.PlayDeathAndDestroy();
            else Destroy(gameObject);
        }

        // ── 죽을 때 피어오르는 영혼 입자 색(원본 `colors.soul`) ──
        /// <summary>원본 `ENEMY_COLORS`(project_test.html:3923) — 박쥐(wisp) 하늘, 고블린(oni, 목록에 없는 종류의 기본값) 연분홍, 오우거(bigOni) 연보라.</summary>
        public static readonly Color FlyerSoulColor = new Color32(0x8f, 0xd8, 0xff, 0xff);
        public static readonly Color DefaultSoulColor = new Color32(0xff, 0xb0, 0xa0, 0xff);
        public static readonly Color BruteSoulColor = new Color32(0xb0, 0xc0, 0xff, 0xff);
        /// <summary>성소 `#ff8a6a`(:4007)·보스 `#c86aff`(:4168).</summary>
        public static readonly Color ShrineSoulColor = new Color32(0xff, 0x8a, 0x6a, 0xff);
        public static readonly Color BossSoulColor = new Color32(0xc8, 0x6a, 0xff, 0xff);

        /// <summary>이 몹이 죽을 때 영혼 입자 색 — 스폰 때 종류에 맞춰 넣는다(`Systems/EnemySetup`). 안 넣으면 고블린 색.</summary>
        public Color SoulColor { get; private set; } = DefaultSoulColor;
        public void SetSoulColor(Color c) => SoulColor = c;

        /// <summary>몹 종류 → 영혼 색(원본 `ENEMY_COLORS[type] || ENEMY_COLORS.oni`).</summary>
        public static Color SoulColorFor(EnemyType type) =>
            type == EnemyType.Flyer ? FlyerSoulColor : type == EnemyType.Brute ? BruteSoulColor : DefaultSoulColor;

        /// <summary>
        /// 난이도 스케일링(트랙 A, "가상 지역 레벨")이 스폰 직후 호출한다. <c>maxHp</c> 필드만 바꾸면
        /// 이미 실행된 <see cref="Awake"/>가 세팅한 <c>CurrentHp</c>엔 반영되지 않는다 — 이 프로젝트에서
        /// 반복적으로 겪은 함정(RequireComponent 자동보충, AddComponent의 동기 Awake 실행)과 같은 종류라
        /// 전용 메서드로 묶어 실수를 막는다.
        /// </summary>
        public void SetMaxHp(float newMaxHp)
        {
            maxHp = newMaxHp;
            CurrentHp = newMaxHp;
        }
    }
}
