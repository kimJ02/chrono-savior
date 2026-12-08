using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Characters
{
    // 갈래 enum(`GunnerBranch`)은 세이브에 들어가야 해서 Core(`PlayerProfile.cs`)에 있다.

    /// <summary>
    /// 메카닉 스킬트리(전문화) 수치 전부 — 원본 `SPEC.gunner`(project_test.html:915-932)의 두 갈래 5티어와,
    /// 그 갈래들이 실제로 바꾸는 `gunnerFire`(:2188)·`updateGunnerBeam`(:2224)·`placeGunnerTurret`(:2349)·
    /// `summonLaserDrone`(:2363)·`tryGunnerSkill`(:2390)·설치기 장판(`updateZones` :3766)·
    /// 스택(`gunnerStackMax` :1321, `addGunnerStack` :1411) 공식을 그대로 옮겼다.
    /// 거리·속도 상수는 전부 100px=1유닛 축척(÷100)했다.
    ///
    /// ⚠️ **원본 SPEC의 설명문(ds)과 실제 코드가 다른 곳은 코드를 따랐다**(원본 게임이 실제로 그렇게 동작하므로):
    /// - 설치기 1층도 최대 3개·링크·내부 장판이 전부 된다(`gunnerTurretMax`가 1층부터 3) — 설명문은 "2층부터".
    /// - 충전 스택은 1층부터 드론 지속시간으로 바뀐다(`consumeGunnerStacks`가 티어 조건 없음) — 설명문은 "2층".
    ///
    /// 여기 있는 건 전부 순수 함수(상태 없음)다 — 실제 판정·피해는 <see cref="GunnerAttack"/>·
    /// <see cref="GunnerLaserBeam"/>·<see cref="GunnerDrone"/>·<see cref="GunnerTurret"/>·<see cref="GunnerField"/>에 있다.
    ///
    /// **숫자는 데이터 에셋(<see cref="GunnerSpecData"/>)에서 읽는다**(2026-12-08 SO 전환). 여기 남은 건 공식의 모양과
    /// 층 문턱, 그림에서 잰 총구 위치, 곡선 판정 분할 수뿐 — 세기를 바꾸려면 `Assets/Resources/Weapons/Weapon_Gunner.asset`.
    /// </summary>
    public static class GunnerSpecConfig
    {
        static GunnerSpecData data;

        /// <summary>
        /// 지금 쓰는 수치 — 처음 읽을 때 `Resources/Weapons/Weapon_Gunner`에서 불러온다. 에셋이 없으면 경고 한 번 +
        /// 코드 기본값(= 원본 수치). 테스트는 복제본을 넣었다가 <c>null</c>로 되돌린다(다음에 다시 불러옴).
        /// </summary>
        public static GunnerSpecData Data
        {
            get
            {
                if (data == null)
                {
                    data = Resources.Load<GunnerSpecData>(GunnerSpecData.ResourcePath);
                    if (data == null)
                    {
                        Debug.LogWarning($"[GunnerSpecConfig] Resources/{GunnerSpecData.ResourcePath} 없음 — 코드 기본값으로 돈다(메뉴 ChronoSavior/무기 수치/에셋 만들기).");
                        data = ScriptableObject.CreateInstance<GunnerSpecData>();
                    }
                }
                return data;
            }
            set => data = value;
        }

        /// <summary>원본 `curTier('gunner', branch)` — 그 갈래를 고른 상태일 때만 티어가 잡힌다.</summary>
        public static int LaserTier(GunnerBranch branch, int tier) => branch == GunnerBranch.Laser ? tier : 0;
        public static int InstallerTier(GunnerBranch branch, int tier) => branch == GunnerBranch.Installer ? tier : 0;

        // ---- Z 총알 (gunnerFire, project_test.html:2188) — laserTier = 레이저 갈래 티어(아니면 0) ----
        /// <summary>원본 `(laserTier ? (laserTier >= 4 ? 0.18 : 0.22) : 0.24)` — 여기에 ÷statAs×cdMult가 붙는다.</summary>
        public static float BulletBaseCooldown(int laserTier) =>
            laserTier > 0 ? (laserTier >= 4 ? Data.bullet.cooldownLaserTier4 : Data.bullet.cooldownLaser) : Data.bullet.cooldown;
        public static float BulletDamageMult(int laserTier) => laserTier > 0 ? Data.bullet.damageLaser + laserTier * Data.bullet.damageLaserPerTier : Data.bullet.damage;
        public static int BulletPierce(int laserTier) =>
            laserTier > 0 ? Data.bullet.pierceLaser + laserTier / Mathf.Max(1, Data.bullet.pierceLaserTiersPerExtra) : Data.bullet.pierce;
        public static float BulletLife(int laserTier) => laserTier > 0 ? Data.bullet.lifeLaser : Data.bullet.life;
        public static float BulletSize(int laserTier) => laserTier > 0 ? Data.bullet.sizeLaser + laserTier * Data.bullet.sizeLaserPerTier : Data.bullet.size;
        public static bool BulletHoming(int laserTier) => laserTier >= 5;
        /// <summary>원본 `430 + laserTier*45` px ÷100.</summary>
        public static float BulletSeekRange(int laserTier) => laserTier >= 5 ? Data.bullet.seekRange + laserTier * Data.bullet.seekRangePerTier : 0f;
        public static float BulletTurnRate(int laserTier) => laserTier >= 5 ? Data.bullet.turnRate + laserTier * Data.bullet.turnRatePerTier : 0f;
        /// <summary>원본 `stackOnHit` 기본값 1(:2213) — 갈래가 없으면 <see cref="GunnerAttack.AddStack"/>가 무시한다.</summary>
        public static int BulletStackOnHit => Data.bullet.stackOnHit;

        // ---- 레이저 빔 (updateGunnerBeam, project_test.html:2224) — Z를 누르고 있는 동안 ----
        // ---- 총구 (총알·레이저 공통, 2026-11-24 사용자 "레이저랑 총알 둘 다 총구에서 안 나간다") ----
        // > **의도적 편차 — 총구 자리를 원본 숫자 대신 우리 그림의 총구에서 잰다.** 원본은 총알 (p.x+facing*30, p.y-38)
        // > (:2199), 빔 (p.x+facing*26, p.y-38)(:2224)인데, 원본 캐릭터보다 우리 그림이 훨씬 작아서(키 0.375유닛)
        // > 발에서 0.38 위는 머리 꼭대기 위였다. 메카닉 공격 그림(`Character_Gunner_Attack_01·05`, 70×48, 기준점
        // > (0.65, 0.667), 왼쪽을 봄)에서 총구 끝 = 왼쪽 첫 열 16px, 세로 24~32px(가운데 28.5) →
        // > 기준점에서 앞으로 45.5−16 = 29.5px, 기준점(위에서 16px)보다 28.5−16 = 12.5px 아래.
        // > 128px = 1유닛(캐릭터 배율 1 기준 — 실제로는 <see cref="GunnerAttack.MuzzlePosition"/>이 캐릭터 배율을 곱한다).
        // > 그림 기준점 = 캐릭터 오브젝트 자리라 발이 아니라 **기준점에서** 잰다(그림을 키워도 총구가 그림을 따라가게).
        // > 지금 배율 1이면 발(기준점 − 0.25)에서 19.5px ≈ 0.15 위. 총알·빔이 같은 총구를 쓴다.
        public const float MuzzleForward = 29.5f / 128f;      // ≈ 0.23
        public const float MuzzleAbovePivot = -12.5f / 128f;  // ≈ −0.10 (기준점보다 아래)
        /// <summary>원본 `(tier >= 5 ? 520 : 360 + tier*40) * 0.8` px ÷100.</summary>
        public static float BeamRange(int tier) => (tier >= 5 ? Data.beam.rangeTier5 : Data.beam.range + tier * Data.beam.rangePerTier) * Data.beam.rangeMult;
        /// <summary>유도 탐지 거리 — 5층은 사거리의 1.5배(`seekR`).</summary>
        public static float BeamSeekRange(int tier) => tier >= 5 ? BeamRange(tier) * Data.beam.seekRangeMultTier5 : BeamRange(tier);
        /// <summary>유도 콘 반각(rad). 5층 0.6109(≈35°, 총 70°) · 4층 0.44 · 3층 0.26.</summary>
        public static float BeamConeHalfAngle(int tier) =>
            tier >= 5 ? Data.beam.coneHalfAngleTier5 : tier >= 4 ? Data.beam.coneHalfAngleTier4 : Data.beam.coneHalfAngle;
        public static bool BeamHoming(int tier) => tier >= 3;
        public static bool BeamCurved(int tier) => tier >= 5;
        /// <summary>원본 `aheadDist = clamp(len*0.45, 60, 260)` px ÷100.</summary>
        public static float BeamCurveAhead(float len) => Mathf.Clamp(len * Data.beam.curveAheadRatio, Data.beam.curveAheadMin, Data.beam.curveAheadMax);
        public static float BeamCurveOvershoot => Data.beam.curveOvershoot;  // 원본 overshoot 50
        public static float BeamCurveEaseRate => Data.beam.curveEaseRate;  // 원본 ease = min(1, dt*16)
        public const int BeamCurveSamples = 14;         // 원본 곡선 판정 분할 수
        /// <summary>콘 안에 적이 없을 때 빔이 짧아지는 비율(`range *= 0.55`).</summary>
        public static float BeamIdleRangeMult => Data.beam.idleRangeMult;
        public static float BeamIdleSwayFreq => Data.beam.idleSwayFreq;  // 원본 sin(state.time*4.5)
        public static float BeamIdleSwayAmp => Data.beam.idleSwayAmp;    // rad
        /// <summary>|dx| 가 이보다 크면 빔이 캐릭터 방향을 목표 쪽으로 돌린다(원본 `if (Math.abs(dx) > 0.15) p.facing = sign(dx)`).</summary>
        public static float BeamFacingTurnThreshold => Data.beam.facingTurnThreshold;
        /// <summary>원본 `width = 14 + tier*1.6 + (tier >= 5 ? 6 : 0)` px ÷100.</summary>
        public static float BeamWidth(int tier) => Data.beam.width + tier * Data.beam.widthPerTier + (tier >= 5 ? Data.beam.widthTier5 : 0f);
        /// <summary>판정 여유에 더하는 적 폭 비율(`width + e.w*0.35`).</summary>
        public static float BeamEnemyWidthFactor => Data.beam.enemyWidthFactor;
        /// <summary>원본 `(tier >= 5 ? 0.085 : tier >= 4 ? 0.105 : 0.13) / statAs()` — **cdMult는 안 곱한다**.</summary>
        public static float BeamBaseTick(int tier) => tier >= 5 ? Data.beam.tickTier5 : tier >= 4 ? Data.beam.tickTier4 : Data.beam.tick;
        public static float BeamDamageMult(int tier) => (Data.beam.damage + tier * Data.beam.damagePerTier) * (tier >= 5 ? Data.beam.damageTier5Mult : 1f);

        // ---- 충전 스택 / 부품 (gunnerStackMax :1321, addGunnerStack :1411) ----
        /// <summary>
        /// 원본 `gunnerStackMax()` — 설치기 갈래면 동시 설치 한도(=부품 최대치), 아니면 `6 + tier*3 + (tier >= 4 ? 4 : 0)`.
        /// (갈래가 없으면 tier=0 → 6이지만, 그 상태에선 스택이 아예 안 쌓인다.)
        /// </summary>
        public static int StackMax(GunnerBranch branch, int tier)
        {
            int t = branch != GunnerBranch.None ? tier : 0;
            if (branch == GunnerBranch.Installer) return TurretMax(t);
            return Data.stack.max + t * Data.stack.maxPerTier + (t >= 4 ? Data.stack.maxTier4 : 0);
        }
        /// <summary>설치기 갈래: 공격 적중 10회마다 부품 1개(`gunnerPartHits >= 10`).</summary>
        public static int PartHitsPerPart => Data.stack.partHitsPerPart;

        // ---- X 스킬 쿨다운 (tryGunnerSkill, project_test.html:2390) ----
        /// <summary>원본 `CONFIG.ult.cd`(:686) — 마법사(`MageSpecConfig.UltBaseCooldown`)와 같은 30초 기준값.</summary>
        public static float UltBaseCooldown => Data.ult.baseCooldown;
        /// <summary>레이저 드론: `CONFIG.ult.cd * 0.34 * (tier >= 4 ? 0.72 : 1)` — 여기에 cdMult가 붙는다.</summary>
        public static float DroneUltCooldown(int tier) => UltBaseCooldown * Data.ult.droneShare * (tier >= 4 ? Data.ult.droneTier4Mult : 1f);
        /// <summary>설치기: `0.55 - min(0.18, tier*0.03)` — 여기에 cdMult가 붙는다.</summary>
        public static float TurretUltCooldown(int tier) => Data.ult.turret - Mathf.Min(Data.ult.turretMaxReduction, tier * Data.ult.turretReductionPerTier);

        // ---- 레이저 드론 (summonLaserDrone :2363, updateZones laserDrone :3872) ----
        public static int DroneCount(int tier) => tier >= 5 ? Data.drone.countTier5 : Data.drone.count;
        /// <summary>원본 `4.0 + tier*0.45 + stackSpend*0.32 + (tier >= 4 ? 1.0 : 0)`.</summary>
        public static float DroneLife(int tier, int stackSpend) =>
            Data.drone.life + tier * Data.drone.lifePerTier + stackSpend * Data.drone.lifePerStack + (tier >= 4 ? Data.drone.lifeTier4 : 0f);
        public static float DroneFireInterval(int tier) => tier >= 4 ? Data.drone.fireIntervalTier4 : Data.drone.fireInterval;
        /// <summary>두 번째 드론은 사격 타이머를 0.12초 앞당겨 시작한다(`tickT: i*0.12`).</summary>
        public static float DroneFirePhaseStep => Data.drone.firePhaseStep;
        /// <summary>원본 `420 + tier*55` px ÷100.</summary>
        public static float DroneRange(int tier) => Data.drone.range + tier * Data.drone.rangePerTier;
        public static float DroneDamageMult(int tier) => Data.drone.damage + tier * Data.drone.damagePerTier;
        public static float DroneRescanInterval => Data.drone.rescanInterval; // 원본 scanT = 0.18
        // 소환 위치: x = p.x - facing*42 + side*28, y = p.y - 78 - i*10
        public static float DroneSpawnBack => Data.drone.spawnBack;
        public static float DroneSpawnSide => Data.drone.spawnSide;
        public static float DroneSpawnHeight => Data.drone.spawnHeight;
        public static float DroneSpawnHeightStep => Data.drone.spawnHeightStep;
        // 따라다니기: x = player.x - facing*56 + side*42, y = player.y - 86 + sin(time*5 + side)*9, lerp(dt*4.2)
        public static float DroneFollowBack => Data.drone.followBack;
        public static float DroneFollowSide => Data.drone.followSide;
        public static float DroneFollowHeight => Data.drone.followHeight;
        public static float DroneBobFreq => Data.drone.bobFreq;
        public static float DroneBobAmp => Data.drone.bobAmp;
        public static float DroneFollowRate => Data.drone.followRate;
        // 드론 탄 (updateZones laserDrone :3897)
        /// <summary>원본 `1240 + tier*95` px/s ÷100.</summary>
        public static float DroneBulletSpeed(int tier) => Data.drone.bulletSpeed + tier * Data.drone.bulletSpeedPerTier;
        public static float DroneBulletLife => Data.drone.bulletLife;
        /// <summary>
        /// 드론 탄 관통 — **1**(한 번 맞으면 사라진다). 2026-11-09 사용자 "드론 총알은 적한테 1번 맞으면 바로 사라져야지".
        /// 원본은 2(5층 3)였다(:3905 `pierceLeft: z.tier >= 5 ? 3 : 2`) — 의도적 편차(`docs/original-parity.md`).
        /// </summary>
        public static int DroneBulletPierce(int tier) => Data.drone.bulletPierce;
        public static float DroneBulletSize(int tier) => tier >= 5 ? Data.drone.bulletSizeTier5 : Data.drone.bulletSize;
        public static bool DroneBulletHoming(int tier) => tier >= 4;
        public static float DroneBulletTurnRate(int tier) => Data.drone.bulletTurnRate + tier * Data.drone.bulletTurnRatePerTier;

        // ---- 설치기 (placeGunnerTurret :2349, updateZones turret :3858) ----
        /// <summary>원본 `gunnerTurretMax()` — 1~3층 3개, 4층 4개, 5층 5개(0층 0).</summary>
        public static int TurretMax(int tier) =>
            tier <= 0 ? 0 : (tier >= 5 ? Data.turret.maxTier5 : tier >= 4 ? Data.turret.maxTier4 : Data.turret.max) + GunnerRelics.TurretBonus; // + 삼각 방전(2026-11-22)
        public static float TurretPlaceForward => Data.turret.placeForward; // 원본 x = p.x + facing*34
        public static float TurretEdgeMargin => Data.turret.edgeMargin;     // 원본 clamp(x, 36, mapW - 36)
        /// <summary>5층은 사실상 영구(원본 9999초).</summary>
        public static float TurretLife(int tier) =>
            tier >= 5 ? Data.turret.lifeTier5 : Data.turret.life + tier * Data.turret.lifePerTier + (tier >= 4 ? Data.turret.lifeTier4 : 0f);
        public static float TurretTick(int tier) => tier >= 5 ? Data.turret.tickTier5 : tier >= 3 ? Data.turret.tickTier3 : Data.turret.tick;
        /// <summary>원본 `118 + tier*18` px ÷100.</summary>
        public static float TurretRange(int tier) => Data.turret.range + tier * Data.turret.rangePerTier;
        public static float TurretDamageMult(int tier) => Data.turret.damage + tier * Data.turret.damagePerTier;
        /// <summary>설치기 피해 판정 중심 높이 — 원본 `z.y - 18`.</summary>
        public static float TurretCenterHeight => Data.turret.centerHeight;

        // ---- 설치기 링크 · 내부 장판 (mechanicLinkMax :1327, mechanicFieldPoints :1392, updateZones :3766) ----
        /// <summary>원본 `300 + tier*70 + (tier >= 4 ? 90 : 0) + (tier >= 5 ? 120 : 0)` px ÷100.</summary>
        public static float LinkMax(int tier) =>
            tier <= 0 ? 0f : Data.field.linkMax + tier * Data.field.linkMaxPerTier + (tier >= 4 ? Data.field.linkMaxTier4 : 0f) + (tier >= 5 ? Data.field.linkMaxTier5 : 0f);
        /// <summary>장판 꼭짓점 높이 — 원본 `z.y - 24`.</summary>
        public static float FieldPointHeight => Data.field.pointHeight;
        /// <summary>앞 세 꼭짓점의 삼각형 넓이가 이보다 작으면(거의 일직선) 가운데 점을 들어 올린다. 원본 800px² ÷10000.</summary>
        public static float FieldFlatTriangleArea => Data.field.flatTriangleArea;
        /// <summary>들어 올리는 높이 — 원본 `min(pts[0].y, pts[2].y) - 120`.</summary>
        public static float FieldLiftHeight => Data.field.liftHeight;
        public static float FieldTick(int tier) => (tier >= 5 ? Data.field.tickTier5 : Data.field.tick) * GunnerRelics.FieldTickMult; // × 세트 5 과부하(2026-11-22)
        /// <summary>링크 판정 폭 — 원본 `30 + tier*3` px ÷100에 적 폭 × 0.25를 더한다.</summary>
        public static float LinkHitWidth(int tier) => Data.field.linkHitWidth + tier * Data.field.linkHitWidthPerTier;
        public static float LinkEnemyWidthFactor => Data.field.linkEnemyWidthFactor;
        /// <summary>
        /// 설치 순간 전력 인입 광선 피해(2026-11-24 사용자 D안 + "광선이 공격처럼 보이면 공격으로") = 링크 위 장판 한 틱의 2배.
        /// > **의도적 편차 — 원본엔 설치 순간 피해가 없다**(사용자 요청). 1층 0.70 · 3층 0.90 · 5층 1.10배.
        /// </summary>
        public static float PowerSurgeDamageMult(int tier) => Data.field.powerSurgeMult * FieldDamageMult(tier, true, false);
        /// <summary>원본 `0.22 + tier*0.05 + (링크 위 0.08) + (내부 0.06)`.</summary>
        public static float FieldDamageMult(int tier, bool onLink, bool insideField) =>
            Data.field.damage + tier * Data.field.damagePerTier + (onLink ? Data.field.damageOnLink : 0f) + (insideField ? Data.field.damageInside : 0f);
    }
}
