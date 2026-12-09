using System.Linq;
using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Combat
{
    /// <summary>
    /// 마법사 스킬트리의 1회성 광역 효과(폭발·중력 충돌·대붕괴) — 지속형 장판은
    /// <see cref="FireTrailZone"/>/<see cref="GravityWellZone"/>에 있다. 전부 순수 위치/파라미터만
    /// 받는 정적 함수라 `Characters.MageAttack`(마법사 자신)과 `GravityWellZone`(중력점 자체 폭발)
    /// 양쪽에서 재사용한다.
    ///
    /// `Combat`이 `Enemies`를 참조할 수 없어(asmdef 계층 규칙) 대상은 전부 `Physics2D` 질의 +
    /// `Core.IDamageable`/`IElementAfflictable`로만 건드린다.
    /// </summary>
    public static class MageSkillEffects
    {
        /// <summary>원본 `spawnFireExplosion`(project_test.html:1978). 넉백은 플레이어 위치 기준
        /// (원본 `dealDamage`가 kbDir 생략 시 쓰는 기본값 `sign(e.x-player.x)||player.facing`).</summary>
        public static bool SpawnFireExplosion(Vector2 pos, int tier, float power, Vector2 playerPos, int playerFacing)
        {
            float r = MageSpecConfig.FireExplosionRadius(tier);
            float dmgMult = MageSpecConfig.FireExplosionDamageMult(tier, power);
            int burnStacks = MageSpecConfig.FireExplosionBurnStacks(tier);
            var profile = ProfileService.Current;
            float atk = PlayerStatCalculator.ComputeAtk(profile);
            float critChance = PlayerStatCalculator.ComputeCritChance(profile);

            bool hit = false;
            int sparks = 0, kills = 0;
            var hits = PhysicsQuery.Circle(pos, r); // 빌린 목록(2026-12-09 최적화 13번)
            foreach (var col in hits)
            {
                if (!col.CompareTag("Enemy")) continue;
                var tp = TargetParts.Of(col); // 부품 한 번에(2026-12-09 최적화 23번)
                var protectable = tp.Protectable;
                if (protectable != null && protectable.IsSpawnProtected) continue;
                var target = tp.Damageable;
                if (target == null || target.IsDead) continue;

                hit = true;
                float dmg = DamageCalculator.Roll(atk * dmgMult, critChance, out _);
                float dir = Mathf.Sign(col.transform.position.x - playerPos.x);
                if (Mathf.Approximately(dir, 0f)) dir = playerFacing;
                target.TakeDamageWithKnockback(dmg, null, dir, 2.60f, HitFeel.HitstopSkill); // 원본 kb:260, hitstop: skill(:1987)

                var afflictable = tp.Element;
                afflictable?.ApplyBurn(burnStacks);
                if (sparks++ < FireSparkMax) FireHitSpark(col.bounds.center, pos);
                if (target.IsDead && kills++ < FireKillMax) FireKillPuff(col.bounds.center);
            }
            PhysicsQuery.Release(hits);
            HitFeel.Shake(hit ? 7f : 4f, 0.18f); // 원본 :1992
            ShowFireExplosion(pos, r, tier);
            // 마법사 세트 5(2026-11-19 유물) — 폭발 뒤 작은 후속 폭발(공격력 60%)
            if (Relics.CharacterSet5 && !Relics.InRelicDamage)
                RelicFx.After(0.25f, () => RelicFx.Circle(pos, r * 0.7f, 0.6f, RelicFx.Gold, VfxKeys.MageFireExplosion));
            return hit;
        }

        /// <summary>폭발 그림 재생 속도(팩 기본)와 정렬(캐릭터·적 앞, 대붕괴 고리(5) 아래 — CLAUDE.md 예약표 4).</summary>
        public const float ExplosionFps = 15f;
        public const int ExplosionSortingOrder = 4;

        /// <summary>
        /// 폭발 그림을 한 번(2026-11-07 VFX 스프린트 — 원본엔 폭발 그림이 없다, 판정과 무관). 크기는 판정 지름(반경 × 2)에 가장 가까운 **정수** 배율
        /// (96px 그림 = 0.75유닛 → 화염 폭발 3~6배) — 그림 테두리와 판정 경계는 몇 픽셀 어긋날 수 있다(도트 배율 정수 우선). 그림이 없으면 아무것도 안 한다.
        /// </summary>
        static VfxPlayer ShowExplosion(string key, Vector2 pos, float radius)
        {
            RangeRing.Show(pos, radius, key == VfxKeys.MageFireExplosion ? FireRingColor : GravityRingColor); // 범위는 고리로(그림은 판정보다 작다)
            return VfxPlayer.Spawn(key, pos, DotScale.Value, ExplosionFps, ExplosionSortingOrder);
        }

        /// <summary>화염 폭발 흩뿌림 — 판정 원 안 고리 위에 놓는 작은 폭발의 최대 개수·재생 속도·시차·끝 흐려짐.</summary>
        public const int FireScatterMax = 4;
        /// <summary>화면 전체에 동시에 떠 있는 흩뿌림 상한 — 연사로 폭발이 겹쳐 몹이 가려지지 않게(GPT 제안).</summary>
        public const int FireScatterLiveCap = 6;
        static readonly System.Collections.Generic.List<VfxPlayer> liveScatter = new System.Collections.Generic.List<VfxPlayer>();
        /// <summary>지금 떠 있는 흩뿌림 수(끝난 것은 센 뒤 치운다).</summary>
        public static int LiveScatterCount { get { liveScatter.RemoveAll(v => v == null); return liveScatter.Count; } }
        public const float FireScatterFpsMult = 1.2f, FireScatterStagger = 0.025f, FireExplosionFade = 0.3f;

        /// <summary>흩뿌림 그림(작은 폭발 48px) 반지름(유닛).</summary>
        static float FireArtRadius => DotScale.Units(48f) * 0.5f;

        /// <summary>흩뿌림을 놓는 고리 반경 — 그림이 판정 원 밖으로 크게 넘치지 않게 안쪽으로.</summary>
        public static float FireScatterRing(float radius) => Mathf.Max(0f, radius - FireArtRadius * 0.8f);

        /// <summary>
        /// 흩뿌림 개수 — 판정 원을 채우는 만큼(고리 반경 0.4유닛마다 하나, 최대 <see cref="FireScatterMax"/>). 성장 신호가 아니라 **범위를 채우는 양**이다
        /// (성장은 개수가 아니라 모양으로 — `ChronoSavior_VFX_보드/VFX_가독성_기준.md`).
        /// </summary>
        public static int FireScatterCount(float radius) => Mathf.Clamp(Mathf.RoundToInt(FireScatterRing(radius) / 0.4f), 0, FireScatterMax);

        /// <summary>
        /// 화염 폭발 그림(2026-12-02 사용자 "범위는 '얇은 원' 대신 '범위 안의 작은 폭발'", GPT·Claude 합의 — 1단계 A 쓸어 담기, 메이플식).
        /// 얇은 판정 고리를 없애고, 가운데 큰 폭발 + 판정 원 안 고리 위에 같은 폭발의 **작은 변형**(48px, 끝 연기 잘라 냄)을 조금씩 늦게 흩뿌려 **범위 자체를 불로 채운다**.
        /// 연사 때는 화면 전체 흩뿌림을 <see cref="FireScatterLiveCap"/>개로 막는다(첫 시안은 큰 그림을 흩뿌려 몹이 묻혔다). 도트 배율은 그대로. 그림만이다 — 판정은 부른 쪽.
        /// </summary>
        /// <summary>
        /// 폭발 갈래 단계별 착탄 폭발 그림(2026-12-02 1단계 D 성장 체감 — 메이플 전직처럼 단계가 오르면 **모양**이 바뀐다, 인게임 4안 비교 후 사용자 '나'안):
        /// 1~2단계 작은 폭발 → 3~4단계 큰 폭발 → 5단계 퍼지는 불꽃 고리. 골드 강화는 모양을 바꾸지 않는다(세 AI 합의 — 강화는 숫자, 단계는 모양).
        /// </summary>
        public static string FireExplosionKey(int tier) =>
            tier >= 5 ? VfxKeys.MageFireExplosionT5 : tier >= 3 ? VfxKeys.MageFireExplosion : VfxKeys.MageFireExplosionSmall;

        static VfxPlayer ShowFireExplosion(Vector2 pos, float radius, int tier)
        {
            var main = VfxPlayer.Spawn(FireExplosionKey(tier), pos, DotScale.Value, ExplosionFps, ExplosionSortingOrder, false, FireExplosionFade);
            if (main == null) return null;
            int n = FireScatterCount(radius);
            float ring = FireScatterRing(radius);
            float phase = Random.value * 360f;
            for (int i = 0; i < n; i++)
            {
                float a = (phase + i * 360f / n) * Mathf.Deg2Rad;
                // 횡스크롤이라 세로는 납작하게(바닥 위로 퍼지는 모양)
                Vector2 p = pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.55f) * ring * Random.Range(0.7f, 1f);
                RelicFx.After(0.04f + i * FireScatterStagger, () =>
                {
                    if (LiveScatterCount >= FireScatterLiveCap) return;
                    var v = VfxPlayer.Spawn(VfxKeys.MageFireExplosionSmall, p, DotScale.Value, ExplosionFps * FireScatterFpsMult, ExplosionSortingOrder, false, FireExplosionFade);
                    if (v != null) liveScatter.Add(v);
                });
            }
            return main;
        }

        /// <summary>폭발 하나가 띄우는 타격 표시 최대 수 — 몬스터 4배에서도 표시가 몹을 덮지 않게.</summary>
        public const int FireSparkMax = 8;

        /// <summary>
        /// 화염 폭발이 맞힌 몹 자리에 폭발 중심에서 바깥으로 튀는 작은 주황 충격(2026-12-02 1단계 B 타격감 — 메이플처럼 맞은 몹마다 표시,
        /// 인게임 3안 비교 후 사용자 '가'안). 중력 충격(<see cref="HitSpark"/>)과 같은 방식·같은 그림의 주황이라 두 마법사의 '맞음' 표시가 통일된다. 그림만.
        /// </summary>
        public static void FireHitSpark(Vector2 at, Vector2 center)
        {
            var spark = VfxPlayer.Spawn(VfxKeys.MageFireSpark, at, DotScale.Value, 20f, ExplosionSortingOrder);
            if (spark == null) return;
            Vector2 d = at - center;
            if (d.sqrMagnitude < 1e-6f) d = Vector2.right;
            spark.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        /// <summary>폭발 하나가 띄우는 처치 해골 연기 최대 수.</summary>
        public const int FireKillMax = 6;
        /// <summary>처치 해골 연기 정렬 — 폭발(4) 위라 폭발 속에서도 처치가 읽힌다(CLAUDE.md 예약표 5).</summary>
        public const int FireKillSortingOrder = 5;

        /// <summary>
        /// 화염 폭발로 죽은 몹 자리에 작은 주황 해골 연기(2026-12-02 1단계 C 처치 보상 — 스컬처럼 처치하면 뭔가 튀어나오는 느낌,
        /// 인게임 3안(잿빛 연기·불씨·해골) 비교 후 사용자 '다'안, GPT 추천 "모양이 가장 고유해 폭발 속에서도 처치로 읽힘"). 그림만.
        /// </summary>
        public static void FireKillPuff(Vector2 at) => VfxPlayer.Spawn(VfxKeys.MageFireKill, at, DotScale.Value, 18f, FireKillSortingOrder);

        /// <summary>판정 고리 색 — 화염 주황·중력 보라.</summary>
        public static readonly Color FireRingColor = new Color(1f, 0.6f, 0.25f, 0.9f), GravityRingColor = new Color(0.8f, 0.55f, 1f, 0.9f);

        /// <summary>중력탄이 적을 맞혔을 때 흔들림(원본 px 단위).</summary>
        public const float ImpactShakePx = 3f;

        /// <summary>
        /// 중력 공격이 적에게 맞은 자리의 보라 충격(2026-11-09 사용자 "블랙홀 타격감 보충", Codex 합의) — 기가팩 `directional_impact_003` violet을
        /// 폭발 중심에서 바깥쪽으로 돌려 한 번. 대붕괴 임계는 큰 것. 그림만, 그림이 없으면 아무것도 안 한다.
        /// </summary>
        public static void HitSpark(Vector2 at, Vector2 center, bool large)
        {
            var spark = VfxPlayer.Spawn(large ? VfxKeys.MageGravitySparkLarge : VfxKeys.MageGravitySpark, at, DotScale.Value, 20f, ExplosionSortingOrder);
            if (spark == null) return;
            Vector2 d = at - center;
            if (d.sqrMagnitude < 1e-6f) d = Vector2.right;
            spark.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        /// <summary>
        /// 대붕괴 폭발 그림 — 도트 크기를 하나로 맞추면서(2026-11-09) '중첩마다 커짐'(사용자 2026-11-09)을 그림 고르기로: 중첩 1~2는 가시 충격 고리(96px → 1.5유닛),
        /// 3 이상이거나 임계면 큰 번개 충격(160px → 2.5유닛). 범위는 판정 고리(<see cref="RangeRing"/>)가 보인다.
        /// </summary>
        public static string CollapseArtKey(int stack, bool critical) => critical || stack >= 3 ? VfxKeys.MageCollapseCritical : VfxKeys.MageCollapseExplosion;

        /// <summary>
        /// 원본 `detonateGravityOrb`(project_test.html:2023) — 충돌 지점 원형 피해를 준 뒤
        /// 그 자리에 중력점을 만들거나 중첩시킨다(<see cref="GravityWellZone.SpawnOrMerge"/>).
        /// 넉백은 폭발 중심 기준(원본 `kbDir: sign(dx)||player.facing`, dx = e.x - 폭발x).
        ///
        /// **버그 수정(2026-09-28)**: 원본 `y = Math.min(y, groundY - 20)`은 원본이 **Y+가 아래인
        /// 캔버스 좌표계**라 "바닥보다 더 내려가지 못하게" 막는 상한 클램프였다. 이 포팅은 Y+가
        /// 위인 Unity 좌표계(`FieldBounds.GroundY = 0f`, 발판이 위로 갈수록 Y가 커짐)인데 부호를
        /// 안 뒤집고 그대로 `Mathf.Min`을 써서, `GroundY - clearance`(= -0.2)가 모든 유효 Y(≥0)보다
        /// 항상 작아 **폭발 지점이 몇 층에서 터지든 무조건 맵 맨 밑바닥 아래로 끌려 내려갔다**
        /// (중력장이 항상 1층 바닥에서만 생기는 것처럼 보이는 원인). 다른 파일들처럼 방향을
        /// 뒤집은 `Mathf.Max`로 고쳤다 — "바닥보다 아래로는 못 내려간다"는 의도는 그대로 유지된다.
        /// </summary>
        public static int DetonateGravityOrb(Vector2 pos, int tier, float chargeK, int playerFacing)
        {
            if (tier <= 0) return 0;
            pos.y = Mathf.Max(pos.y, FieldBounds.GroundY + MageSpecConfig.GravityGroundClearance);
            float r = MageSpecConfig.GravityImpactRadius(tier, chargeK);
            float dmgMult = MageSpecConfig.GravityImpactDamageMult(tier, chargeK);
            var profile = ProfileService.Current;
            float atk = PlayerStatCalculator.ComputeAtk(profile);
            float critChance = PlayerStatCalculator.ComputeCritChance(profile);

            int hitCount = 0;
            var hits = PhysicsQuery.Circle(pos, r); // 빌린 목록(2026-12-09 최적화 13번)
            foreach (var col in hits)
            {
                if (!col.CompareTag("Enemy")) continue;
                var tp = TargetParts.Of(col); // 부품 한 번에(2026-12-09 최적화 23번)
                var protectable = tp.Protectable;
                if (protectable != null && protectable.IsSpawnProtected) continue;
                var target = tp.Damageable;
                if (target == null || target.IsDead) continue;

                hitCount++;
                HitSpark(col.transform.position, pos, false);
                float dmg = DamageCalculator.Roll(atk * dmgMult, critChance, out _);
                float dir = Mathf.Sign(col.transform.position.x - pos.x);
                if (Mathf.Approximately(dir, 0f)) dir = playerFacing;
                target.TakeDamageWithKnockback(dmg, null, dir, MageSpecConfig.GravityImpactKnockback, HitFeel.HitstopNone); // 원본 noHitstop(:2036)
            }
            PhysicsQuery.Release(hits);

            if (hitCount > 0) HitFeel.Shake(ImpactShakePx, 0.1f); // 맞췄을 때만 약하게(2026-11-09 타격감 — 원본 착탄은 흔들림 없음)
            GravityWellZone.SpawnOrMerge(pos, tier, chargeK);
            ShowExplosion(VfxKeys.MageGravityExplosion, pos, r); // 착탄 폭발 그림(기가팩 stylized_explosion_002 violet) — 그림만
            return hitCount;
        }

        /// <summary>
        /// 대붕괴로 터뜨릴 중력점이 범위 안에 하나라도 있나 — 2026-10-25 사용자 "블랙홀을 안 깔았는데 X를 누르면 터지는 버그":
        /// 원본은 중력점이 없으면 정면(가장 가까운 적)에 한 번 터뜨리지만(아래 <see cref="GravityCollapse"/>의 대체 지점), 우리 게임은
        /// 중력점이 없으면 X가 안 나간다(쿨다운도 안 쓴다, `MageAttack.TryUseSkill`) — 의도적 편차.
        /// </summary>
        public static bool AnyWellInCollapseRange(Vector2 playerPos) => GravityWellZone.Active.Any(w => InCollapseRange(w, playerPos));

        /// <summary>
        /// 2026-11-19 사용자 "X 눌러도 모든 블랙홀이 터지지 않는다" — 깔아 둔 블랙홀은 거리와 상관없이 **전부** 터진다(의도적 편차).
        /// 원본은 플레이어 주변(좌우 7.6·위아래 4.2, <see cref="MageSpecConfig.CollapseSearchHalfWidth"/>) 안의 것만 터뜨렸다.
        /// </summary>
        static bool InCollapseRange(GravityWellZone w, Vector2 playerPos) => w != null;

        /// <summary>
        /// 원본 `gravityCollapse`(project_test.html:2081) — X 스킬(중력 계열). 살아있는 중력점을
        /// 전부(플레이어 근처 범위 안에서) 터뜨린다. 중력점이 하나도 없으면 플레이어 정면(또는
        /// 가장 가까운 적 위치)에 한 번만 터뜨린다.
        /// </summary>
        /// <summary>대붕괴(블랙홀 X) 흔들림(원본 px 단위) — 원본 5·9에서 키움(사용자 2026-10-28).</summary>
        public const float CollapseShakePx = 12f, CollapseShakeCriticalPx = 18f;

        public static (int count, bool critical, int bursts) GravityCollapse(int tier, Vector2 playerPos, int playerFacing, Vector2? nearestEnemyPos)
        {
            var wells = GravityWellZone.Active.Where(w => InCollapseRange(w, playerPos)).ToList();
            wells.Sort((a, b) => b.Stack != a.Stack ? b.Stack - a.Stack : a.Age.CompareTo(b.Age));

            var centers = new System.Collections.Generic.List<(Vector2 pos, int stack, GravityWellZone well)>();
            if (wells.Count > 0)
            {
                foreach (var w in wells) centers.Add((w.transform.position, w.Stack, w));
            }
            else
            {
                Vector2 fallback = nearestEnemyPos ?? (playerPos + new Vector2(playerFacing * MageSpecConfig.CollapseFallbackDistance, 0f));
                centers.Add((fallback, 0, null));
            }

            var profile = ProfileService.Current;
            float atk = PlayerStatCalculator.ComputeAtk(profile);
            float critChance = PlayerStatCalculator.ComputeCritChance(profile);

            int totalCount = 0;
            bool anyCritical = false;
            var primarySet = new System.Collections.Generic.HashSet<Collider2D>(); // 2차 링 중복 확인을 한 번에(2026-11-20 최적화 — 예전엔 목록을 매번 훑어 적 수의 제곱)

            for (int idx = 0; idx < centers.Count; idx++)
            {
                var (cx, stack, well) = centers[idx];
                float r = MageSpecConfig.CollapseRadius(tier, stack);

                var primaryTargets = new System.Collections.Generic.List<(Collider2D col, IDamageable dmg)>();
                primarySet.Clear();
                float distSum = 0f;
                var found = RelicFx.QueryCircle(cx, r);
                foreach (var col in found)
                {
                    if (col == null || !col.CompareTag("Enemy")) continue;
                    var tp = TargetParts.Of(col); // 부품 한 번에(2026-12-09 최적화 23번)
                    var protectable = tp.Protectable;
                    if (protectable != null && protectable.IsSpawnProtected) continue;
                    var target = tp.Damageable;
                    if (target == null || target.IsDead) continue;
                    primaryTargets.Add((col, target));
                    primarySet.Add(col);
                    distSum += Vector2.Distance(col.transform.position, cx);
                }
                RelicFx.Release(found);

                int count = primaryTargets.Count;
                totalCount += count;
                float avgDist = count > 0 ? distSum / count : r;
                bool tight = MageSpecConfig.CollapseIsTight(count, avgDist, stack);
                bool critical = MageSpecConfig.CollapseIsCritical(tier, count, tight, stack);
                anyCritical = anyCritical || critical;

                float massBonus = MageSpecConfig.CollapseMassBonus(count, stack, critical);
                float dmgMult = MageSpecConfig.CollapseDamageMult(tier, massBonus, idx);
                float kb = MageSpecConfig.CollapseKnockback(critical);

                foreach (var (col, target) in primaryTargets)
                {
                    HitSpark(col.transform.position, cx, critical);
                    float dmg = DamageCalculator.Roll(atk * dmgMult, critChance, out _);
                    float dir = Mathf.Sign(col.transform.position.x - cx.x);
                    if (Mathf.Approximately(dir, 0f)) dir = playerFacing;
                    // 원본 `hitstop: critical ? CONFIG.hitstop.skill : 0.03`(:2112)
                    target.TakeDamageWithKnockback(dmg, null, dir, kb, critical ? HitFeel.HitstopSkill : HitFeel.HitstopLight);
                }

                // 붕괴 그림(2026-11-08 VFX — 문서 "블랙홀 붕괴 = 기가팩 폭발 중 어울리는 것": 가시 충격 고리를 보라로, 붕괴 반경 크기). 그림만.
                // 원본의 보라 원판·선 고리(`zones.push({ kind: 'gravityBurst' … })`, :2114·:2123)는 2026-11-09 사용자 "블랙홀은 기존 그림은 빼자"로 그리지 않는다.
                VfxPlayer.Spawn(CollapseArtKey(stack, critical), cx, DotScale.Value, ExplosionFps, ExplosionSortingOrder);
                RangeRing.Show(cx, r, GravityRingColor);

                if (critical)
                {
                    float r2 = r * MageSpecConfig.CollapseCriticalRingMult(tier);
                    var ring = RelicFx.QueryCircle(cx, r2);
                    foreach (var col in ring)
                    {
                        if (col == null || !col.CompareTag("Enemy")) continue;
                        if (primarySet.Contains(col)) continue;
                        var tp = TargetParts.Of(col); // 부품 한 번에(2026-12-09 최적화 23번)
                        var protectable = tp.Protectable;
                        if (protectable != null && protectable.IsSpawnProtected) continue;
                        var target = tp.Damageable;
                        if (target == null || target.IsDead) continue;

                        HitSpark(col.transform.position, cx, true);
                        float dmg2 = DamageCalculator.Roll(atk * dmgMult * MageSpecConfig.CollapseCriticalRingDamageMult, critChance, out _);
                        // 원본은 이 2차 링에 kbDir을 지정하지 않는다 — 기본값(플레이어 위치 기준)을 그대로 쓴다(:2120).
                        float dir = Mathf.Sign(col.transform.position.x - playerPos.x);
                        if (Mathf.Approximately(dir, 0f)) dir = playerFacing;
                        target.TakeDamageWithKnockback(dmg2, null, dir, MageSpecConfig.CollapseCriticalRingKnockback, HitFeel.HitstopLight); // 원본 hitstop: 0.03(:2120)
                    }
                    RelicFx.Release(ring);
                    RangeRing.Show(cx, r2, Color.white, RangeRing.Life * 2f); // 임계 2차 범위 — 밝게, 조금 오래(그림만)
                }

                if (well != null) well.Vanish();
            }

            // 원본 shake(5, 0.16)·임계 shake(9, 0.24)(:2128)는 거의 안 느껴져서 키웠다 — 2026-10-28 사용자 "블랙홀 X 눌렀을 때 화면 흔들림 넣어줘".
            // 플레이어가 맞을 때(12)만큼, 임계는 그보다 세게. 화면에선 여기에 HitFeel.ShakeStrength(1.5배)가 더 곱해진다(의도적 편차).
            HitFeel.Shake(anyCritical ? CollapseShakeCriticalPx : CollapseShakePx, anyCritical ? 0.3f : 0.24f);
            RelicAfterCollapse(centers.ConvertAll(c => c.pos), wells.Count, tier);
            return (totalCount, anyCritical, centers.Count);
        }

        /// <summary>
        /// 붕괴 뒤 유물(2026-11-19 테스트 유물):
        /// - 중력 태엽 — 붕괴 자리마다 작은 중력장이 잠깐 남아 끌어당긴 뒤 폭발.
        /// - 압축 특이점 — 중력점 3개 이상을 터뜨렸으면 가운데서 내파가 몇 번 더(0.25초 간격).
        /// </summary>
        static void RelicAfterCollapse(System.Collections.Generic.List<Vector2> centers, int wellCount, int tier)
        {
            // 마법사 세트 5 — 붕괴 뒤 같은 자리에 작은 후속 끌어당김·폭발(공격력 60%)
            if (Relics.CharacterSet5)
                foreach (var c in centers)
                    RelicPullZone.Spawn(c, 1.4f, 0.5f, 8f, 0.6f, RelicFx.Gold, null, VfxKeys.MageCollapseExplosion);
            if (Relics.Rank("gravitySpring") > 0)
            {
                Relics.Proc("gravitySpring");
                float life = Relics.V("gravitySpring", 0), mult = Relics.V("gravitySpring", 1);
                bool gold = Relics.Awakened("gravitySpring");
                foreach (var c in centers)
                {
                    // 블랙홀 그림은 쓰지 않는다 — X로 다 터뜨렸는데 남은 블랙홀처럼 보였다(2026-11-19 사용자). 보라 고리 + 불꽃만.
                    RelicPullZone.Spawn(c, 1.3f, life, 7f, mult, GravityRingColor, null, VfxKeys.MageGravityExplosion);
                    VfxPlayer.Spawn(VfxKeys.MageGravitySparkLarge, c, DotScale.Value, 15f, ExplosionSortingOrder);
                    if (gold) RelicFx.After(life + 0.2f, () => RelicFx.Circle(c, 1.3f, mult * 0.35f, RelicFx.Gold, VfxKeys.MageGravityExplosion));
                }
            }
            if (Relics.Rank("compressedSingularity") > 0 && wellCount >= 3 && centers.Count > 0)
            {
                Relics.Proc("compressedSingularity");
                Vector2 mid = Vector2.zero;
                foreach (var c in centers) mid += c;
                mid /= centers.Count;
                int n = Relics.VI("compressedSingularity", 0);
                float mult = Relics.V("compressedSingularity", 1);
                float r = MageSpecConfig.CollapseRadius(tier, 3) * 0.9f;
                for (int i = 0; i < n; i++)
                    RelicFx.After(0.3f + i * 0.25f, () => RelicFx.Circle(mid, r, mult, GravityRingColor, VfxKeys.MageCollapseExplosion));
                if (Relics.Awakened("compressedSingularity"))
                    RelicFx.After(0.3f + n * 0.25f + 0.2f, () => RelicFx.Circle(mid, r, mult * 0.35f, RelicFx.Gold, VfxKeys.MageCollapseCritical));
            }
        }
    }
}
