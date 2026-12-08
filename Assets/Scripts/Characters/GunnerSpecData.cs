using System;
using UnityEngine;

namespace ChronoSavior.Characters
{
    /// <summary>
    /// 메카닉 스킬트리 **수치**(2026-12-08 SO 전환, 사용자 "무기 수치부터"). 공식은 <see cref="GunnerSpecConfig"/>에
    /// 그대로 있고 이 에셋은 숫자만 갖는다 — CLAUDE.md "SO는 수치만". 마법사 쪽(<c>Combat.MageSpecData</c>)과 같은 규칙:
    ///
    /// - 필드 기본값 = 원본 `SPEC.gunner`·`gunnerFire`… 수치(px는 ÷100 끝난 유닛). 에셋이 없으면 이 기본값으로 돈다.
    /// - **층 문턱(3·4·5층부터)은 공식 쪽에 남겼다** — 스킬트리 구조라 로비 전문화 설명과 같이 움직여야 한다.
    /// - 총구 위치(`MuzzleForward`·`MuzzleAbovePivot`)는 그림에서 잰 값이라 여기 없다(그림을 바꾸면 같이 바뀌어야 함).
    /// - 에셋: `Assets/Resources/Weapons/Weapon_Gunner.asset`(메뉴 `ChronoSavior/무기 수치/에셋 만들기`).
    /// - 이름 끝 `PerTier`=층당, `Tier4`/`Tier5`=그 층부터 쓰는 값, `Laser`=레이저 갈래일 때.
    /// </summary>
    [CreateAssetMenu(menuName = "ChronoSavior/Weapon/Gunner Spec Data", fileName = "Weapon_Gunner")]
    public class GunnerSpecData : ScriptableObject
    {
        public const string ResourcePath = "Weapons/Weapon_Gunner";

        [Serializable]
        public class BulletNumbers
        {
            [Tooltip("Z 총알 기본 쿨다운(초) — 갈래 없음 / 레이저 1~3층 / 레이저 4층부터(gunnerFire :2188). 여기에 ÷공속×쿨감.")]
            public float cooldown = 0.24f, cooldownLaser = 0.22f, cooldownLaserTier4 = 0.18f;
            [Tooltip("피해 배율 — 갈래 없음 / 레이저 = base + 층×perTier.")]
            public float damage = 0.82f, damageLaser = 0.66f, damageLaserPerTier = 0.08f;
            [Tooltip("관통 — 갈래 없음 / 레이저 = base + 층÷tiersPerPierce.")]
            public int pierce = 1, pierceLaser = 2, pierceLaserTiersPerExtra = 2;
            [Tooltip("수명(초) — 갈래 없음 / 레이저.")]
            public float life = 0.62f, lifeLaser = 0.7f;
            [Tooltip("크기 배율 — 갈래 없음 / 레이저 = base + 층×perTier.")]
            public float size = 1f, sizeLaser = 1.18f, sizeLaserPerTier = 0.05f;
            [Tooltip("5층 유도 탐지 거리(유닛) = base + 층×perTier(원본 430+45t px).")]
            public float seekRange = 4.30f, seekRangePerTier = 0.45f;
            [Tooltip("5층 유도 회전 속도 = base + 층×perTier.")]
            public float turnRate = 9f, turnRatePerTier = 1.4f;
            [Tooltip("적중당 충전 스택(:2213).")]
            public int stackOnHit = 1;
        }

        [Serializable]
        public class BeamNumbers
        {
            [Tooltip("레이저 사거리(유닛) = (1~4층 base + 층×perTier, 5층 tier5) × mult (원본 (360+40t | 520)×0.8 px, :2224).")]
            public float range = 3.60f, rangePerTier = 0.40f, rangeTier5 = 5.20f, rangeMult = 0.8f;
            [Tooltip("5층 유도 탐지 = 사거리 × 이 값.")]
            public float seekRangeMultTier5 = 1.5f;
            [Tooltip("유도 콘 반각(rad) — 3층 / 4층 / 5층.")]
            public float coneHalfAngle = 0.26f, coneHalfAngleTier4 = 0.44f, coneHalfAngleTier5 = 0.6109f;
            [Tooltip("5층 곡선 — 앞쪽 거리 = clamp(길이×ratio, min, max)(원본 60~260px).")]
            public float curveAheadRatio = 0.45f, curveAheadMin = 0.60f, curveAheadMax = 2.60f;
            public float curveOvershoot = 0.50f;
            [Tooltip("곡선이 따라가는 빠르기(원본 min(1, dt*16)).")]
            public float curveEaseRate = 16f;
            [Tooltip("콘 안에 적이 없을 때 사거리 × 이 값.")]
            public float idleRangeMult = 0.55f;
            [Tooltip("적이 없을 때 흔들림 — 빠르기·크기(rad).")]
            public float idleSwayFreq = 4.5f, idleSwayAmp = 0.06f;
            [Tooltip("|dx|가 이보다 크면 캐릭터가 목표 쪽으로 돈다.")]
            public float facingTurnThreshold = 0.15f;
            [Tooltip("빔 폭(유닛) = base + 층×perTier (+5층 tier5)(원본 14+1.6t(+6) px).")]
            public float width = 0.14f, widthPerTier = 0.016f, widthTier5 = 0.06f;
            [Tooltip("판정 여유에 더하는 적 폭 비율.")]
            public float enemyWidthFactor = 0.35f;
            [Tooltip("틱 간격(초) — 1~3층 / 4층 / 5층. 여기에 ÷공속(쿨감은 안 곱한다).")]
            public float tick = 0.13f, tickTier4 = 0.105f, tickTier5 = 0.085f;
            [Tooltip("틱 피해 배율 = (base + 층×perTier) × (5층 tier5Mult).")]
            public float damage = 0.16f, damagePerTier = 0.028f, damageTier5Mult = 1.18f;
        }

        [Serializable]
        public class StackNumbers
        {
            [Tooltip("레이저 갈래 충전 스택 최대 = base + 층×perTier (+4층 tier4)(gunnerStackMax :1321). 설치기는 설치 한도.")]
            public int max = 6, maxPerTier = 3, maxTier4 = 4;
            [Tooltip("설치기: 공격 적중 이 횟수마다 부품 1개.")]
            public int partHitsPerPart = 10;
        }

        [Serializable]
        public class UltNumbers
        {
            [Tooltip("X 쿨다운 기준(초) — 원본 CONFIG.ult.cd(:686).")]
            public float baseCooldown = 30f;
            [Tooltip("레이저 드론 = 기준 × share (× 4층부터 tier4Mult)(tryGunnerSkill :2390).")]
            public float droneShare = 0.34f, droneTier4Mult = 0.72f;
            [Tooltip("설치기 = turret − min(maxReduction, 층×reductionPerTier).")]
            public float turret = 0.55f, turretReductionPerTier = 0.03f, turretMaxReduction = 0.18f;
        }

        [Serializable]
        public class DroneNumbers
        {
            [Tooltip("드론 수 — 4층까지 / 5층.")]
            public int count = 1, countTier5 = 2;
            [Tooltip("수명(초) = base + 층×perTier + 쓴 스택×perStack (+4층 tier4)(summonLaserDrone :2363).")]
            public float life = 4.0f, lifePerTier = 0.45f, lifePerStack = 0.32f, lifeTier4 = 1.0f;
            [Tooltip("사격 간격(초) — 3층까지 / 4층부터.")]
            public float fireInterval = 0.42f, fireIntervalTier4 = 0.32f;
            [Tooltip("두 번째 드론 사격 타이머를 앞당기는 시간.")]
            public float firePhaseStep = 0.12f;
            [Tooltip("사거리(유닛) = base + 층×perTier(원본 420+55t px).")]
            public float range = 4.20f, rangePerTier = 0.55f;
            [Tooltip("피해 배율 = base + 층×perTier.")]
            public float damage = 0.7f, damagePerTier = 0.13f;
            public float rescanInterval = 0.18f;
            [Tooltip("소환 위치 — 뒤·옆·높이·드론마다 높이 차(원본 42·28·78·10 px).")]
            public float spawnBack = 0.42f, spawnSide = 0.28f, spawnHeight = 0.78f, spawnHeightStep = 0.10f;
            [Tooltip("따라다니기 — 뒤·옆·높이(원본 56·42·86 px), 출렁임 빠르기·크기, 따라가는 빠르기.")]
            public float followBack = 0.56f, followSide = 0.42f, followHeight = 0.86f, bobFreq = 5f, bobAmp = 0.09f, followRate = 4.2f;
            [Tooltip("드론 탄 속도 = base + 층×perTier(원본 1240+95t px/s, :3897).")]
            public float bulletSpeed = 12.4f, bulletSpeedPerTier = 0.95f;
            public float bulletLife = 0.62f;
            [Tooltip("드론 탄 관통 — 1(한 번 맞으면 사라짐). 원본 2(5층 3) → 2026-11-09 사용자 지시(의도적 편차).")]
            public int bulletPierce = 1;
            [Tooltip("드론 탄 크기 — 4층까지 / 5층.")]
            public float bulletSize = 1.12f, bulletSizeTier5 = 1.45f;
            [Tooltip("4층 유도 회전 = base + 층×perTier.")]
            public float bulletTurnRate = 11f, bulletTurnRatePerTier = 1f;
        }

        [Serializable]
        public class TurretNumbers
        {
            [Tooltip("동시 설치 한도 — 1~3층 / 4층 / 5층(gunnerTurretMax). 유물 보너스는 따로 더한다.")]
            public int max = 3, maxTier4 = 4, maxTier5 = 5;
            [Tooltip("앞으로 놓는 거리 / 맵 끝 여백(원본 34·36 px).")]
            public float placeForward = 0.34f, edgeMargin = 0.36f;
            [Tooltip("수명(초) = base + 층×perTier (+4층 tier4). 5층은 tier5(사실상 영구).")]
            public float life = 5.4f, lifePerTier = 0.65f, lifeTier4 = 2.4f, lifeTier5 = 9999f;
            [Tooltip("틱 간격(초) — 1·2층 / 3·4층 / 5층.")]
            public float tick = 0.48f, tickTier3 = 0.38f, tickTier5 = 0.28f;
            [Tooltip("범위(유닛) = base + 층×perTier(원본 118+18t px).")]
            public float range = 1.18f, rangePerTier = 0.18f;
            [Tooltip("피해 배율 = base + 층×perTier.")]
            public float damage = 0.25f, damagePerTier = 0.07f;
            [Tooltip("피해 판정 중심 높이(원본 z.y-18).")]
            public float centerHeight = 0.18f;
        }

        [Serializable]
        public class FieldNumbers
        {
            [Tooltip("설치기 링크 최대 거리(유닛) = base + 층×perTier (+4층 tier4) (+5층 tier5)(원본 300+70t+90+120 px).")]
            public float linkMax = 3.0f, linkMaxPerTier = 0.7f, linkMaxTier4 = 0.9f, linkMaxTier5 = 1.2f;
            [Tooltip("장판 꼭짓점 높이(원본 z.y-24).")]
            public float pointHeight = 0.24f;
            [Tooltip("앞 세 꼭짓점 넓이가 이보다 작으면(거의 일직선) 가운데 점을 lift만큼 들어 올린다.")]
            public float flatTriangleArea = 0.08f, liftHeight = 1.20f;
            [Tooltip("장판 틱(초) — 4층까지 / 5층. 유물 과부하 배율은 따로 곱한다.")]
            public float tick = 0.38f, tickTier5 = 0.28f;
            [Tooltip("링크 판정 폭 = base + 층×perTier(원본 30+3t px), 여기에 적 폭×enemyWidthFactor.")]
            public float linkHitWidth = 0.30f, linkHitWidthPerTier = 0.03f, linkEnemyWidthFactor = 0.25f;
            [Tooltip("장판 피해 배율 = base + 층×perTier (+링크 위 onLink) (+내부 inside).")]
            public float damage = 0.22f, damagePerTier = 0.05f, damageOnLink = 0.08f, damageInside = 0.06f;
            [Tooltip("설치 순간 전력 인입 광선 = 링크 위 장판 한 틱 × 이 값(2026-11-24 사용자 D안, 의도적 편차 — 원본엔 없음).")]
            public float powerSurgeMult = 2f;
        }

        public BulletNumbers bullet = new BulletNumbers();
        public BeamNumbers beam = new BeamNumbers();
        public StackNumbers stack = new StackNumbers();
        public UltNumbers ult = new UltNumbers();
        public DroneNumbers drone = new DroneNumbers();
        public TurretNumbers turret = new TurretNumbers();
        public FieldNumbers field = new FieldNumbers();
    }
}
