using System;
using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Core;
using ChronoSavior.Combat;
using ChronoSavior.Characters;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 무기 수치 SO 전환(2026-12-08, 사용자 "무기 수치부터") — 숫자를 `MageSpecData`·`GunnerSpecData` 에셋으로 옮겨도
/// **공식 결과가 하나도 안 바뀌었는지**를 본다. 아래 `Old*`는 전환 직전 `MageSpecConfig`·`GunnerSpecConfig`의 공식을
/// 숫자째로 옮겨 둔 것(바꾸지 말 것 — 전환 검증용 기준). 데이터의 **코드 기본값**과 비교하므로 에셋을 튜닝해도 이 테스트는 그대로 통과한다.
/// </summary>
public class WeaponSpecDataTests
{
    const float Eps = 1e-5f;
    static readonly float[] Charges = { 0f, 0.3f, 0.5f, 0.75f, 0.99f, 1f };

    [SetUp]
    public void UseCodeDefaults()
    {
        MageSpecConfig.Data = ScriptableObject.CreateInstance<MageSpecData>();
        GunnerSpecConfig.Data = ScriptableObject.CreateInstance<GunnerSpecData>();
    }

    [TearDown]
    public void Restore()
    {
        MageSpecConfig.Data = null; // 다음에 읽을 때 에셋을 다시 불러온다
        GunnerSpecConfig.Data = null;
    }

    static void Eq(float expected, float actual, string what) => Assert.AreEqual(expected, actual, Eps, what);

    [Test]
    public void Mage_CodeDefaults_GiveTheSameNumbersAsBeforeTheConversion()
    {
        foreach (MageBranch br in Enum.GetValues(typeof(MageBranch)))
            for (int t = 0; t <= 5; t++)
            {
                string at = $"{br} {t}층";
                Eq(Old.Mage.BowCooldownBonus(br, t), MageSpecConfig.BowCooldownBonus(br, t), "쿨감 " + at);
                foreach (float k in Charges)
                {
                    Eq(Old.Mage.BowDamage(br, t, k, 1.6f, 9f), MageSpecConfig.BowDamage(br, t, k, 1.6f, 9f), $"피해 {at} 차지{k}");
                    Assert.AreEqual(Old.Mage.BowPierce(br, t, k, 2, 4), MageSpecConfig.BowPierce(br, t, k, 2, 4), $"관통 {at} 차지{k}");
                    Eq(Old.Mage.BowSize(br, t, k), MageSpecConfig.BowSize(br, t, k), $"크기 {at} 차지{k}");
                    Eq(Old.Mage.BowLife(br, t, k, 8.8f, 10.8f), MageSpecConfig.BowLife(br, t, k, 8.8f, 10.8f), $"수명 {at} 차지{k}");
                }
                Eq(Old.Mage.UltCooldown(br, t), MageSpecConfig.UltCooldown(br, t), "X 쿨 " + at);
            }

        foreach (float k in Charges) Eq(Old.Mage.BowExplosionPower(k), MageSpecConfig.BowExplosionPower(k), "폭발 세기 " + k);

        for (int t = 0; t <= 5; t++)
        {
            Eq(Old.Mage.FireExplosionRadius(t), MageSpecConfig.FireExplosionRadius(t), "폭발 반경 " + t);
            Eq(Old.Mage.FireExplosionDamageMult(t, 0.42f), MageSpecConfig.FireExplosionDamageMult(t, 0.42f), "폭발 피해 " + t);
            Assert.AreEqual(Old.Mage.FireExplosionBurnStacks(t), MageSpecConfig.FireExplosionBurnStacks(t), "폭발 화상 " + t);
            Eq(Old.Mage.FlameTrailRadius(t), MageSpecConfig.FlameTrailRadius(t), "불길 반경 " + t);
            Eq(Old.Mage.FlameTrailLife(t), MageSpecConfig.FlameTrailLife(t), "불길 수명 " + t);
            Eq(Old.Mage.FlameTrailDamageMult(t), MageSpecConfig.FlameTrailDamageMult(t), "불길 피해 " + t);
            Assert.AreEqual(Old.Mage.FlameTrailBurnStacks(t), MageSpecConfig.FlameTrailBurnStacks(t), "불길 화상 " + t);
            Assert.AreEqual(Old.Mage.TeleportTrailPoints(t), MageSpecConfig.TeleportTrailPoints(t), "궤적 점 " + t);
            Eq(Old.Mage.DashDamageMult(t), MageSpecConfig.DashDamageMult(t), "돌진 피해 " + t);
            Assert.AreEqual(Old.Mage.DashBurnStacks(t), MageSpecConfig.DashBurnStacks(t), "돌진 화상 " + t);
            Assert.AreEqual(Old.Mage.GravityWellLimit(t), MageSpecConfig.GravityWellLimit(t), "중력점 수 " + t);
            Eq(Old.Mage.CollapseCriticalRingMult(t), MageSpecConfig.CollapseCriticalRingMult(t), "치명 고리 " + t);
            foreach (float k in Charges)
            {
                Eq(Old.Mage.GravityImpactRadius(t, k), MageSpecConfig.GravityImpactRadius(t, k), $"충돌 반경 {t} {k}");
                Eq(Old.Mage.GravityImpactDamageMult(t, k), MageSpecConfig.GravityImpactDamageMult(t, k), $"충돌 피해 {t} {k}");
                Assert.AreEqual(Old.Mage.GravityStackGain(t, k), MageSpecConfig.GravityStackGain(t, k), $"중첩 증가 {t} {k}");
                Eq(Old.Mage.GravityWellLife(t, k), MageSpecConfig.GravityWellLife(t, k), $"중력점 수명 {t} {k}");
                for (int st = 0; st <= 6; st++)
                {
                    Eq(Old.Mage.GravityWellRadius(t, st, k), MageSpecConfig.GravityWellRadius(t, st, k), $"중력점 반경 {t} {st} {k}");
                    Eq(Old.Mage.GravityWellPull(t, st, k), MageSpecConfig.GravityWellPull(t, st, k), $"당김 {t} {st} {k}");
                }
            }
            for (int st = 0; st <= 6; st++)
            {
                Eq(Old.Mage.GravityTickDamageMult(t, st, 0.02f), MageSpecConfig.GravityTickDamageMult(t, st, 0.02f), $"틱 피해 {t} {st}");
                Eq(Old.Mage.CollapseRadius(t, st), MageSpecConfig.CollapseRadius(t, st), $"붕괴 반경 {t} {st}");
                for (int b = 0; b <= 1; b++)
                    Eq(Old.Mage.CollapseDamageMult(t, 0.5f + st * 0.1f, b), MageSpecConfig.CollapseDamageMult(t, 0.5f + st * 0.1f, b), $"붕괴 피해 {t} {st} {b}");
            }
        }

        for (int st = 0; st <= 6; st++)
        {
            Eq(Old.Mage.GravityPullRangeExtra(st), MageSpecConfig.GravityPullRangeExtra(st), "당김 범위 " + st);
            Eq(Old.Mage.GravityDamageTickInterval(st), MageSpecConfig.GravityDamageTickInterval(st), "틱 간격 " + st);
            Eq(Old.Mage.CollapseTightAvgDist(st), MageSpecConfig.CollapseTightAvgDist(st), "뭉침 거리 " + st);
            for (int n = 0; n <= 6; n++)
                foreach (bool crit in new[] { false, true })
                    Eq(Old.Mage.CollapseMassBonus(n, st, crit), MageSpecConfig.CollapseMassBonus(n, st, crit), $"덩어리 {n} {st} {crit}");
        }
        foreach (bool crit in new[] { false, true }) Eq(Old.Mage.CollapseKnockback(crit), MageSpecConfig.CollapseKnockback(crit), "붕괴 넉백");

        // 예전 상수들
        Eq(0.32f, MageSpecConfig.FlameTrailTickInterval, "불길 틱");
        Eq(3.3f, MageSpecConfig.TeleportDistanceX, "이동 X"); Eq(2.1f, MageSpecConfig.TeleportDistanceY, "이동 Y");
        Eq(0.22f, MageSpecConfig.TeleportInvuln, "이동 무적"); Eq(1.05f, MageSpecConfig.TeleportTrailPower, "궤적 세기");
        Eq(0.28f, MageSpecConfig.TeleportWallInset, "벽 여백"); Eq(0.28f, MageSpecConfig.TeleportFlameLineHeight, "불길 줄 높이");
        Eq(0.65f, MageSpecConfig.DashHitRadius, "돌진 반경"); Eq(0.04f, MageSpecConfig.DashHitstop, "돌진 히트스톱");
        Eq(0.70f, MageSpecConfig.GravityImpactKnockback, "충돌 넉백");
        Eq(0.86f, MageSpecConfig.GravityWellMergeRadiusBase, "합침 거리"); Eq(0.12f, MageSpecConfig.GravityWellMergeRadiusPerStack, "합침 거리/중첩");
        Eq(0.20f, MageSpecConfig.GravityGroundClearance, "땅 여유");
        Eq(0.16f, MageSpecConfig.GravityExposureRatePerStack, "노출 속도"); Eq(1.25f, MageSpecConfig.GravityVulnerableThreshold, "취약 문턱");
        Eq(0.35f, MageSpecConfig.GravityExposureDecayPerSecond, "노출 감소"); Eq(3.0f, MageSpecConfig.VulnerableDuration, "취약 지속");
        Eq(7.6f, MageSpecConfig.CollapseSearchHalfWidth, "붕괴 찾기 폭"); Eq(4.2f, MageSpecConfig.CollapseSearchHalfHeight, "붕괴 찾기 높이");
        Eq(1.2f, MageSpecConfig.CollapseFallbackDistance, "붕괴 대체 거리");
        Eq(0.58f, MageSpecConfig.CollapseCriticalRingDamageMult, "치명 고리 피해"); Eq(2.40f, MageSpecConfig.CollapseCriticalRingKnockback, "치명 고리 넉백");
        Eq(30f, MageSpecConfig.UltBaseCooldown, "X 기준"); Eq(0.18f, MageSpecConfig.GravityUltCooldownShare, "중력 X 비율(의도적 편차)");
    }

    [Test]
    public void Gunner_CodeDefaults_GiveTheSameNumbersAsBeforeTheConversion()
    {
        for (int t = 0; t <= 5; t++)
        {
            string at = t + "층";
            Eq(Old.Gunner.BulletBaseCooldown(t), GunnerSpecConfig.BulletBaseCooldown(t), "총알 쿨 " + at);
            Eq(Old.Gunner.BulletDamageMult(t), GunnerSpecConfig.BulletDamageMult(t), "총알 피해 " + at);
            Assert.AreEqual(Old.Gunner.BulletPierce(t), GunnerSpecConfig.BulletPierce(t), "총알 관통 " + at);
            Eq(Old.Gunner.BulletLife(t), GunnerSpecConfig.BulletLife(t), "총알 수명 " + at);
            Eq(Old.Gunner.BulletSize(t), GunnerSpecConfig.BulletSize(t), "총알 크기 " + at);
            Eq(Old.Gunner.BulletSeekRange(t), GunnerSpecConfig.BulletSeekRange(t), "총알 유도 거리 " + at);
            Eq(Old.Gunner.BulletTurnRate(t), GunnerSpecConfig.BulletTurnRate(t), "총알 회전 " + at);
            Eq(Old.Gunner.BeamRange(t), GunnerSpecConfig.BeamRange(t), "빔 사거리 " + at);
            Eq(Old.Gunner.BeamSeekRange(t), GunnerSpecConfig.BeamSeekRange(t), "빔 탐지 " + at);
            Eq(Old.Gunner.BeamConeHalfAngle(t), GunnerSpecConfig.BeamConeHalfAngle(t), "빔 콘 " + at);
            Eq(Old.Gunner.BeamWidth(t), GunnerSpecConfig.BeamWidth(t), "빔 폭 " + at);
            Eq(Old.Gunner.BeamBaseTick(t), GunnerSpecConfig.BeamBaseTick(t), "빔 틱 " + at);
            Eq(Old.Gunner.BeamDamageMult(t), GunnerSpecConfig.BeamDamageMult(t), "빔 피해 " + at);
            foreach (GunnerBranch br in Enum.GetValues(typeof(GunnerBranch)))
                Assert.AreEqual(Old.Gunner.StackMax(br, t), GunnerSpecConfig.StackMax(br, t), $"스택 최대 {br} {at}");
            Eq(Old.Gunner.DroneUltCooldown(t), GunnerSpecConfig.DroneUltCooldown(t), "드론 X 쿨 " + at);
            Eq(Old.Gunner.TurretUltCooldown(t), GunnerSpecConfig.TurretUltCooldown(t), "설치 X 쿨 " + at);
            Assert.AreEqual(Old.Gunner.DroneCount(t), GunnerSpecConfig.DroneCount(t), "드론 수 " + at);
            for (int sp = 0; sp <= 10; sp++) Eq(Old.Gunner.DroneLife(t, sp), GunnerSpecConfig.DroneLife(t, sp), $"드론 수명 {at} {sp}");
            Eq(Old.Gunner.DroneFireInterval(t), GunnerSpecConfig.DroneFireInterval(t), "드론 사격 " + at);
            Eq(Old.Gunner.DroneRange(t), GunnerSpecConfig.DroneRange(t), "드론 사거리 " + at);
            Eq(Old.Gunner.DroneDamageMult(t), GunnerSpecConfig.DroneDamageMult(t), "드론 피해 " + at);
            Eq(Old.Gunner.DroneBulletSpeed(t), GunnerSpecConfig.DroneBulletSpeed(t), "드론 탄 속도 " + at);
            Assert.AreEqual(1, GunnerSpecConfig.DroneBulletPierce(t), "드론 탄 관통(의도적 편차 1) " + at);
            Eq(Old.Gunner.DroneBulletSize(t), GunnerSpecConfig.DroneBulletSize(t), "드론 탄 크기 " + at);
            Eq(Old.Gunner.DroneBulletTurnRate(t), GunnerSpecConfig.DroneBulletTurnRate(t), "드론 탄 회전 " + at);
            Assert.AreEqual(Old.Gunner.TurretMax(t), GunnerSpecConfig.TurretMax(t), "설치 한도 " + at);
            Eq(Old.Gunner.TurretLife(t), GunnerSpecConfig.TurretLife(t), "설치 수명 " + at);
            Eq(Old.Gunner.TurretTick(t), GunnerSpecConfig.TurretTick(t), "설치 틱 " + at);
            Eq(Old.Gunner.TurretRange(t), GunnerSpecConfig.TurretRange(t), "설치 범위 " + at);
            Eq(Old.Gunner.TurretDamageMult(t), GunnerSpecConfig.TurretDamageMult(t), "설치 피해 " + at);
            Eq(Old.Gunner.LinkMax(t), GunnerSpecConfig.LinkMax(t), "링크 최대 " + at);
            Eq(Old.Gunner.FieldTick(t), GunnerSpecConfig.FieldTick(t), "장판 틱 " + at);
            Eq(Old.Gunner.LinkHitWidth(t), GunnerSpecConfig.LinkHitWidth(t), "링크 폭 " + at);
            Eq(Old.Gunner.PowerSurgeDamageMult(t), GunnerSpecConfig.PowerSurgeDamageMult(t), "전력 인입 " + at);
            foreach (bool onLink in new[] { false, true })
                foreach (bool inside in new[] { false, true })
                    Eq(Old.Gunner.FieldDamageMult(t, onLink, inside), GunnerSpecConfig.FieldDamageMult(t, onLink, inside), $"장판 피해 {at} {onLink} {inside}");
        }
        foreach (float len in new[] { 0f, 1f, 2f, 4f, 6f, 9f })
            Eq(Old.Gunner.BeamCurveAhead(len), GunnerSpecConfig.BeamCurveAhead(len), "곡선 앞 " + len);

        Assert.AreEqual(1, GunnerSpecConfig.BulletStackOnHit);
        Eq(0.50f, GunnerSpecConfig.BeamCurveOvershoot, "곡선 넘침"); Eq(16f, GunnerSpecConfig.BeamCurveEaseRate, "곡선 따라가기");
        Eq(0.55f, GunnerSpecConfig.BeamIdleRangeMult, "빈 빔"); Eq(4.5f, GunnerSpecConfig.BeamIdleSwayFreq, "흔들림 빠르기");
        Eq(0.06f, GunnerSpecConfig.BeamIdleSwayAmp, "흔들림 크기"); Eq(0.15f, GunnerSpecConfig.BeamFacingTurnThreshold, "돌아보기 문턱");
        Eq(0.35f, GunnerSpecConfig.BeamEnemyWidthFactor, "빔 적 폭");
        Assert.AreEqual(10, GunnerSpecConfig.PartHitsPerPart);
        Eq(30f, GunnerSpecConfig.UltBaseCooldown, "X 기준"); Eq(0.12f, GunnerSpecConfig.DroneFirePhaseStep, "드론 엇박");
        Eq(0.18f, GunnerSpecConfig.DroneRescanInterval, "드론 재탐색");
        Eq(0.42f, GunnerSpecConfig.DroneSpawnBack, "소환 뒤"); Eq(0.28f, GunnerSpecConfig.DroneSpawnSide, "소환 옆");
        Eq(0.78f, GunnerSpecConfig.DroneSpawnHeight, "소환 높이"); Eq(0.10f, GunnerSpecConfig.DroneSpawnHeightStep, "소환 높이 차");
        Eq(0.56f, GunnerSpecConfig.DroneFollowBack, "따라 뒤"); Eq(0.42f, GunnerSpecConfig.DroneFollowSide, "따라 옆");
        Eq(0.86f, GunnerSpecConfig.DroneFollowHeight, "따라 높이"); Eq(5f, GunnerSpecConfig.DroneBobFreq, "출렁 빠르기");
        Eq(0.09f, GunnerSpecConfig.DroneBobAmp, "출렁 크기"); Eq(4.2f, GunnerSpecConfig.DroneFollowRate, "따라가기");
        Eq(0.62f, GunnerSpecConfig.DroneBulletLife, "드론 탄 수명");
        Eq(0.34f, GunnerSpecConfig.TurretPlaceForward, "설치 앞"); Eq(0.36f, GunnerSpecConfig.TurretEdgeMargin, "설치 여백");
        Eq(0.18f, GunnerSpecConfig.TurretCenterHeight, "설치 중심 높이");
        Eq(0.24f, GunnerSpecConfig.FieldPointHeight, "장판 점 높이"); Eq(0.08f, GunnerSpecConfig.FieldFlatTriangleArea, "일직선 넓이");
        Eq(1.20f, GunnerSpecConfig.FieldLiftHeight, "들어 올림"); Eq(0.25f, GunnerSpecConfig.LinkEnemyWidthFactor, "링크 적 폭");
    }

#if UNITY_EDITOR
    /// <summary>에셋이 `Resources`에 실제로 있고, 비워 두면(null) 그 에셋을 불러온다 — 경고 + 코드 기본값으로 도는 일이 없게.</summary>
    [Test]
    public void Assets_ExistInResources_AndAreWhatTheConfigsLoad()
    {
        MageSpecConfig.Data = null;
        GunnerSpecConfig.Data = null;
        var mage = UnityEditor.AssetDatabase.LoadAssetAtPath<MageSpecData>("Assets/Resources/" + MageSpecData.ResourcePath + ".asset");
        var gunner = UnityEditor.AssetDatabase.LoadAssetAtPath<GunnerSpecData>("Assets/Resources/" + GunnerSpecData.ResourcePath + ".asset");
        Assert.IsNotNull(mage, "Weapon_Mage 에셋이 없다 — 메뉴 ChronoSavior/무기 수치/에셋 만들기");
        Assert.IsNotNull(gunner, "Weapon_Gunner 에셋이 없다 — 메뉴 ChronoSavior/무기 수치/에셋 만들기");
        Assert.AreSame(mage, MageSpecConfig.Data);
        Assert.AreSame(gunner, GunnerSpecConfig.Data);
    }
#endif

    /// <summary>에셋 숫자를 바꾸면 게임이 그 숫자로 돈다(공식이 데이터를 실제로 읽는다).</summary>
    [Test]
    public void ChangingTheData_ChangesTheFormulas()
    {
        MageSpecConfig.Data.teleport.distanceX = 5f;
        MageSpecConfig.Data.fireExplosion.radius = 2f;
        Eq(5f, MageSpecConfig.TeleportDistanceX, "이동 거리");
        Eq(2f + 3 * 0.15f, MageSpecConfig.FireExplosionRadius(3), "폭발 반경");

        GunnerSpecConfig.Data.turret.range = 3f;
        GunnerSpecConfig.Data.drone.bulletPierce = 2;
        Eq(3f + 2 * 0.18f, GunnerSpecConfig.TurretRange(2), "설치 범위");
        Assert.AreEqual(2, GunnerSpecConfig.DroneBulletPierce(5), "드론 탄 관통");
    }

    /// <summary>전환 직전 공식 그대로(2026-12-08, 커밋 5388301의 `MageSpecConfig`·`GunnerSpecConfig`). 고치지 말 것.</summary>
    static class Old
    {
        public static class Mage
        {
            static int Fire(MageBranch b, int t) => b == MageBranch.Explosion ? t : 0;
            static int Frost(MageBranch b, int t) => b == MageBranch.Gravity ? t : 0;
            static bool Orb(MageBranch b, int t) => Frost(b, t) > 0;
            public static float BowCooldownBonus(MageBranch b, int t) => (Fire(b, t) >= 4 || Frost(b, t) >= 4) ? 0.78f : 1f;
            public static float BowDamage(MageBranch b, int t, float k, float cm, float w)
            {
                int f = Fire(b, t), g = Frost(b, t);
                float baseMult = g > 0 ? 0.18f : (1f + cm * k);
                return w * baseMult * (1f + Mathf.Max(f, g) * 0.12f + (f >= 4 ? 0.18f : 0f));
            }
            public static int BowPierce(MageBranch b, int t, float k, int bp, int cp)
            {
                int f = Fire(b, t), g = Frost(b, t);
                if (g > 0) return 1;
                if (k >= 0.99f && g >= 5) return 9999;
                return bp + Mathf.FloorToInt(k * cp) + (f >= 5 ? 2 : 0);
            }
            public static float BowSize(MageBranch b, int t, float k) => 1f + k * 0.9f + (Fire(b, t) >= 5 ? 0.35f : 0f);
            public static float BowLife(MageBranch b, int t, float k, float range, float speed)
            {
                if (Orb(b, t)) return 0.86f + k * 0.22f;
                if (!Orb(b, t) && k >= 0.99f && Frost(b, t) >= 5) return 99f;
                return range / speed;
            }
            public static float BowExplosionPower(float k) => k >= 0.99f ? 0.62f : k >= 0.5f ? 0.42f : 0.26f;
            public static float FireExplosionRadius(int t) => 0.96f + t * 0.15f + (t >= 5 ? 0.40f : 0f);
            public static float FireExplosionDamageMult(int t, float p) => (0.95f + t * 0.24f) * p;
            public static int FireExplosionBurnStacks(int t) => t >= 5 ? 4 : 2;
            public static float FlameTrailRadius(int t) => 0.58f + t * 0.08f;
            public static float FlameTrailLife(int t) => 1.6f + t * 0.22f + (t >= 4 ? 0.8f : 0f);
            public static float FlameTrailDamageMult(int t) => 0.065f + t * 0.018f;
            public static int FlameTrailBurnStacks(int t) => t >= 5 ? 2 : 1;
            public static int TeleportTrailPoints(int t) => t >= 4 ? 6 : 4;
            public static float DashDamageMult(int t) => 0.30f + 0.72f * t;
            public static int DashBurnStacks(int t) => t >= 5 ? 2 : 1;
            public static float GravityImpactRadius(int t, float k) => 0.86f + t * 0.10f + (t >= 3 ? 0.18f : 0f) + k * 0.34f;
            public static float GravityImpactDamageMult(int t, float k) => 0.32f + t * 0.055f + k * 0.18f;
            public static int GravityWellLimit(int t) => t >= 5 ? 5 : t >= 3 ? 3 : 1;
            public static int GravityStackGain(int t, float k) => t < 2 ? 1 : (k >= 0.99f ? 3 : k >= 0.5f ? 2 : 1);
            public static float GravityWellLife(int t, float k) => 2.0f + t * 0.18f + (t >= 4 ? 0.7f : 0f) + k * 0.4f;
            public static float GravityWellRadius(int t, int s, float k) => 1.18f + t * 0.14f + s * 0.22f + k * 0.28f;
            public static float GravityWellPull(int t, int s, float k) => 2.10f + t * 0.45f + s * 0.80f + k * 0.90f;
            public static float GravityPullRangeExtra(int s) => s * 0.18f;
            public static float GravityDamageTickInterval(int s) => s >= 4 ? 0.28f : 0.34f;
            public static float GravityTickDamageMult(int t, int s, float near) => 0.045f + t * 0.012f + s * 0.012f + near;
            public static float CollapseRadius(int t, int s) => 1.50f + t * 0.22f + s * 0.18f;
            public static float CollapseTightAvgDist(int s) => 0.86f + s * 0.10f;
            public static float CollapseMassBonus(int n, int s, bool c) => Mathf.Max(0, n - 1) * 0.18f + s * 0.22f + (c ? 0.75f : 0f);
            public static float CollapseDamageMult(int t, float m, int i) => (0.78f + t * 0.16f) * (1f + m) * (i == 0 ? 1f : 0.72f);
            public static float CollapseKnockback(bool c) => c ? 2.80f : 1.70f;
            public static float CollapseCriticalRingMult(int t) => t >= 5 ? 1.38f : 1.18f;
            public static float UltCooldown(MageBranch b, int t) => 30f * (b == MageBranch.Explosion ? 0.34f : 0.18f) * (t >= 4 ? 0.68f : 1f);
        }

        public static class Gunner
        {
            public static float BulletBaseCooldown(int l) => l > 0 ? (l >= 4 ? 0.18f : 0.22f) : 0.24f;
            public static float BulletDamageMult(int l) => l > 0 ? 0.66f + l * 0.08f : 0.82f;
            public static int BulletPierce(int l) => l > 0 ? 2 + l / 2 : 1;
            public static float BulletLife(int l) => l > 0 ? 0.7f : 0.62f;
            public static float BulletSize(int l) => l > 0 ? 1.18f + l * 0.05f : 1f;
            public static float BulletSeekRange(int l) => l >= 5 ? (430f + l * 45f) / 100f : 0f;
            public static float BulletTurnRate(int l) => l >= 5 ? 9f + l * 1.4f : 0f;
            public static float BeamRange(int t) => (t >= 5 ? 520f : 360f + t * 40f) * 0.8f / 100f;
            public static float BeamSeekRange(int t) => t >= 5 ? BeamRange(t) * 1.5f : BeamRange(t);
            public static float BeamConeHalfAngle(int t) => t >= 5 ? 0.6109f : t >= 4 ? 0.44f : 0.26f;
            public static float BeamCurveAhead(float len) => Mathf.Clamp(len * 0.45f, 0.60f, 2.60f);
            public static float BeamWidth(int t) => (14f + t * 1.6f + (t >= 5 ? 6f : 0f)) / 100f;
            public static float BeamBaseTick(int t) => t >= 5 ? 0.085f : t >= 4 ? 0.105f : 0.13f;
            public static float BeamDamageMult(int t) => (0.16f + t * 0.028f) * (t >= 5 ? 1.18f : 1f);
            public static int StackMax(GunnerBranch b, int tier)
            {
                int t = b != GunnerBranch.None ? tier : 0;
                if (b == GunnerBranch.Installer) return TurretMax(t);
                return 6 + t * 3 + (t >= 4 ? 4 : 0);
            }
            public static float DroneUltCooldown(int t) => 30f * 0.34f * (t >= 4 ? 0.72f : 1f);
            public static float TurretUltCooldown(int t) => 0.55f - Mathf.Min(0.18f, t * 0.03f);
            public static int DroneCount(int t) => t >= 5 ? 2 : 1;
            public static float DroneLife(int t, int sp) => 4.0f + t * 0.45f + sp * 0.32f + (t >= 4 ? 1.0f : 0f);
            public static float DroneFireInterval(int t) => t >= 4 ? 0.32f : 0.42f;
            public static float DroneRange(int t) => (420f + t * 55f) / 100f;
            public static float DroneDamageMult(int t) => 0.7f + t * 0.13f;
            public static float DroneBulletSpeed(int t) => (1240f + t * 95f) / 100f;
            public static float DroneBulletSize(int t) => t >= 5 ? 1.45f : 1.12f;
            public static float DroneBulletTurnRate(int t) => 11f + t;
            public static int TurretMax(int t) => t <= 0 ? 0 : (t >= 5 ? 5 : t >= 4 ? 4 : 3) + GunnerRelics.TurretBonus;
            public static float TurretLife(int t) => t >= 5 ? 9999f : 5.4f + t * 0.65f + (t >= 4 ? 2.4f : 0f);
            public static float TurretTick(int t) => t >= 5 ? 0.28f : t >= 3 ? 0.38f : 0.48f;
            public static float TurretRange(int t) => (118f + t * 18f) / 100f;
            public static float TurretDamageMult(int t) => 0.25f + t * 0.07f;
            public static float LinkMax(int t) => t <= 0 ? 0f : (300f + t * 70f + (t >= 4 ? 90f : 0f) + (t >= 5 ? 120f : 0f)) / 100f;
            public static float FieldTick(int t) => (t >= 5 ? 0.28f : 0.38f) * GunnerRelics.FieldTickMult;
            public static float LinkHitWidth(int t) => (30f + t * 3f) / 100f;
            public static float FieldDamageMult(int t, bool onLink, bool inside) => 0.22f + t * 0.05f + (onLink ? 0.08f : 0f) + (inside ? 0.06f : 0f);
            public static float PowerSurgeDamageMult(int t) => 2f * FieldDamageMult(t, true, false);
        }
    }
}

}
