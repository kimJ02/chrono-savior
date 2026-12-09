using UnityEngine;
using ChronoSavior.Combat;
using ChronoSavior.Core;
using ChronoSavior.World;

namespace ChronoSavior.Characters
{
/// <summary>
/// 마법사(원본 무기 "bow"="마법 지팡이") Z 공격 — 원본 `bowFire()`/`CONFIG.bow`(project_test.html:1932-1977)
/// 그대로 이식. Z를 누르고 있으면 차지, 떼면 그 시점 차지율(chargeK = chargeT/chargeMax)로 마법탄 하나를
/// 발사한다. X 스킬(`tryMageSkill`, :2164)은 <see cref="TryUseSkill"/> — 빌드에 따라 불길 이동
/// 텔레포트(폭발 계열)나 대붕괴(중력 계열)로 갈라진다.
///
/// 스킬트리 자체(갈래 선택·티어 습득)는 <see cref="PlayerProfile.TryLearnMageTier"/> — 이 클래스는
/// 그 결과(`ProfileService.Current.mageBranch`/`mageTier`)를 매 프레임 읽어서 공식에 반영만 한다
/// (원본 `bowFire`가 `meta.skills.bow`를 매번 새로 읽는 것과 동일한 방식).
/// </summary>
public class MageAttack : MonoBehaviour, ICharacterKit, IRunResettable, ISkillSlotSource
{
    public CharacterId Character => CharacterId.Mage;
    /// <summary>마법사는 원본 `updatePlayerCommon`의 즉시-속도 이동을 쓴다(관성은 섬영 전용).</summary>
    public CharacterMover2D.MoveMode RequiredMoveMode => CharacterMover2D.MoveMode.Instant;

    /// <summary>이 캐릭터로 전환됐을 때 — 쿨다운·차지를 초기화한다(돌진 중이었으면 그만둔다).</summary>
    public void OnSelected()
    {
        cdTimer = 0f;
        ultCdTimer = 0f;
        CancelCharge();
        CancelDash();
    }

    /// <summary>다른 캐릭터로 바뀔 때 — 진행 중이던 차지와 감속·표시물을 정리한다.</summary>
    public void OnDeselected()
    {
        CancelCharge();
        CancelDash(); // 돌진 중에 다른 캐릭터로 바뀌면 그 자리에서 멈춘다(장판도 안 깐다)
    }

    /// <summary>
    /// 새 사냥 시작 시 — 원본 `resetPlayerForRun()`의 `p.atkCds`·`p.ultCd`·`p.charging` 초기화
    /// (project_test.html:1516·:1526·:1534)와 같은 일이라 캐릭터 전환 초기화를 그대로 재사용한다.
    /// 쿨다운이 남은 채로 런에 들어가면 입장 직후 잠깐 공격이 안 나간다.
    /// </summary>
    public void ResetForRun() => OnSelected();

    /// <summary>차지 중인가 — 차지 단계 깜빡임(<see cref="MageChargeVfx"/>)이 읽는다.</summary>
    public bool IsCharging => charging;
    /// <summary>차지율 0~1(`chargeT / chargeMax`).</summary>
    public float ChargeRatio => chargeMax > 0f ? Mathf.Clamp01(chargeT / chargeMax) : 0f;

    void CancelCharge()
    {
        charging = false;
        chargeT = 0f;
        firePoseTimer = 0f;
        if (mover != null) { mover.SpeedMultiplier = 1f; mover.AttackLock = CharacterMover2D.AttackMoveLock.None; }
    }

    /// <summary>차지 중이거나 발사 자세가 남았으면 땅에서 제자리(공중은 원본대로) — 사용자 결정 2026-11-16, 의도적 편차.</summary>
    public bool HoldsPosition => charging || firePoseTimer > 0f;

    void ApplyMoveLock()
    {
        // 2026-11-22 사용자 — 점프 중에 공격을 꾹 누르면 공중에서도 좌우로 안 움직인다(예전 RootOnGround는 공중 자유)
        if (mover != null) mover.AttackLock = HoldsPosition ? CharacterMover2D.AttackMoveLock.Root : CharacterMover2D.AttackMoveLock.None;
    }

    // ---- HUD 스킬 슬롯 (원본 syncHUD 슬롯 부분 :6319~:6352) ----

    /// <summary>Z 칸 — 원본 `clamp(p.atkCds.bow / p.bowCdMax, 0, 1)`(:6321)과 남은 초.</summary>
    public SkillSlotState AttackSlot => SkillSlotState.Cooldown(cdTimer, attackCdMax);

    /// <summary>X 칸 — 원본 `clamp(p.ultCd / p.ultCdMax, 0, 1)`(:6352). 빌드가 없으면 X가 안 나가서 늘 비어 있다.</summary>
    public SkillSlotState SkillSlot => SkillSlotState.Cooldown(ultCdTimer, ultCdMax);

    /// <summary>
    /// 원본 버프 줄의 마법사 몫 — 차지 중이면 차지율(`:6291`), 폭발 빌드면 그 표시(`:6292`, 원본은 층을 안 보고
    /// 갈래만 본다). 원본 차지 앞 글자 '満'은 뺐다 — 일본 신자체라 한국어 윈도 기본 글꼴에 없어 네모로 뜰 수 있다
    /// (HUD의 다른 줄도 원본의 '殺'·'⚔'를 빼고 쓴다).
    /// </summary>
    string buffText;
    int buffPct;
    bool buffBoom;

    public string BuffText
    {
        get
        {
            // 보이는 값이 그대로면 지난 글자를 다시 쓴다(2026-12-09 렉 최적화 32번)
            int pct = charging ? Mathf.RoundToInt(chargeT / chargeMax * 100f) : -1;
            bool boom = ProfileService.Current.mageBranch == MageBranch.Explosion;
            if (buffText != null && pct == buffPct && boom == buffBoom) return buffText;
            buffPct = pct; buffBoom = boom;
            string s = charging ? $"차지 {pct}%" : "";
            if (boom)
                s += (s.Length > 0 ? "   " : "") + "폭발탄 · 불길 이동";
            buffText = s;
            return s;
        }
    }

    [Header("원본 CONFIG.bow 그대로 (거리·속도는 100px=1유닛 축척)")]
    // cooldown/baseDamage는 매 프레임 Core.PlayerStatCalculator + MageSpecConfig에서 다시 계산되는
    // "표시용 현재값"이다 — 인스펙터에서 수정해도 다음 프레임에 덮어써진다(BaseCooldownConst만 진짜 기준값).
    public float cooldown = 0.5f;          // B.cd ÷ 공격속도 배수 × 티어 쿨감(project_test.html:1941-1942)
    public float baseDamage = 9f;          // statAtk() × B.dmg(0.9) — 골드 강화(atk)가 반영됨
    const float BaseCooldownConst = 0.5f;  // 원본 B.cd(project_test.html:609) — 이 값만 고정 기준
    public float chargeMax = 1.0f;         // B.chargeMax
    public float chargeDmgMult = 1.6f;     // B.chargeDmg
    public int basePierce = 2;             // B.pierce
    public int chargePierce = 4;           // B.chargePierce
    public float projectileSpeed = 10.8f;  // B.speed 1080px/s
    public float projectileRange = 8.8f;   // B.range 880px
    public float chargeMoveSlow = 0.5f;    // 원본 chargeSlow
    /// <summary>발사 자세 시간(초) ÷ 공속 배수 — 원본 `p.attackDur = 0.2 / statAs()`(:1939). 원본은 이 동안도 이동 자유(`attackRapid`)지만,
    /// 2026-11-16부터 땅에선 이 동안 제자리(<see cref="CharacterMover2D.AttackMoveLock.RootOnGround"/>, 의도적 편차).</summary>
    public const float FirePoseBase = 0.2f;

    /// <summary>발사 때 공격 그림을 이 번호(0부터)부터 튼다 — 5번째 그림(몸을 앞으로 기울임) → 6번 내뻗기 → 7번 마무리.</summary>
    public const int AttackCastFrame = 4;
    public float nearestEnemySearchRadius = 6.2f; // 원본 nearestEnemy(maxDist=620px)(project_test.html:2155)

    [Tooltip("마탄 프리팹(Assets/Prefabs/Combat/MageBolt).")]
    [SerializeField] MageProjectile boltPrefab;

    /// <summary>씬 검증과 테스트가 읽고 넣는다.</summary>
    public MageProjectile BoltPrefab { get => boltPrefab; set => boltPrefab = value; }

    public Color boltColor = new Color(0.55f, 0.8f, 1f);

    CharacterMover2D mover;
    CircleCollider2D bodyCol;
    PlayerHealth health;
    float cdTimer;
    bool charging;
    float chargeT;
    float firePoseTimer; // 발사 뒤 제자리 자세가 남은 시간 — 발사 순간의 공속으로 정한다(도중에 스탯이 바뀌어도 안 흔들리게)
    float ultCdTimer;
    // 쿨다운을 **건 순간**의 최대치 — HUD 슬롯 덮개 비율의 분모. 원본 `p.bowCdMax`(:1942)·`p.ultCdMax`(:2177)도
    // 발사·시전 때 정해진다(`cooldown`은 매 프레임 다시 계산되므로 분모로 쓰면 도중에 스탯이 바뀔 때 튄다).
    float attackCdMax;
    float ultCdMax;

    CharacterFlipbook flipbook; // 몸 그림 — 발사 순간 공격 자세(2026-11-17 플립북 전환)

    void Awake()
    {
        flipbook = GetComponent<CharacterFlipbook>();
        mover = GetComponent<CharacterMover2D>();
        bodyCol = GetComponent<CircleCollider2D>();
        health = GetComponent<PlayerHealth>();

        // 차지 표시(단계마다 캐릭터가 깜빡임, `MageChargeVfx`)는 씬의 Player에 같이 놓여 있다 — 예전엔 여기서 붙였다(2026-11-05 생성 책임 2-1, 씬이 원본).
    }

    /// <summary>
    /// 사냥이 끝나거나 로비로 나가는 순간 즉시 차지를 취소한다 — 아래 <see cref="Update"/>의
    /// IsRunning 가드만으로는 "차지 중에 죽어서 Run을 벗어난" 경우 로비에 반투명 차지 표시
    /// (차지 깜빡임 <see cref="MageChargeVfx"/>)가 그대로 남는 걸 못 막는다(Update 자체가 멈추니 그걸
    /// 꺼 줄 코드도 같이 멈춘다). 다음 StartRun의 ResetForRun이 결국 정리하긴 하지만, 그 사이
    /// 로비에 떠 있는 걸 막으려고 전환 즉시 처리한다.
    /// </summary>
    void OnEnable() => GameState.Changed += HandleGameStateChanged;
    void OnDisable() => GameState.Changed -= HandleGameStateChanged;
    void HandleGameStateChanged(GameScene scene)
    {
        if (scene != GameScene.Run) { CancelCharge(); CancelDash(); }
    }

    void Update()
    {
        UpdateDash(Time.deltaTime); // 화염돌진은 사냥 밖 게이트와 무관하게 끝까지 간다
        var profile = ProfileService.Current;
        var branch = profile.mageBranch;
        int tier = profile.mageTier;

        // 골드 강화가 반영된 파생 스탯을 매 프레임 새로 계산(원본 statAtk()/statAs()가 호출마다
        // 다시 계산되는 함수인 것과 동일한 방식) — 필드 자기 자신이 아니라 항상 프로필+상수에서
        // 새로 굴리므로 매 프레임 곱해지는 식으로 값이 누적(compounding)되는 버그가 없다.
        baseDamage = PlayerStatCalculator.ComputeAtk(profile) * PlayerStatCalculator.BowDamageMult;
        // 원본 `p.bowCdMax = B.cd / statAs() * cdMult() * cdBonus`(:1942) — `cdMult()`가 '시간의 조각'이다.
        cooldown = BaseCooldownConst / PlayerStatCalculator.ComputeAttackSpeedMultiplier(profile)
            * PlayerStatCalculator.ComputeCooldownMultiplier(profile)
            * MageSpecConfig.BowCooldownBonus(branch, tier); // 원본 :1941-1942

        // 이번 프레임 시작 시점(직전 프레임까지의) 차지 상태를 기준으로 감속을 먼저 적용한다 —
        // 발사(release)되는 바로 그 프레임도 "떼기 직전까지는 차지 중"이었으므로 감속이 맞다.
        // 아래에서 곧바로 charging이 꺼질 수 있어(발사 처리) 순서를 이렇게 잡아야 한다.
        if (mover != null) mover.SpeedMultiplier = charging ? chargeMoveSlow : 1f;
        firePoseTimer = Mathf.Max(0f, firePoseTimer - Time.deltaTime);
        ApplyMoveLock();

        cdTimer -= Time.deltaTime;
        ultCdTimer -= Time.deltaTime;

        // 로비 등 Run 밖에서는 "새 입력을 받아 액션을 거는" 부분만 막는다 — 위 쿨다운 표시·차지
        // 감속 재계산은 그대로 둬야 한다(PlayMode 테스트가 Update()를 직접 돌려 이 값들을 확인하는데,
        // 테스트의 GameState는 기본 Lobby라 여기를 통째로 막으면 테스트가 깨진다 — 실제로 한 번
        // 그렇게 했다가 Cooldown_ScalesWithAttackSpeedUpgrade 등을 깨뜨렸다). 막아야 하는 건
        // GameInput.AttackHeld/UltDown을 "새로" 읽어 공격·스킬을 거는 지점뿐이다 — GameInput.
        // MenuConfirmDown이 같은 Z를 메뉴 확인에도 쓰기 때문에(10-24), 로비 진입 직후 메뉴를
        // 확인하려는 Z가 그대로 공격으로 읽혀 차지 0%짜리 화살이 나가는 게 이번 버그였다.
        // (GameInput도 사냥 밖에선 Z·X·C를 안 눌린 것으로 돌려준다 — 이 줄과 따로, 메뉴에서 사냥으로 들어올 때 누르던 키는 한 번 떼야 읽힌다.)
        if (!GameState.IsRunning) return;

        if (GameInput.UltDown && ultCdTimer <= 0f) TryUseSkill(profile, branch, tier);

        bool held = GameInput.AttackHeld;
        if (held && !charging && cdTimer <= 0f)
        {
            charging = true;
            chargeT = 0f;
        }

        if (charging)
        {
            chargeT = Mathf.Min(chargeMax, chargeT + Time.deltaTime);
            float k = chargeT / chargeMax;

            if (!held)
            {
                Fire(k, branch, tier);
                charging = false;
                cdTimer = attackCdMax = cooldown;
                firePoseTimer = FirePoseBase / Mathf.Max(0.01f, PlayerStatCalculator.ComputeAttackSpeedMultiplier(profile));
            }
        }
        ApplyMoveLock(); // 이번 프레임에 차지를 시작·발사했으면 바로 반영(다음 물리 틱부터)
    }

    void Fire(float chargeK, MageBranch branch, int tier)
    {
        // 원본: aimX=우-좌, aimY=아래-위(화면좌표). Unity는 Y+가 위라 아래-위 항을 뒤집어서
        // "위 화살표=+Y"가 되게 맞췄다(원본과 시각적으로 동일한 결과).
        float aimX = (GameInput.Right ? 1 : 0) - (GameInput.Left ? 1 : 0);
        float aimY = (GameInput.Up ? 1 : 0) - (GameInput.Down ? 1 : 0);
        FireAimed(chargeK, branch, tier, aimX, aimY);
    }

    /// <summary>
    /// 조준 방향을 받아서 쏜다(원본 `bowFire(chargeK, aimX, aimY)` 본체). 방향키를 읽는 <see cref="Fire"/>와 나눈 건
    /// 테스트가 위·아래 조준을 재현하려고 — 키 입력은 테스트에서 흉내 낼 수 없다.
    /// </summary>
    void FireAimed(float chargeK, MageBranch branch, int tier, float aimX, float aimY)
    {
        bool gravityOrb = MageSpecConfig.IsGravityOrb(branch, tier);
        int fireTier = MageSpecConfig.FireTier(branch, tier);
        int facing = mover != null ? mover.Facing : 1;

        // 원본(project_test.html:1951-1954) — 중력 계열에서 방향키 없이 "아래"만 누르면(우리 좌표계는
        // 아래=aimY<0), 발사와 별개로 그 자리에 즉시 중력점을 하나 터뜨린다.
        // 위치는 원본 `(p.x, p.y - 34)` — p.y는 **발**이라 발에서 0.34 **위**다(PlayerBody 참고).
        // 예전엔 몸 중심에서 0.34 아래로 옮겨져 있었다(원본 Y+가 아래인 걸 "아래"로 잘못 읽음).
        Vector2 feet = PlayerBody.Feet(transform, bodyCol);
        // 2026-11-10 사운드 적용 — 갈래가 아직 안 정해졌으면(branch == None) 전용 사운드(기본 공격)로.
        if (branch == MageBranch.Explosion) SfxEvents.RaiseMageFireAttack();
        else if (branch == MageBranch.Gravity) SfxEvents.RaiseMageGravityAttack();
        else SfxEvents.RaiseMageBasicAttack();
        // 공격 자세는 갈래와 상관없이 발사마다(예전엔 효과음 이벤트 중 기본 공격 것만 들어서 불·블랙홀 법사는 모션이 안 나왔다 — 2026-11-17)
        // 2026-11-22 — 차지 자세가 준비 동작(1~3번)을 이미 보여 주므로 발사 땐 5번(내뻗기 직전)부터, 다음 발사 전에 끝나게 빨리.
        // 예전엔 1번부터 다시 틀어(0.58초) 실제 시전(6번)이 탄보다 0.4초 늦었고, 공속이 빠르면 재생 중이라 다음 발사를 무시했다.
        if (flipbook != null) flipbook.PlayAttackSynced(AttackCastFrame, Mathf.Min(cooldown, FirePoseBase + 0.1f));
        if (gravityOrb && aimY < 0f && aimX == 0f)
            MageSkillEffects.DetonateGravityOrb(feet + new Vector2(0f, 0.34f), tier, chargeK, facing);

        if (aimX == 0f && aimY == 0f) aimX = facing;
        Vector2 aim = new Vector2(aimX, aimY).normalized;
        if (Mathf.Abs(aim.x) > 0.1f)
        {
            facing = aim.x > 0f ? 1 : -1; // 원본 :1959 `p.facing = Math.sign(aimX)` — 아래 탄 위치도 이 값을 쓴다
            if (mover != null) mover.SetFacing(facing);
        }

        float dmg = MageSpecConfig.BowDamage(branch, tier, chargeK, chargeDmgMult, baseDamage);
        int pierce = MageSpecConfig.BowPierce(branch, tier, chargeK, basePierce, chargePierce);
        bool inf = MageSpecConfig.BowInfinitePierce(branch, tier, chargeK);
        float spd = projectileSpeed * (1f + 0.3f * chargeK);
        float life = MageSpecConfig.BowLife(branch, tier, chargeK, projectileRange, projectileSpeed);
        float sizeMul = MageSpecConfig.BowSize(branch, tier, chargeK);
        bool explosive = MageSpecConfig.BowExplosive(branch, tier);
        float explosionPower = MageSpecConfig.BowExplosionPower(chargeK);
        bool charged = chargeK >= 0.5f;

        // 원본 `x: p.x + p.facing * 26, y: p.y - 36`(:1965) — 발에서 0.36 위, 좌우는 **바라보는 방향** 쪽. 위·아래로
        // 똑바로 쏠 때도 바라보는 쪽에서 나간다 — 예전엔 조준의 x 부호를 써서 수직 조준이면 늘 오른쪽에서 나갔다.
        // 높이는 몸 중심에서 재면 키 0.5짜리 고블린 머리 위로 지나간다(발 기준, PlayerBody).
        Vector3 spawnPos = new Vector3(feet.x + facing * 0.26f, feet.y + 0.36f, 0f);

        // 화염왕관(폭발 전설, 2026-11-19 테스트 유물) — 완충 Z가 조준 지점에 떨어지는 화염 파편으로 바뀐다
        if (chargeK >= FullChargeK && Relics.Rank("flameCrown") > 0)
        {
            FireFlameCrown(spawnPos, aim);
            return;
        }

        MageProjectile.Spawn(boltPrefab, spawnPos, aim * spd, dmg, pierce, life, sizeMul, boltColor,
            inf, charged, explosive, explosionPower, gravityOrb, chargeK, tier, transform.position, facing);

        // 마법사 세트 3(2026-11-19 유물) — Z를 0.6초 안에 이어 쏘면 메아리 탄 2발(35%)
        if (Relics.CharacterSet3 && Time.time - lastZTime < SetEchoWindow)
            for (int i = 0; i < 2; i++)
            {
                Vector2 v = (Vector2)(Quaternion.Euler(0f, 0f, i == 0 ? 8f : -8f) * aim) * spd;
                MageProjectile.Spawn(boltPrefab, spawnPos, v, dmg * 0.35f, 0, life * 0.7f, sizeMul * 0.6f, RelicFx.Gold,
                    false, false, explosive, explosionPower * 0.5f, gravityOrb, 0f, tier, transform.position, facing);
            }
        lastZTime = Time.time;

        // 잔광 탄환(마법사 기본공격, 2026-11-19 테스트 유물) — n번째 Z마다 옆으로 갈라지는 작은 탄
        if (Relics.Rank("mageEcho") > 0)
        {
            echoShots++;
            if (echoShots >= Relics.VI("mageEcho", 0))
            {
                echoShots = 0;
                Relics.Proc("mageEcho");
                int n = Relics.VI("mageEcho", 1);
                float mult = Relics.V("mageEcho", 2) * (Relics.Awakened("mageEcho") ? 1.35f : 1f);
                for (int i = 0; i < n; i++)
                {
                    float deg = (i % 2 == 0 ? 1f : -1f) * (14f + 10f * (i / 2));
                    Vector2 v = (Vector2)(Quaternion.Euler(0f, 0f, deg) * aim) * spd;
                    MageProjectile.Spawn(boltPrefab, spawnPos, v, dmg * mult, 0, life * 0.8f, sizeMul * 0.7f, boltColor,
                        false, false, explosive, explosionPower * 0.6f, gravityOrb, 0f, tier, transform.position, facing);
                }
            }
        }
    }

    /// <summary>완충으로 볼 차지 값(이 이상이면 화염왕관이 발동).</summary>
    const float FullChargeK = 0.95f;
    const float SetEchoWindow = 0.6f;
    int echoShots;
    float lastZTime = -10f;

    /// <summary>화염왕관 — 조준 방향의 가장 가까운 적(없으면 앞 5유닛) 위로 파편이 쏟아진다.</summary>
    void FireFlameCrown(Vector2 from, Vector2 aim)
    {
        Vector2 target = from + aim * 5f;
        float best = float.MaxValue;
        foreach (var c in RelicFx.Nearest(from, 8, 9f))
        {
            Vector2 p = RelicFx.Center(c);
            if (Vector2.Dot(p - from, aim) < 0f) continue;
            float d = (p - from).sqrMagnitude;
            if (d < best) { best = d; target = p; }
        }
        Relics.Proc("flameCrown");
        int n = Relics.VI("flameCrown", 0);
        bool gold = Relics.Awakened("flameCrown");
        float mult = Relics.V("flameCrown", 1) * (gold ? 1.35f : 1f); // 각성 — 파편 위력 +35%
        for (int i = 0; i < n; i++)
        {
            float x = target.x + (i - (n - 1) * 0.5f) * 0.7f + Random.Range(-0.2f, 0.2f);
            var start = new Vector2(x - 1.2f, target.y + 5.5f + i * 0.35f);
            RelicProjectile.Spawn(start, new Vector2(0.25f, -1f), 9f, 2.5f, mult, RelicProjectile.Mode.Falling,
                VfxKeys.MageFireProjectileLarge, gold ? RelicFx.Gold : Color.white, 0.3f, 0, 1.0f, VfxKeys.MageFireExplosion);
        }
        HitFeel.Shake(4f, 0.15f);
    }

    /// <summary>원본 `tryMageSkill()`(project_test.html:2164) — X 스킬.</summary>
    void TryUseSkill(PlayerProfile profile, MageBranch branch, int tier)
    {
        if (branch == MageBranch.None || tier < 1) return; // 원본: "빌드 1층부터 X 스킬 사용 가능"(:2169)

        int facing = mover != null ? mover.Facing : 1;
        if (branch == MageBranch.Explosion)
        {
            SfxEvents.RaiseMageFireSkill();
            FireTeleportDash(tier, facing);
        }
        else
        {
            // 깔아 둔 블랙홀(중력점)이 범위 안에 없으면 아무것도 안 하고 쿨다운도 안 쓴다(2026-10-25 사용자 — 원본은 정면에 한 번 터뜨렸다).
            if (!MageSkillEffects.AnyWellInCollapseRange(transform.position)) return;
            Vector2? nearest = FindNearestEnemyPosition();
            SfxEvents.RaiseMageGravitySkill();
            MageSkillEffects.GravityCollapse(tier, transform.position, facing, nearest);
        }
        // 원본 `p.ultCdMax = ... * cdMult()`(:2177) — 궁극기 쿨타임에도 '시간의 조각'이 붙는다.
        ultCdTimer = ultCdMax = MageSpecConfig.UltCooldown(branch, tier)
                     * PlayerStatCalculator.ComputeCooldownMultiplier(ProfileService.Current) // 원본 :2177
                     * (1f - Relics.V("rewindCore", 0)); // 역행의 시계핵(중력 갈래 유물, 2026-11-19) — 붕괴 쿨타임 -15/30/45%
        if (Relics.Rank("rewindCore") > 0) Relics.Proc("rewindCore");
    }

    /// <summary>원본 `mageFireTeleport()`(project_test.html:2132) — 방향키 방향(없으면 정면)으로
    /// 이동하고(2026-11-09부터 순간이동 대신 짧은 화염돌진), 지나온 경로에 불길 장판을 남긴다.</summary>
    void FireTeleportDash(int tier, int facing)
    {
        float dx = (GameInput.Right ? 1 : 0) - (GameInput.Left ? 1 : 0);
        float dy = (GameInput.Up ? 1 : 0) - (GameInput.Down ? 1 : 0);
        TeleportTowards(dx, dy, tier, facing);
    }

    /// <summary>
    /// 원본 `mageFireTeleport()`(project_test.html:2132~:2152) 본체 — 방향(dx, dy, Unity라 위가 +)으로 순간이동하고
    /// 지나온 길에 불길을 깐다. 전부 **발** 기준이다(원본 `p.y`).
    ///
    /// 착지(원본 :2141~:2146): 도착 X는 맵 안(28px), 도착 높이는 천장 아래이면서 **도착 X에서 "지금 발 높이 이하"의
    /// 가장 가까운 발판·바닥**보다 위다 — 그래서 밟고 있는 발판을 뚫고 내려가지 않는다. 그 높이 밑의 발판·바닥보다
    /// 낮으면 그 위에 세운다. 예전엔 바닥 아래만 막고 나머지는 물리에 맡겨서, 발판 속으로 들어가거나 위로 쓰면
    /// 화면 밖까지 올라갔다.
    /// </summary>
    void TeleportTowards(float dx, float dy, int tier, int facing)
    {
        if (mover == null) return;
        Vector2 feet = PlayerBody.Feet(transform, bodyCol);
        float bodyOffset = transform.position.y - feet.y; // 몸 중심 = 발 + 반지름

        if (dx == 0f && dy == 0f) dx = facing;
        Vector2 dir = new Vector2(dx, dy).normalized;
        if (Mathf.Abs(dir.x) > 0.1f) mover.SetFacing(dir.x > 0f ? 1 : -1);

        float toX = Mathf.Clamp(feet.x + dir.x * MageSpecConfig.TeleportDistanceX,
            FieldBounds.MinX + MageSpecConfig.TeleportWallInset, FieldBounds.MaxX - MageSpecConfig.TeleportWallInset);
        float toY = feet.y + dir.y * MageSpecConfig.TeleportDistanceY;
        const float onePixel = 0.01f; // 원본 `groundYBelow(...) - 1`
        float floorFromHere = FieldLayout.SurfaceBelow(toX, feet.y);
        toY = Mathf.Clamp(toY, floorFromHere + onePixel, FieldLayout.TeleportCeilingY);
        float floorY = FieldLayout.SurfaceBelow(toX, toY);
        if (toY < floorY + onePixel) toY = floorY + onePixel;


        if (TryGetComponent(out PlayerAfterimages afterimages)) afterimages.Spawn(transform.position); // 원본 출발 자리 잔상(:2147)
        health?.GrantInvuln(MageSpecConfig.TeleportInvuln); // 원본 :2149 — 돌진을 시작할 때부터
        HitFeel.Shake(5f, 0.15f); // 원본 mageFireTeleport(:2152)

        // 원본 spawnFlameLine(:2008) — 출발·도착 사이를 n등분한 n+1곳에 불길 장판(피해·화상). 자리·개수는 원본 그대로 정해 두고 **돌진이 끝나면** 깐다(Codex 합의).
        // 단 **발밑이 바닥·발판인 곳에만**: 2026-11-09 사용자 "공중에서 쓰면 불길이 남으면 안 되지" — 원본은 공중에도 깔았다(의도적 편차, `docs/original-parity.md`).
        dashHit.Clear();

        // 화염돌진(2026-11-09 사용자 "순간이동 느낌이라 별로, 화염돌진처럼") — 같은 도착점으로 DashDuration초에 걸쳐 날아간다(의도적 편차: 원본은 즉시 이동).
        dashFrom = transform.position;
        dashTo = new Vector3(toX, toY + bodyOffset, transform.position.z);
        dashT = 0f;
        dashTier = tier;
        dashGhosts = 0;
        dashing = true;
        // 2026-12-02 사용자 — 바닥 불길은 남기지 않는다(그림·장판 둘 다). 지나가며 맞히는 피해는 UpdateDash.
        FireDashVfx.Play(dashFrom, dashTo, DashDuration, null, 0f);
        UpdateDash(0f);
    }

    // ---- 화염돌진(2026-11-09) ----
    /// <summary>돌진 시간(초) — 같은 도착점까지 이만큼 걸려 날아간다(감속 곡선 <see cref="FireDashVfx.Ease"/>).</summary>
    public const float DashDuration = 0.2f;
    /// <summary>돌진 중 잔상 수(출발 자리 잔상 말고 더) — 날아가는 느낌.</summary>
    public const int DashGhosts = 2;
    /// <summary>바닥 불꽃(그림만) 간격 — 2026-12-02부터 돌진은 바닥 불꽃을 남기지 않는다(에디터 미리보기 도구만 쓴다).</summary>
    public const float FlameSpacingMin = 0.16f, FlameSpacingMax = 0.3f;

    bool dashing;
    float dashT;
    Vector3 dashFrom, dashTo;
    int dashTier, dashGhosts;
    /// <summary>이번 돌진에 이미 맞은 적 — 한 번만 맞는다.</summary>
    readonly System.Collections.Generic.HashSet<Collider2D> dashHit = new System.Collections.Generic.HashSet<Collider2D>();

    void CancelDash()
    {
        dashing = false;
        dashHit.Clear();
    }

    /// <summary>돌진 중인가(테스트·그림용).</summary>
    public bool IsDashing => dashing;

    /// <summary>
    /// 돌진을 한 프레임 진행한다 — 위치를 직접 정하고(원본처럼 지형과 안 부딪힌다), 이번 프레임에 지나간 선분 둘레의 적을 화염으로 한 번씩 맞힌다
    /// (2026-12-02 사용자 — 예전엔 다 가면 불길 장판을 원본 자리에 깔았다. 의도적 편차).
    /// </summary>
    void UpdateDash(float dt)
    {
        if (!dashing || mover == null) return;
        dashT += dt;
        float k = Mathf.Clamp01(dashT / DashDuration);
        Vector2 before = transform.position;
        mover.Teleport(Vector3.Lerp(dashFrom, dashTo, FireDashVfx.Ease(k)));
        DashBurn(before, transform.position);
        while (dashGhosts < DashGhosts && k >= (dashGhosts + 1f) / (DashGhosts + 1f))
        {
            if (TryGetComponent(out PlayerAfterimages ghosts)) ghosts.Spawn(transform.position);
            dashGhosts++;
        }
        if (k < 1f) return;
        dashing = false;
        dashHit.Clear();
    }

    /// <summary>선분 a→b(몸 중심이 지나간 길) 둘레 <see cref="MageSpecConfig.DashHitRadius"/> 안의 적 — 이번 돌진에서 처음이면 화염 피해 + 화상.</summary>
    void DashBurn(Vector2 a, Vector2 b)
    {
        float r = MageSpecConfig.DashHitRadius;
        Vector2 mid = (a + b) * 0.5f;
        float reach = Vector2.Distance(a, b) * 0.5f + r + 0.5f;
        var profile = ProfileService.Current;
        float atk = PlayerStatCalculator.ComputeAtk(profile);
        float crit = PlayerStatCalculator.ComputeCritChance(profile);
        float mult = MageSpecConfig.DashDamageMult(dashTier);
        var overlapHits = PhysicsQuery.Circle(mid, reach); // 빌린 목록(2026-12-09 최적화 13번)
        foreach (var col in overlapHits)
        {
            if (col == null || !col.CompareTag("Enemy") || dashHit.Contains(col)) continue;
            var tp = TargetParts.Of(col); // 부품 한 번에(2026-12-09 최적화 23번)
            var protectable = tp.Protectable;
            if (protectable != null && protectable.IsSpawnProtected) continue;
            var target = tp.Damageable;
            if (target == null || target.IsDead) continue;
            Vector2 c = col.bounds.center;
            float extra = Mathf.Min(col.bounds.extents.x, col.bounds.extents.y);
            if (DistToSegment(c, a, b) > r + extra) continue;
            dashHit.Add(col);
            float dmg = DamageCalculator.Roll(atk * mult, crit, out _);
            float dir = Mathf.Sign(c.x - a.x); if (dir == 0f) dir = mover != null ? mover.Facing : 1;
            target.TakeDamageWithKnockback(dmg, gameObject, dir, 0f, MageSpecConfig.DashHitstop); // 넉백 없음
            tp.Element?.ApplyBurn(MageSpecConfig.DashBurnStacks(dashTier));
        }
        PhysicsQuery.Release(overlapHits);
    }

    static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float len2 = ab.sqrMagnitude;
        if (len2 < 1e-8f) return Vector2.Distance(p, a);
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
        return Vector2.Distance(p, a + ab * t);
    }

    /// <summary>이번 돌진에 맞은 적 수(테스트용).</summary>
    public int DashHitCount => dashHit.Count;


    /// <summary>원본 `nearestEnemy()`(project_test.html:2155) — 대붕괴가 중력점이 하나도 없을 때 쓸 대체 좌표.</summary>
    Vector2? FindNearestEnemyPosition()
    {
        Vector2? best = null;
        float bestDist = nearestEnemySearchRadius;
        var overlapHits = PhysicsQuery.Circle(transform.position, nearestEnemySearchRadius); // 빌린 목록(2026-12-09 최적화 13번)
        foreach (var col in overlapHits)
        {
            if (!col.CompareTag("Enemy")) continue;
            var tp = TargetParts.Of(col); // 부품 한 번에(2026-12-09 최적화 23번)
            var protectable = tp.Protectable;
            if (protectable != null && protectable.IsSpawnProtected) continue;
            var dmgable = tp.Damageable;
            if (dmgable != null && dmgable.IsDead) continue;

            float d = Vector2.Distance(transform.position, col.transform.position);
            if (d < bestDist) { bestDist = d; best = col.transform.position; }
        }
        PhysicsQuery.Release(overlapHits);
        return best;
    }
}
}
