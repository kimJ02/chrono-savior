using System;
using UnityEngine;

namespace ChronoSavior.Combat
{
    /// <summary>
    /// 마법사 스킬트리 **수치**(2026-12-08 SO 전환, 사용자 "무기 수치부터"). 공식(어느 층에서 무엇이 더해지나)은
    /// <see cref="MageSpecConfig"/>에 그대로 있고, 이 에셋은 그 공식에 들어가는 숫자만 갖는다 — CLAUDE.md "SO는 수치만".
    ///
    /// - 필드 기본값 = 원본 `SPEC.bow`·`bowFire`… 수치(÷100 축척 끝난 값). 에셋이 없으면 이 기본값으로 돈다.
    /// - **층 문턱(3·4·5층부터 무엇이 바뀌나)과 차지 문턱(0.5·0.99)은 공식 쪽에 남겼다** — 스킬트리 구조라서
    ///   숫자를 바꾸면 로비 전문화 설명과 어긋난다. 여기 있는 건 크기·피해·시간 같은 '세기'뿐.
    /// - 에셋: `Assets/Resources/Weapons/Weapon_Mage.asset`(메뉴 `ChronoSavior/무기 수치/에셋 만들기`).
    ///   정적 공식이 씬 없이(로비·테스트) 읽어야 해서 `Resources`에 둔다(<see cref="MageSpecConfig.Data"/>).
    /// - 이름 끝 `PerTier`=층당, `Tier4`/`Tier5`=그 층부터 더하는 값, `PerCharge`=차지 비율(0~1)당, `PerStack`=중첩당.
    /// </summary>
    [CreateAssetMenu(menuName = "ChronoSavior/Weapon/Mage Spec Data", fileName = "Weapon_Mage")]
    public class MageSpecData : ScriptableObject
    {
        public const string ResourcePath = "Weapons/Weapon_Mage";

        [Serializable]
        public class BowNumbers
        {
            [Tooltip("두 갈래 중 하나라도 4층 이상이면 Z 쿨다운에 곱한다(원본 cdBonus 0.78 = 22% 감소, :1941).")]
            public float tier4CooldownMult = 0.78f;
            [Tooltip("중력 갈래의 중력탄 피해 배율(차지 배율 대신, :1946).")]
            public float gravityOrbDamageMult = 0.18f;
            [Tooltip("층당 피해 +비율(:1946 tierBoost*0.12).")]
            public float damagePerTier = 0.12f;
            [Tooltip("폭발 4층부터 피해 +비율.")]
            public float fireTier4DamageBonus = 0.18f;
            [Tooltip("폭발 5층부터 관통 +수(:1947).")]
            public int fireTier5PierceBonus = 2;
            [Tooltip("차지 1당 크기 +배율(:1968).")]
            public float sizePerCharge = 0.9f;
            [Tooltip("폭발 5층부터 크기 +배율.")]
            public float fireTier5SizeBonus = 0.35f;
            [Tooltip("중력탄 수명(초) 기본(:1967).")]
            public float gravityOrbLife = 0.86f;
            [Tooltip("중력탄 수명 차지 1당 +초.")]
            public float gravityOrbLifePerCharge = 0.22f;
            [Tooltip("폭발 세기 — 차지 0.5 미만 / 0.5 이상 / 완충(:1973).")]
            public float explosionPowerLow = 0.26f, explosionPowerHalf = 0.42f, explosionPowerFull = 0.62f;
        }

        [Serializable]
        public class FireExplosionNumbers
        {
            [Tooltip("폭발 반경(유닛) = base + 층×perTier (+5층 bonus)(spawnFireExplosion :1978).")]
            public float radius = 0.96f, radiusPerTier = 0.15f, radiusTier5 = 0.40f;
            [Tooltip("폭발 피해 배율 = (base + 층×perTier) × 세기.")]
            public float damage = 0.95f, damagePerTier = 0.24f;
            [Tooltip("화상 중첩 — 4층까지 / 5층.")]
            public int burnStacks = 2, burnStacksTier5 = 4;
        }

        [Serializable]
        public class FlameTrailNumbers
        {
            [Tooltip("불길 반경(유닛)(spawnFlameTrail :1995).")]
            public float radius = 0.58f, radiusPerTier = 0.08f;
            [Tooltip("불길 수명(초) — 4층부터 +tier4.")]
            public float life = 1.6f, lifePerTier = 0.22f, lifeTier4 = 0.8f;
            [Tooltip("틱 간격(초).")]
            public float tickInterval = 0.32f;
            [Tooltip("틱 피해 배율.")]
            public float damage = 0.065f, damagePerTier = 0.018f;
            [Tooltip("화상 중첩 — 4층까지 / 5층.")]
            public int burnStacks = 1, burnStacksTier5 = 2;
        }

        [Serializable]
        public class TeleportNumbers
        {
            [Tooltip("불길 이동(X) 거리(유닛) — 가로/세로(mageFireTeleport :2132).")]
            public float distanceX = 3.3f, distanceY = 2.1f;
            [Tooltip("이동 뒤 무적(초).")]
            public float invuln = 0.22f;
            [Tooltip("궤적 불길 점 수 — 3층까지 / 4층부터.")]
            public int trailPoints = 4, trailPointsTier4 = 6;
            public float trailPower = 1.05f;
            [Tooltip("도착 X는 맵 좌우 끝에서 이만큼 안쪽까지(원본 clamp 28px).")]
            public float wallInset = 0.28f;
            [Tooltip("불길 줄 높이 — 발에서 위로(원본 p.y-28).")]
            public float flameLineHeight = 0.28f;
        }

        [Serializable]
        public class DashNumbers
        {
            [Tooltip("화염 돌진 판정 캡슐 반경(2026-12-02 사용자·GPT 수치).")]
            public float hitRadius = 0.65f;
            [Tooltip("돌진 피해 배율 = base + 층×perTier.")]
            public float damage = 0.30f, damagePerTier = 0.72f;
            [Tooltip("화상 중첩 — 4층까지 / 5층.")]
            public int burnStacks = 1, burnStacksTier5 = 2;
            public float hitstop = 0.04f;
        }

        [Serializable]
        public class GravityImpactNumbers
        {
            [Tooltip("중력탄 터지는 반경 = base + 층×perTier (+3층 bonus) + 차지×perCharge(:2017).")]
            public float radius = 0.86f, radiusPerTier = 0.10f, radiusTier3 = 0.18f, radiusPerCharge = 0.34f;
            [Tooltip("피해 배율 = base + 층×perTier + 차지×perCharge.")]
            public float damage = 0.32f, damagePerTier = 0.055f, damagePerCharge = 0.18f;
            [Tooltip("넉백(원본 kb:70 :2036).")]
            public float knockback = 0.70f;
        }

        [Serializable]
        public class GravityWellNumbers
        {
            [Tooltip("동시 중력점 수 — 2층까지 / 3·4층 / 5층(spawnGravityWell :2044).")]
            public int limit = 1, limitTier3 = 3, limitTier5 = 5;
            [Tooltip("중첩 증가 — 1층 또는 차지 0.5 미만 / 0.5 이상 / 완충(2층부터).")]
            public int stackGain = 1, stackGainHalf = 2, stackGainFull = 3;
            [Tooltip("합쳐지는 거리 = base + 중첩×perStack.")]
            public float mergeRadius = 0.86f, mergeRadiusPerStack = 0.12f;
            [Tooltip("수명(초) — 4층부터 +tier4.")]
            public float life = 2.0f, lifePerTier = 0.18f, lifeTier4 = 0.7f, lifePerCharge = 0.4f;
            [Tooltip("반경(유닛).")]
            public float radius = 1.18f, radiusPerTier = 0.14f, radiusPerStack = 0.22f, radiusPerCharge = 0.28f;
            [Tooltip("끌어당기는 힘.")]
            public float pull = 2.10f, pullPerTier = 0.45f, pullPerStack = 0.80f, pullPerCharge = 0.90f;
            [Tooltip("땅에서 이만큼 위에 만든다(원본 groundY-20px).")]
            public float groundClearance = 0.20f;
            [Tooltip("끌어당김 범위 추가 = 중첩×이 값(원본 stack*18px).")]
            public float pullRangePerStack = 0.18f;
            [Tooltip("틱 간격(초) — 중첩 3까지 / 4 이상(:3806).")]
            public float tickInterval = 0.34f, tickIntervalStack4 = 0.28f;
            [Tooltip("틱 피해 배율 = base + 층×perTier + 중첩×perStack + 가까이 보너스.")]
            public float tickDamage = 0.045f, tickDamagePerTier = 0.012f, tickDamagePerStack = 0.012f;
        }

        [Serializable]
        public class VulnerableNumbers
        {
            [Tooltip("노출 누적 속도 — dt × (1 + 중첩×이 값)(:3817).")]
            public float exposureRatePerStack = 0.16f;
            [Tooltip("이 누적치를 넘으면 취약.")]
            public float threshold = 1.25f;
            [Tooltip("노출이 초당 빠지는 양(:1727).")]
            public float decayPerSecond = 0.35f;
            [Tooltip("취약 지속(초).")]
            public float duration = 3.0f;
        }

        [Serializable]
        public class CollapseNumbers
        {
            [Tooltip("대붕괴 대상 찾는 범위(반폭·반높이)와 못 찾았을 때 앞으로 거리(gravityCollapse :2081).")]
            public float searchHalfWidth = 7.6f, searchHalfHeight = 4.2f, fallbackDistance = 1.2f;
            [Tooltip("폭발 반경 = base + 층×perTier + 중첩×perStack.")]
            public float radius = 1.50f, radiusPerTier = 0.22f, radiusPerStack = 0.18f;
            [Tooltip("'뭉쳤다' 판정 평균 거리 = base + 중첩×perStack.")]
            public float tightAvgDist = 0.86f, tightAvgDistPerStack = 0.10f;
            [Tooltip("덩어리 보너스 = (마릿수-1)×perEnemy + 중첩×perStack (+치명이면 critical).")]
            public float massPerEnemy = 0.18f, massPerStack = 0.22f, massCritical = 0.75f;
            [Tooltip("피해 배율 = (base + 층×perTier) × (1+덩어리) × (두 번째부터 laterBurst).")]
            public float damage = 0.78f, damagePerTier = 0.16f, laterBurstMult = 0.72f;
            [Tooltip("넉백 — 보통 / 치명.")]
            public float knockback = 1.70f, knockbackCritical = 2.80f;
            [Tooltip("치명 바깥 고리 크기 배율 — 4층까지 / 5층.")]
            public float criticalRingMult = 1.18f, criticalRingMultTier5 = 1.38f;
            public float criticalRingDamage = 0.58f, criticalRingKnockback = 2.40f;
        }

        [Serializable]
        public class UltNumbers
        {
            [Tooltip("X 쿨다운 기준(초) — 원본 CONFIG.ult.cd.")]
            public float baseCooldown = 30f;
            [Tooltip("폭발 갈래 비율(:2177).")]
            public float explosionShare = 0.34f;
            [Tooltip("중력 갈래 비율 — 원본 0.28, 2026-11-19 사용자 \"X 쿨타임 더 줄여\"로 0.18(의도적 편차).")]
            public float gravityShare = 0.18f;
            [Tooltip("4층부터 곱한다.")]
            public float tier4Mult = 0.68f;
        }

        public BowNumbers bow = new BowNumbers();
        public FireExplosionNumbers fireExplosion = new FireExplosionNumbers();
        public FlameTrailNumbers flameTrail = new FlameTrailNumbers();
        public TeleportNumbers teleport = new TeleportNumbers();
        public DashNumbers dash = new DashNumbers();
        public GravityImpactNumbers gravityImpact = new GravityImpactNumbers();
        public GravityWellNumbers gravityWell = new GravityWellNumbers();
        public VulnerableNumbers vulnerable = new VulnerableNumbers();
        public CollapseNumbers collapse = new CollapseNumbers();
        public UltNumbers ult = new UltNumbers();
    }
}
