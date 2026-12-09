using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Combat;
using ChronoSavior.Core;

namespace ChronoSavior.Characters
{
    /// <summary>
    /// 메카닉이 쏘는 총알 하나. 원본 `projectiles`의 `kind:'bullet'`(project_test.html:2198 생성,
    /// `:3695`~`:3730` 갱신)에 대응한다. 캐릭터의 Z 총알과 레이저 드론의 탄이 같은 종류다.
    ///
    /// 마법사의 마법탄(<see cref="MageProjectile"/>)과 판정 크기·넉백·원소 적용이 전부 다르다:
    /// - 판정: 원본 `rectsOverlap(x-13*size, y-5*size, 26*size, 10*size, ...)`(`:3719`) — 26×10px(0.26×0.10유닛)
    /// - 넉백: `kb: 95`, 방향은 **총알 진행 방향**(`kbDir: sign(w.vx)`, `:3721`)
    /// - `skill: false`라 원소(화상 등)를 묻히지 않는다
    ///
    /// 전문화에 따라 켜지는 것(원본 `gunnerFire` opts / 드론 탄):
    /// - **유도**(`homing`): 목표가 없거나 죽었거나 이미 맞힌 적이면 탐지 거리 안의 가장 가까운(아직 안 맞힌) 적을 새로
    ///   고르고, 속력은 유지한 채 `min(1, dt*turnRate)` 비율로 그쪽으로 방향을 섞는다(`:3696`~`:3712`).
    /// - **충전 스택**(`stackOnHit`): 적중할 때마다 메카닉 스택/부품을 쌓는다(`:3722`). 드론 탄은 0.
    /// </summary>
    public class GunnerBullet : MonoBehaviour
    {
        // 원본 판정 절반 크기(13px, 5px → 0.13, 0.05유닛). size 배수를 곱해 실제 콜라이더를 만든다.
        const float BaseHalfWidth = 0.13f;
        const float BaseHalfHeight = 0.05f;
        /// <summary>원본 `kb: 95`(project_test.html:3721) ÷100.</summary>
        const float HitKnockback = 0.95f;
        /// <summary>원본 `w.seekRange || 420` — 유도탄인데 탐지 거리가 없으면 4.2유닛.</summary>
        const float DefaultSeekRange = 4.2f;
        /// <summary>원본 `w.turnRate || 10`.</summary>
        const float DefaultTurnRate = 10f;

        float damage;
        int pierceLeft;
        float life;
        float knockbackDirSign;
        bool homing;
        float seekRange;
        float turnRate;
        GunnerAttack stackOwner;
        int stackOnHit;
        // 구성은 프리팹(Assets/Prefabs/Combat/GunnerBullet)에 있다(2026-11-05 생성 책임 2-3) — 판정 상자·리지드바디·그림 자식. 크기·속도·색은 쏠 때 넣는다.
        [SerializeField] Rigidbody2D rb;
        [SerializeField] BoxCollider2D box;
        [SerializeField] Transform visualTf;
        [SerializeField] SpriteRenderer visualRenderer;
        [Tooltip("탄 꼬리(TrailRenderer, 기본 꺼짐) — 드론 탄만 켠다(2026-11-10 사용자 D-B '발사 강조형').")]
        [SerializeField] TrailRenderer trail;
        string hitArtKey;
        /// <summary>꼬리(씬 검증·테스트가 읽는다).</summary>
        public TrailRenderer Trail { get => trail; set => trail = value; }
        Collider2D homingTarget;
        readonly HashSet<Collider2D> alreadyHit = new HashSet<Collider2D>();
        // 표적 없이 날아가는 탄이 매 프레임 범위 검색을 하지 않게 — 찾지 못했으면 이만큼 뒤에 다시 찾는다(2026-12-09 렉 최적화 17번).
        // 표적이 죽거나 맞혀서 놓친 그 프레임엔 바로 찾는다. 0.05초 = 탄 속력(약 13유닛/초)으로 0.66유닛.
        public const float RetargetInterval = 0.05f;
        float retargetWait;

        /// <summary>지금 유도 중인 적(테스트·디버그용).</summary>
        public Collider2D HomingTarget => homingTarget;

        /// <summary>
        /// 탄 하나를 쏜다 — 쏘는 쪽(메카닉 무기·드론)이 들고 있는 프리팹을 세우고 이번 발의 값을 넣는다. 프리팹이 없으면 오류(조용히 안 쏘지 않게).
        /// 판정(<see cref="box"/>)과 그림(<see cref="visualTf"/>)을 따로 두는 건 스케일이 이중으로 곱해지는 걸 막으려고(MageProjectile과 같은 이유).
        /// </summary>
        public static GunnerBullet Spawn(GunnerBullet prefab, Vector3 pos, Vector2 velocity, float damage, int pierce, float life,
            float sizeMul, Color color,
            bool homing = false, float seekRange = 0f, float turnRate = 0f,
            GunnerAttack stackOwner = null, int stackOnHit = 0, string artKey = null, bool withTrail = false, string hitArtKey = null)
        {
            if (prefab == null) { Debug.LogError("[GunnerBullet] 탄 프리팹이 없다 — 쏘는 쪽(GunnerAttack)의 bulletPrefab을 확인"); return null; }
            var bullet = Instantiate(prefab, pos, Quaternion.identity); // RunTransient가 붙어 있어 런이 끝나면 사라진다(원본 `projectiles = []`, :4318)
            bullet.name = prefab.name; // "(Clone)" 없이 — 계층 창·디버그에서 종류 이름 그대로
            bullet.ShowArt(artKey, sizeMul, color);
            bullet.box.size = new Vector2(BaseHalfWidth * 2f * sizeMul, BaseHalfHeight * 2f * sizeMul);
            bullet.rb.linearVelocity = velocity;
            bullet.damage = damage;
            bullet.pierceLeft = pierce;
            bullet.life = life;
            bullet.knockbackDirSign = velocity.x >= 0f ? 1f : -1f; // 원본 kbDir: sign(w.vx)
            bullet.homing = homing;
            bullet.seekRange = seekRange > 0f ? seekRange : DefaultSeekRange;
            bullet.turnRate = turnRate > 0f ? turnRate : DefaultTurnRate;
            bullet.stackOwner = stackOwner;
            bullet.stackOnHit = stackOnHit;
            bullet.OrientVisual(velocity);
            bullet.hitArtKey = hitArtKey;
            if (bullet.trail != null)
            {
                bullet.trail.Clear(); // 이전 위치에서 꼬리가 끌려오지 않게
                bullet.trail.emitting = withTrail;
                bullet.trail.enabled = withTrail;
            }
            return bullet;
        }

        /// <summary>탄 그림 재생 속도.</summary>
        public const float ArtFps = 15f;
        /// <summary>적중 그림 재생 속도·정렬(폭발·착탄 줄).</summary>
        public const float HitArtFps = 30f;
        public const int HitArtSortingOrder = 4;

        /// <summary>
        /// 탄 그림 — 그림 키가 있고 그림이 들어와 있으면(2026-11-08 VFX: 드론 탄 = Projectiles Pack 4 `energy_pellet`, 팀원 문서) 공통 도트 배율로
        /// 되풀이한다. 아니면 예전처럼 원을 판정 크기로 늘려 색칠한다. 판정 상자는 어느 쪽이든 그대로.
        /// </summary>
        void ShowArt(string artKey, float sizeMul, Color color)
        {
            var frames = artKey != null ? VfxFrames.Get(artKey) : System.Array.Empty<Sprite>();
            if (frames.Length == 0)
            {
                visualTf.localScale = new Vector3(BaseHalfWidth * 2f * sizeMul, BaseHalfHeight * 2f * sizeMul, 1f);
                visualRenderer.color = color;
                return;
            }
            visualTf.localScale = Vector3.one * DotScale.Value; // 모든 그림 같은 도트 크기(2026-11-09) — 판정 상자와 따로
            visualRenderer.gameObject.AddComponent<VfxPlayer>().Play(frames, ArtFps, true, 0f, Color.white);
        }

        void Update()
        {
            if (homing) Steer(Time.deltaTime);

            // 원본 `w.t >= w.life || w.x < -60 || w.x > mapW + 60`(project_test.html:3729).
            life -= Time.deltaTime;
            if (life <= 0f
                || transform.position.x < FieldBounds.MinX - 0.6f
                || transform.position.x > FieldBounds.MaxX + 0.6f)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>원본 유도(`:3696`~`:3712`) — 속력은 그대로 두고 방향만 목표 쪽으로 섞는다.</summary>
        void Steer(float dt)
        {
            if (rb == null) return;
            if (!GunnerTargets.TryMake(homingTarget, out _) || alreadyHit.Contains(homingTarget))
            {
                bool hadTarget = homingTarget != null;
                homingTarget = null;
                if (!hadTarget && retargetWait > 0f)
                {
                    retargetWait -= dt; // 방금 찾았는데 없었다 — 잠깐 쉬고 다시(다 쉬었으면 이 프레임에 바로 찾는다)
                    if (retargetWait > 0f) return;
                }
                float bestD = seekRange;
                Vector2 pos = transform.position;
                var found = GunnerTargets.Query(pos, seekRange + GunnerTargets.QueryMargin); // 빌린 목록 — 끝나면 돌려준다(2026-12-09 최적화 16번)
                foreach (var e in found)
                {
                    if (alreadyHit.Contains(e.collider)) continue;
                    float d = Vector2.Distance(e.center, pos);
                    if (d < bestD) { bestD = d; homingTarget = e.collider; }
                }
                GunnerTargets.Release(found);
                retargetWait = homingTarget == null ? RetargetInterval : 0f;
            }
            if (!GunnerTargets.TryMake(homingTarget, out var t)) return;

            Vector2 v = rb.linearVelocity;
            Vector2 to = t.center - (Vector2)transform.position;
            float len = to.magnitude;
            if (len == 0f) len = 1f;
            float sp = v.magnitude;
            if (sp == 0f) sp = 13.2f; // 원본 `|| 1320`
            float steer = Mathf.Min(1f, dt * turnRate);
            rb.linearVelocity = Vector2.Lerp(v, to / len * sp, steer);
            OrientVisual(rb.linearVelocity);
        }

        /// <summary>
        /// **그림만** 진행 방향으로 돌린다. 판정 상자(루트의 BoxCollider2D)는 돌리지 않는다 — 원본 판정이
        /// 진행 방향과 무관한 축 정렬 사각형(`rectsOverlap(x-13*size, y-5*size, 26*size, 10*size)`)이라서다.
        /// </summary>
        void OrientVisual(Vector2 v)
        {
            if (visualTf == null || v.sqrMagnitude < 1e-6f) return;
            visualTf.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            // 관통을 다 쓴 총알은 Destroy가 프레임 끝에야 반영돼서, 같은 물리 스텝에 겹친 다른 적의
            // 트리거가 한 번 더 들어올 수 있다 — 원본은 적중 즉시 remove라 추가 적중이 없다.
            if (pierceLeft <= 0) return;
            if (!other.CompareTag("Enemy")) return;
            // 원본은 스폰 무적 대상을 hitSet에 아예 안 넣는다 — 관통도 안 깎이고 무적이 풀리면 다시 걸린다.
            var tp = TargetParts.Of(other); // 부품 한 번에(2026-12-09 최적화 23번)
            var protectable = tp.Protectable;
            if (protectable != null && protectable.IsSpawnProtected) return;
            // 죽은 적은 건너뛴다 — 관통도 충전 스택도 안 쓴다(원본 `if (e.dead || e.spawnInvuln > 0) continue`, 2026-11-07).
            var target = tp.Damageable;
            if (target == null || target.IsDead) return;
            if (!alreadyHit.Add(other)) return;

            // 치명타·±10% 난수는 적중할 때마다 새로 굴린다(원본 dealDamage).
            float critChance = PlayerStatCalculator.ComputeCritChance(ProfileService.Current);
            float dmg = DamageCalculator.Roll(damage, critChance, out _);
            // 넉백 방향은 **지금** 진행 방향(유도탄은 휘면서 바뀐다) — 원본 `kbDir: Math.sign(w.vx)`.
            if (rb != null && Mathf.Abs(rb.linearVelocity.x) > 1e-4f)
                knockbackDirSign = rb.linearVelocity.x > 0f ? 1f : -1f;
            // 드론 탄은 레이저 갈래 시그니처(X) — 공용 처치 유물이 이 처치를 센다(2026-11-22). Z 총알은 아니다.
            bool droneShot = hitArtKey == VfxKeys.MechanicDroneHit;
            if (droneShot) dmg *= GunnerRelics.ConsumeArmedMult() * GunnerRelics.OverloadDamageMult; // 드론 탄도 시그니처 — 세트 3·5
            using (new Relics.SignatureScope(droneShot))
                target.TakeDamageWithKnockback(dmg, null, knockbackDirSign, HitKnockback, HitFeel.HitstopNone); // 원본 noHitstop(:3721)
            if (stackOwner != null) GunnerRelics.OnZHit(); // 잔탄 포켓 — Z 총알 적중(2026-11-22)
            if (droneShot && target.IsDead) GunnerRelics.OnLaserKill(other.bounds.center); // 편지 — 드론 탄 처치도 센다(2026-11-24)

            // 원본 `if (w.stackOnHit) addGunnerStack(w.stackOnHit)`(:3722) — 갈래가 없으면 AddStack이 무시한다.
            if (stackOnHit > 0 && stackOwner != null) stackOwner.AddStack(stackOnHit);

            // 원본 `w.pierceLeft--; if (w.pierceLeft <= 0) remove = true;`(project_test.html:3723-3725).
            // 적중 그림(드론 탄 — 파란 불꽃, 2026-11-10 D-B). 진행 방향으로 돌린다.
            if (hitArtKey != null)
            {
                var spark = VfxPlayer.Spawn(hitArtKey, transform.position, DotScale.Value, HitArtFps, HitArtSortingOrder);
                if (spark != null && rb != null && rb.linearVelocity.sqrMagnitude > 1e-6f)
                    spark.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg);
            }

            pierceLeft--;
            if (pierceLeft <= 0) Destroy(gameObject);
        }
    }
}
