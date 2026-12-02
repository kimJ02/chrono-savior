using System.Collections.Generic;
using UnityEngine;

namespace ChronoSavior.Combat
{
    /// <summary>
    /// 몹이 죽는 순간의 그림(2026-12-02, 기획자 "죽자마자 뿅 사라지지 말고 천천히") — 그림만, 판정 없음.
    ///
    /// 1. **영혼 입자 + 흰 파편** — 원본 `killEnemy`의
    ///    `burst(e.x, e.y - e.h/2, boss ? 40 : 12, e.colors.soul, { spd: boss ? 260 : 150, rise: true, life: 0.9, size: 5 })`와
    ///    `burst(…, 6, '#ffffff', { spd: 260, size: 3, life: 0.3 })`(project_test.html:1845·:1846), 움직임은 `burst`·`updateParticles`(:1599·:1611),
    ///    그리기는 `drawParticles`(:5404 — 수명에 따라 작아지며 흐려진다) 그대로. px 값은 ÷100, 원본 y는 아래가 +라 부호를 뒤집었다.
    /// 2. **시체가 천천히 사라짐** — 몹 오브젝트는 원본처럼 그 자리에서 바로 지우고(판정·보상·몹 수는 그대로), 몸 그림만 복사한
    ///    '시체'가 남아 <see cref="FadeTime"/> 동안 투명해진다. 처음엔 피격 때와 같은 흰빛이 덮였다가 빠진다.
    ///
    /// > **의도적 편차 — 시체 페이드**: 원본은 죽으면 몸이 즉시 사라지고 입자만 남는다. 기획자 요청으로 몸이 0.4초 동안 흐려진다.
    /// </summary>
    public class EnemyDeathVfx : MonoBehaviour
    {
        /// <summary>시체가 다 사라지는 시간(초).</summary>
        public const float FadeTime = 0.4f;
        /// <summary>처음 덮는 흰빛 세기와 빠지는 속도 — 피격 깜빡임(`EnemyHealth.flashStrength` 0.75, `flashDecay` 6)과 같다.</summary>
        public const float FlashStart = 0.75f, FlashDecay = 6f;
        /// <summary>입자는 몸 앞(폭발·착탄 그림과 같은 층, `CLAUDE.md` 정렬 표).</summary>
        public const int ParticleSortingOrder = 4;

        // 원본 burst 값(px → 유닛 ÷100)
        public const int SoulCount = 12, SoulCountBoss = 40, ShardCount = 6;
        const float SoulSpeed = 1.5f, SoulSpeedBoss = 2.6f, ShardSpeed = 2.6f;
        const float SoulLife = 0.9f, ShardLife = 0.3f, MinLife = 0.3f;
        const float SoulSize = 5f, ShardSize = 3f, MinSize = 2f;  // 원본 반지름 px(1280판)
        const float RiseAccel = 2.6f;   // rise: vy -= 260·dt
        const float Gravity = 6f;       // 기본 g 600
        /// <summary>점 한 칸(도트 배율 2 = 그림 2px)의 유닛 크기 — `VfxDots.DotSprite`(4px, PPU 128)와 같다.</summary>
        const float DotUnit = 4f / 128f;

        struct Particle { public SpriteRenderer sr; public Vector2 pos, vel; public float accelY, t, life, size; public Color color; }
        readonly List<Particle> particles = new List<Particle>();

        SpriteRenderer corpse, corpseFlash;
        Color corpseColor;
        float fadeT;
        bool fading;

        /// <summary>
        /// 죽은 몸 그림 자리에서 입자를 터뜨리고, <paramref name="fadeBody"/>면 시체를 남겨 흐려지게 한다.
        /// 몸 그림이 자기 사망 연출을 하는 몹(`IDeathAnimated` — 1·2지역 보스)은 입자만(<paramref name="fadeBody"/> = false).
        /// </summary>
        /// <param name="center">몸 가운데(원본 `e.y - e.h/2`).</param>
        /// <param name="flashMaterial">흰빛을 몸 모양으로 덮는 머티리얼(`EnemyHealth.FlashMaterial`) — 없으면 흰빛 없이 흐려지기만.</param>
        public static EnemyDeathVfx Play(SpriteRenderer body, Vector2 center, Color soulColor, bool boss, bool fadeBody, Material flashMaterial)
        {
            var go = new GameObject("EnemyDeathVfx");
            go.transform.position = center;
            var vfx = go.AddComponent<EnemyDeathVfx>();
            vfx.Burst(boss ? SoulCountBoss : SoulCount, soulColor, boss ? SoulSpeedBoss : SoulSpeed, SoulLife, SoulSize, rise: true);
            vfx.Burst(ShardCount, Color.white, ShardSpeed, ShardLife, ShardSize, rise: false);
            if (fadeBody && body != null && body.sprite != null) vfx.MakeCorpse(body, flashMaterial);
            return vfx;
        }

        /// <summary>시체 그림(테스트용 — 없으면 null).</summary>
        public SpriteRenderer Corpse => corpse;
        /// <summary>아직 보이는 입자 수(테스트용).</summary>
        public int VisibleParticles { get { int n = 0; foreach (var p in particles) if (p.sr.enabled) n++; return n; } }

        void MakeCorpse(SpriteRenderer body, Material flashMaterial)
        {
            var t = body.transform;
            var c = new GameObject("Corpse");
            c.transform.SetPositionAndRotation(t.position, t.rotation);
            c.transform.localScale = t.lossyScale;
            c.transform.SetParent(transform, true);
            corpse = c.AddComponent<SpriteRenderer>();
            corpse.sprite = body.sprite;
            corpse.flipX = body.flipX;
            corpse.flipY = body.flipY;
            corpse.sharedMaterial = body.sharedMaterial;
            corpse.sortingLayerID = body.sortingLayerID;
            corpse.sortingOrder = body.sortingOrder;
            corpseColor = body.color;
            corpse.color = corpseColor;

            if (flashMaterial != null)
            {
                var f = new GameObject("CorpseFlash");
                f.transform.SetParent(c.transform, false);
                corpseFlash = f.AddComponent<SpriteRenderer>();
                corpseFlash.sprite = body.sprite;
                corpseFlash.flipX = body.flipX;
                corpseFlash.flipY = body.flipY;
                corpseFlash.sharedMaterial = flashMaterial;
                corpseFlash.sortingLayerID = body.sortingLayerID;
                corpseFlash.sortingOrder = body.sortingOrder + 1; // 피격 깜빡임과 같은 몸 바로 앞
                corpseFlash.color = new Color(1f, 1f, 1f, FlashStart);
            }
            fading = true;
        }

        void Burst(int n, Color color, float spd, float life, float size, bool rise)
        {
            for (int i = 0; i < n; i++)
            {
                var go = new GameObject("Particle", typeof(SpriteRenderer));
                go.transform.SetParent(transform, false);
                var sr = go.GetComponent<SpriteRenderer>();
                sr.sprite = VfxDots.DotSprite();
                sr.sortingOrder = ParticleSortingOrder;
                sr.color = color;
                particles.Add(new Particle
                {
                    sr = sr,
                    pos = Vector2.zero,
                    // 원본 vx = rand(-1,1)·spd, vy = rand(-1.2,0.5)·spd(아래가 +) → 위가 +로 뒤집으면 rand(-0.5,1.2)
                    vel = new Vector2(Random.Range(-1f, 1f) * spd, Random.Range(-0.5f, 1.2f) * spd),
                    accelY = rise ? RiseAccel : -Gravity,
                    t = 0f,
                    life = Random.Range(MinLife, life),
                    size = Random.Range(MinSize, size),
                    color = color,
                });
            }
            Step(0f);
        }

        void Update() => Step(Time.deltaTime); // 게임 시간 — 히트스톱·일시정지 땐 같이 멈춘다

        void Step(float dt)
        {
            bool any = false;
            for (int i = 0; i < particles.Count; i++)
            {
                var p = particles[i];
                if (!p.sr.enabled) continue;
                p.t += dt;
                if (p.t >= p.life) { p.sr.enabled = false; particles[i] = p; continue; }
                p.vel.y += p.accelY * dt;
                p.pos += p.vel * dt;
                float a = Mathf.Clamp01(1f - p.t / p.life);
                // 원본 반지름 size·a + 0.5(px, 1280판) → 지름(유닛)을 점 칸 수로 맞춘다(도트가 반 칸으로 깨지지 않게)
                float diameter = 2f * (p.size * a + 0.5f) / 100f;
                float cells = Mathf.Max(1f, Mathf.Round(diameter / DotUnit));
                p.sr.transform.localPosition = p.pos;
                p.sr.transform.localScale = new Vector3(cells, cells, 1f);
                p.sr.color = new Color(p.color.r, p.color.g, p.color.b, p.color.a * a);
                particles[i] = p;
                any = true;
            }

            if (fading)
            {
                fadeT += dt;
                float k = Mathf.Clamp01(fadeT / FadeTime);
                corpse.color = new Color(corpseColor.r, corpseColor.g, corpseColor.b, corpseColor.a * (1f - k));
                if (corpseFlash != null)
                    corpseFlash.color = new Color(1f, 1f, 1f, Mathf.Max(0f, FlashStart - FlashDecay * FlashStart * fadeT) * (1f - k));
                if (k >= 1f) { fading = false; corpse.enabled = false; if (corpseFlash != null) corpseFlash.enabled = false; }
                else any = true;
            }

            if (!any && dt > 0f) Destroy(gameObject);
        }
    }
}
