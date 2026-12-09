using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Combat
{
    /// <summary>
    /// 마법사 스킬트리(전문화) 수치 전부 — 원본 `SPEC.bow`(project_test.html:897-914)의 두 갈래
    /// ("move"=폭발, "conv"=중력) 5티어와, 그 갈래들이 실제로 바꾸는 `bowFire`/`spawnFireExplosion`/
    /// `spawnFlameTrail`/`gravityImpactRadius`/`gravityImpactDamage`/`spawnGravityWell`/`gravityCollapse`
    /// 공식(1932~2179줄)을 그대로 옮겼다. 거리·속도 상수는 전부 100px=1유닛 축척(÷100)했다.
    ///
    /// 여기 있는 건 전부 순수 함수(상태 없음) — 실제로 Physics2D 질의를 하거나 `IDamageable`을
    /// 호출하는 부분은 <see cref="MageSkillEffects"/>에 있다. 이 클래스는 "공식"만 담당한다.
    ///
    /// **숫자는 데이터 에셋(<see cref="MageSpecData"/>)에서 읽는다**(2026-12-08 SO 전환). 여기 남은 건 공식의 모양과
    /// 층·차지 문턱뿐 — 세기를 바꾸려면 에셋(`Assets/Resources/Weapons/Weapon_Mage.asset`)을 고친다.
    /// </summary>
    public static class MageSpecConfig
    {
        static MageSpecData data;

        /// <summary>
        /// 지금 쓰는 수치 — 처음 읽을 때 `Resources/Weapons/Weapon_Mage`에서 불러온다. 에셋이 없으면 경고 한 번 +
        /// 코드 기본값(= 원본 수치). 테스트는 복제본을 넣었다가 <c>null</c>로 되돌린다(다음에 다시 불러옴).
        /// </summary>
        public static MageSpecData Data
        {
            get
            {
                if (data == null)
                {
                    data = Resources.Load<MageSpecData>(MageSpecData.ResourcePath);
                    if (data == null)
                    {
                        Debug.LogWarning($"[MageSpecConfig] Resources/{MageSpecData.ResourcePath} 없음 — 코드 기본값으로 돈다(메뉴 ChronoSavior/무기 수치/에셋 만들기).");
                        data = ScriptableObject.CreateInstance<MageSpecData>();
                    }
                }
                return data;
            }
            set => data = value;
        }

        public static int FireTier(MageBranch branch, int tier) => branch == MageBranch.Explosion ? tier : 0;
        public static int FrostTier(MageBranch branch, int tier) => branch == MageBranch.Gravity ? tier : 0;
        public static bool IsGravityOrb(MageBranch branch, int tier) => FrostTier(branch, tier) > 0;

        /// <summary>원본 `cdBonus`(project_test.html:1941) — 두 갈래 중 하나라도 4티어 이상이면 쿨감 22%.</summary>
        public static float BowCooldownBonus(MageBranch branch, int tier) =>
            (FireTier(branch, tier) >= 4 || FrostTier(branch, tier) >= 4) ? Data.bow.tier4CooldownMult : 1f;

        /// <summary>원본 `dmg`(project_test.html:1946). `weaponBaseDamage`는 이미 statAtk×B.dmg가 반영된 값.</summary>
        public static float BowDamage(MageBranch branch, int tier, float chargeK, float chargeDmgMult, float weaponBaseDamage)
        {
            int fireTier = FireTier(branch, tier);
            int frostTier = FrostTier(branch, tier);
            bool gravityOrb = frostTier > 0;
            int tierBoost = Mathf.Max(fireTier, frostTier);
            var b = Data.bow;
            float baseMult = gravityOrb ? b.gravityOrbDamageMult : (1f + chargeDmgMult * chargeK);
            return weaponBaseDamage * baseMult * (1f + tierBoost * b.damagePerTier + (fireTier >= 4 ? b.fireTier4DamageBonus : 0f));
        }

        /// <summary>원본 `pierce`(project_test.html:1947).</summary>
        public static int BowPierce(MageBranch branch, int tier, float chargeK, int basePierce, int chargePierce)
        {
            int fireTier = FireTier(branch, tier);
            int frostTier = FrostTier(branch, tier);
            bool gravityOrb = frostTier > 0;
            bool inf = !gravityOrb && chargeK >= 0.99f && frostTier >= 5;
            if (gravityOrb) return 1;
            if (inf) return 9999;
            return basePierce + Mathf.FloorToInt(chargeK * chargePierce) + (fireTier >= 5 ? Data.bow.fireTier5PierceBonus : 0);
        }

        public static bool BowInfinitePierce(MageBranch branch, int tier, float chargeK) =>
            !IsGravityOrb(branch, tier) && chargeK >= 0.99f && FrostTier(branch, tier) >= 5;

        /// <summary>원본 `size`(project_test.html:1968) — 판정/시각 크기 배율.</summary>
        public static float BowSize(MageBranch branch, int tier, float chargeK) =>
            1f + chargeK * Data.bow.sizePerCharge + (FireTier(branch, tier) >= 5 ? Data.bow.fireTier5SizeBonus : 0f);

        /// <summary>원본 `life`(project_test.html:1967) — 중력탄은 차지에 따라 짧게, 무한관통이면 사실상 무한.</summary>
        public static float BowLife(MageBranch branch, int tier, float chargeK, float projectileRange, float projectileSpeed)
        {
            if (IsGravityOrb(branch, tier)) return Data.bow.gravityOrbLife + chargeK * Data.bow.gravityOrbLifePerCharge;
            if (BowInfinitePierce(branch, tier, chargeK)) return 99f;
            return projectileRange / projectileSpeed;
        }

        public static bool BowExplosive(MageBranch branch, int tier) => !IsGravityOrb(branch, tier) && FireTier(branch, tier) > 0;

        /// <summary>원본 `explosionPower`(project_test.html:1973).</summary>
        public static float BowExplosionPower(float chargeK) =>
            chargeK >= 0.99f ? Data.bow.explosionPowerFull : chargeK >= 0.5f ? Data.bow.explosionPowerHalf : Data.bow.explosionPowerLow;

        // ---- 화염 폭발 (spawnFireExplosion, project_test.html:1978) ----
        public static float FireExplosionRadius(int tier) => Data.fireExplosion.radius + tier * Data.fireExplosion.radiusPerTier + (tier >= 5 ? Data.fireExplosion.radiusTier5 : 0f);
        public static float FireExplosionDamageMult(int tier, float power) => (Data.fireExplosion.damage + tier * Data.fireExplosion.damagePerTier) * power;
        public static int FireExplosionBurnStacks(int tier) => tier >= 5 ? Data.fireExplosion.burnStacksTier5 : Data.fireExplosion.burnStacks;

        // ---- 불길 이동 궤적 (spawnFlameTrail, project_test.html:1995) ----
        public static float FlameTrailRadius(int tier) => Data.flameTrail.radius + tier * Data.flameTrail.radiusPerTier;
        public static float FlameTrailLife(int tier) => Data.flameTrail.life + tier * Data.flameTrail.lifePerTier + (tier >= 4 ? Data.flameTrail.lifeTier4 : 0f);
        public static float FlameTrailTickInterval => Data.flameTrail.tickInterval;
        public static float FlameTrailDamageMult(int tier) => Data.flameTrail.damage + tier * Data.flameTrail.damagePerTier;
        public static int FlameTrailBurnStacks(int tier) => tier >= 5 ? Data.flameTrail.burnStacksTier5 : Data.flameTrail.burnStacks;

        // ---- 불길 이동(X 스킬, mageFireTeleport, project_test.html:2132) ----
        public static float TeleportDistanceX => Data.teleport.distanceX;
        public static float TeleportDistanceY => Data.teleport.distanceY;
        public static float TeleportInvuln => Data.teleport.invuln;
        public static int TeleportTrailPoints(int tier) => tier >= 4 ? Data.teleport.trailPointsTier4 : Data.teleport.trailPoints;
        public static float TeleportTrailPower => Data.teleport.trailPower;

        // ---- 화염 돌진 피해(2026-12-02 사용자 "바닥 불길을 남기지 말고, 불을 뿜으며 돌진해 지나간 자리의 몬스터만 화염 피해" — 수치는 GPT와 정함) ----
        // 돌진 경로(몸 중심 선)를 따라 반경 DashHitRadius 캡슐 안의 적이 돌진 한 번에 한 번만 맞는다.
        // 5단계 3.9×atk — 예전 불길 장판 2~3개가 겹쳐 계속 서 있을 때 받던 최대치(약 4×atk)를 한 방으로 보전.
        public static float DashHitRadius => Data.dash.hitRadius;
        public static float DashDamageMult(int tier) => Data.dash.damage + Data.dash.damagePerTier * tier;
        public static int DashBurnStacks(int tier) => tier >= 5 ? Data.dash.burnStacksTier5 : Data.dash.burnStacks;
        public static float DashHitstop => Data.dash.hitstop;
        /// <summary>도착 X는 맵 좌우 끝에서 이만큼 안쪽까지 — 원본 `clamp(toX, 28, mapW - 28)`.</summary>
        public static float TeleportWallInset => Data.teleport.wallInset;
        /// <summary>불길 줄 높이 — 원본 `spawnFlameLine(p.x, p.y - 28, …, p.y - 28)`, 출발·도착 모두 발에서 0.28 위.</summary>
        public static float TeleportFlameLineHeight => Data.teleport.flameLineHeight;

        // ---- 중력 충돌(폭발 지점 판정, gravityImpactRadius/Damage, project_test.html:2017) ----
        public static float GravityImpactRadius(int tier, float chargeK) =>
            Data.gravityImpact.radius + tier * Data.gravityImpact.radiusPerTier + (tier >= 3 ? Data.gravityImpact.radiusTier3 : 0f) + chargeK * Data.gravityImpact.radiusPerCharge;
        public static float GravityImpactDamageMult(int tier, float chargeK) =>
            Data.gravityImpact.damage + tier * Data.gravityImpact.damagePerTier + chargeK * Data.gravityImpact.damagePerCharge;
        public static float GravityImpactKnockback => Data.gravityImpact.knockback; // 원본 kb:70(project_test.html:2036)

        // ---- 중력점 (spawnGravityWell, project_test.html:2044) ----
        public static int GravityWellLimit(int tier) =>
            tier >= 5 ? Data.gravityWell.limitTier5 : tier >= 3 ? Data.gravityWell.limitTier3 : Data.gravityWell.limit;
        public static int GravityStackGain(int tier, float chargeK) =>
            tier < 2 ? Data.gravityWell.stackGain
                      : (chargeK >= 0.99f ? Data.gravityWell.stackGainFull : chargeK >= 0.5f ? Data.gravityWell.stackGainHalf : Data.gravityWell.stackGain);
        public static float GravityWellMergeRadiusBase => Data.gravityWell.mergeRadius;
        public static float GravityWellMergeRadiusPerStack => Data.gravityWell.mergeRadiusPerStack;
        public static float GravityWellLife(int tier, float chargeK) =>
            Data.gravityWell.life + tier * Data.gravityWell.lifePerTier + (tier >= 4 ? Data.gravityWell.lifeTier4 : 0f) + chargeK * Data.gravityWell.lifePerCharge;
        public static float GravityWellRadius(int tier, int stack, float chargeK) =>
            Data.gravityWell.radius + tier * Data.gravityWell.radiusPerTier + stack * Data.gravityWell.radiusPerStack + chargeK * Data.gravityWell.radiusPerCharge;
        public static float GravityWellPull(int tier, int stack, float chargeK) =>
            Data.gravityWell.pull + tier * Data.gravityWell.pullPerTier + stack * Data.gravityWell.pullPerStack + chargeK * Data.gravityWell.pullPerCharge;
        public static float GravityGroundClearance => Data.gravityWell.groundClearance; // 원본 y = min(y, groundY-20px)

        // ---- 중력점 지속 효과(끌어당김·틱 피해, project_test.html:3806-3843) ----
        public static float GravityPullRangeExtra(int stack) => stack * Data.gravityWell.pullRangePerStack; // pullR = z.r + stack*18px
        public static float GravityDamageTickInterval(int stack) => stack >= 4 ? Data.gravityWell.tickIntervalStack4 : Data.gravityWell.tickInterval;
        public static float GravityTickDamageMult(int tier, int stack, float nearBonus) =>
            Data.gravityWell.tickDamage + tier * Data.gravityWell.tickDamagePerTier + stack * Data.gravityWell.tickDamagePerStack + nearBonus;

        // ---- 중력 취약 (gravityExpose → vulnT, project_test.html:3817-3819) ----
        /// <summary>노출 누적 속도. 원본 `dt * (1 + stack * 0.16)` — 중첩이 클수록 빨리 취약해진다.</summary>
        public static float GravityExposureRatePerStack => Data.vulnerable.exposureRatePerStack;
        /// <summary>이 누적치를 넘으면 취약이 걸린다. 원본 `gravityExpose >= 1.25`.</summary>
        public static float GravityVulnerableThreshold => Data.vulnerable.threshold;
        /// <summary>노출은 초당 이만큼 빠진다. 원본 `e.gravityExpose = Math.max(0, e.gravityExpose - dt * 0.35)`(:1727).</summary>
        public static float GravityExposureDecayPerSecond => Data.vulnerable.decayPerSecond;
        /// <summary>취약 지속시간. 원본 `Math.max(e.vulnT, 3.0)`.</summary>
        public static float VulnerableDuration => Data.vulnerable.duration;

        // ---- 대붕괴 (gravityCollapse, X 스킬, project_test.html:2081) ----
        public static float CollapseSearchHalfWidth => Data.collapse.searchHalfWidth;
        public static float CollapseSearchHalfHeight => Data.collapse.searchHalfHeight;
        public static float CollapseFallbackDistance => Data.collapse.fallbackDistance;
        public static float CollapseRadius(int tier, int stack) => Data.collapse.radius + tier * Data.collapse.radiusPerTier + stack * Data.collapse.radiusPerStack;
        public static float CollapseTightAvgDist(int stack) => Data.collapse.tightAvgDist + stack * Data.collapse.tightAvgDistPerStack;
        public static bool CollapseIsTight(int count, float avgDist, int stack) => count >= 3 && avgDist < CollapseTightAvgDist(stack);
        public static bool CollapseIsCritical(int tier, int count, bool tight, int stack) =>
            tier >= 2 && (count >= 5 || tight || (tier >= 5 && stack >= 3 && count >= 2));
        public static float CollapseMassBonus(int count, int stack, bool critical) =>
            Mathf.Max(0, count - 1) * Data.collapse.massPerEnemy + stack * Data.collapse.massPerStack + (critical ? Data.collapse.massCritical : 0f);
        public static float CollapseDamageMult(int tier, float massBonus, int burstIndex) =>
            (Data.collapse.damage + tier * Data.collapse.damagePerTier) * (1f + massBonus) * (burstIndex == 0 ? 1f : Data.collapse.laterBurstMult);
        public static float CollapseKnockback(bool critical) => critical ? Data.collapse.knockbackCritical : Data.collapse.knockback;
        public static float CollapseCriticalRingMult(int tier) => tier >= 5 ? Data.collapse.criticalRingMultTier5 : Data.collapse.criticalRingMult;
        public static float CollapseCriticalRingDamageMult => Data.collapse.criticalRingDamage;
        public static float CollapseCriticalRingKnockback => Data.collapse.criticalRingKnockback;

        // ---- X 스킬 쿨다운 (tryMageSkill, project_test.html:2177) ----
        public static float UltBaseCooldown => Data.ult.baseCooldown; // 원본 CONFIG.ult.cd
        public static float UltCooldown(MageBranch branch, int tier) =>
            UltBaseCooldown * (branch == MageBranch.Explosion ? Data.ult.explosionShare : GravityUltCooldownShare) * (tier >= 4 ? Data.ult.tier4Mult : 1f);

        /// <summary>
        /// 중력 X(붕괴) 쿨타임 비율 — 원본 0.28(8.4초, 4층부터 5.7초). 2026-11-19 사용자 "X 스킬 쿨타임 더 줄여줘"로 0.18
        /// (5.4초, 4층부터 3.7초, 역행의 시계핵 각성이면 2.0초). 의도적 편차. 값은 <see cref="MageSpecData.UltNumbers.gravityShare"/>.
        /// </summary>
        public static float GravityUltCooldownShare => Data.ult.gravityShare;
    }
}
