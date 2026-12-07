using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ChronoSavior.Combat;
using ChronoSavior.Core;
using ChronoSavior.Enemies;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 몹이 죽는 그림(2026-12-02) — 원본 `killEnemy`의 영혼 입자·흰 파편(project_test.html:1845·:1846) +
/// 기획자 요청 '천천히 사라짐'(의도적 편차, 몸 그림만 복사한 시체가 0.4초 동안 흐려진다).
/// 몹 오브젝트 자체는 예전처럼 바로 지워지는지(판정·몹 수가 그대로인지)도 같이 본다.
/// </summary>
public class EnemyDeathVfxTests
{
    /// <summary>자기 사망 연출을 하는 몹(1·2지역 보스) 흉내 — 바로 지우기만 한다.</summary>
    class FakeDeathAnimated : MonoBehaviour, IDeathAnimated
    {
        public bool Played;
        public void PlayDeathAndDestroy() { Played = true; Destroy(gameObject); }
    }

    [SetUp]
    public void Setup()
    {
        CombatModifiers.Reset();
        CombatEvents.Reset(); RunEvents.Reset();
        RunState.Reset();
        ProfileService.Reset();
        // 다른 테스트가 죽인 몹의 그림이 아직 남아 있으면 엉뚱한 걸 찾는다
        foreach (var v in Object.FindObjectsByType<EnemyDeathVfx>(FindObjectsSortMode.None)) Object.DestroyImmediate(v.gameObject);
    }

    [TearDown]
    public void Cleanup()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            if (go != null && (go.name.StartsWith("Test") || go.name == "EnemyDeathVfx")) Object.DestroyImmediate(go);
    }

    static EnemyHealth NewEnemy(Vector3 pos, bool deathAnimated = false)
    {
        var go = new GameObject("TestEnemy");
        go.tag = "Enemy";
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = VfxDots.DotSprite();
        go.AddComponent<CircleCollider2D>().radius = 0.3f;
        var move = go.AddComponent<EnemyMove>();
        var health = go.AddComponent<EnemyHealth>();
        if (deathAnimated) go.AddComponent<FakeDeathAnimated>();
        typeof(EnemyMove).GetField("spawnProtectTimer", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(move, 0f);
        go.GetComponent<Rigidbody2D>().gravityScale = 0f;
        return health;
    }

    static EnemyDeathVfx FindVfx() => Object.FindFirstObjectByType<EnemyDeathVfx>();

    [UnityTest]
    public IEnumerator Kill_EnemyGoesAtOnce_CorpseFadesAndSoulsRise_ThenAllGone()
    {
        var e = NewEnemy(new Vector3(4f, 1f, 0f));
        e.SetSoulColor(EnemyHealth.FlyerSoulColor);
        var go = e.gameObject;
        yield return null;
        Vector3 deathPos = go.transform.position; // 한 프레임 사이 배회로 조금 움직였을 수 있다(프레임 길이마다 달라 4.02 등)
        e.TakeDamage(9999f, null);
        Assert.IsTrue(e.IsDead, "죽었다");
        yield return null;
        Assert.IsTrue(go == null, "몹 자체는 예전처럼 바로 지워진다(판정·몹 수 그대로)");

        var vfx = FindVfx();
        Assert.IsNotNull(vfx, "죽은 자리에 그림이 남는다");
        Assert.IsNotNull(vfx.Corpse, "시체 그림");
        Assert.AreEqual(deathPos, vfx.Corpse.transform.position, "죽은 자리 그대로");
        Assert.Greater(vfx.VisibleParticles, 0, "입자가 터졌다");
        Assert.LessOrEqual(vfx.VisibleParticles, EnemyDeathVfx.SoulCount + EnemyDeathVfx.ShardCount);
        Assert.AreEqual(0, vfx.GetComponentsInChildren<Collider2D>().Length, "그림에는 판정이 없다");

        float a0 = vfx.Corpse.color.a;
        yield return new WaitForSeconds(EnemyDeathVfx.FadeTime / 2f);
        Assert.Less(vfx.Corpse.color.a, a0, "흐려지는 중");
        Assert.Greater(vfx.Corpse.color.a, 0f, "아직 다 안 사라졌다 — 뿅 하고 없어지지 않는다");

        yield return new WaitForSeconds(1.0f); // 입자 최대 수명 0.9초
        Assert.IsTrue(FindVfx() == null, "다 끝나면 그림도 스스로 지워진다");
    }

    [UnityTest]
    public IEnumerator SoulParticles_UseSoulColor()
    {
        var e = NewEnemy(new Vector3(4f, 1f, 0f));
        e.SetSoulColor(EnemyHealth.BruteSoulColor);
        yield return null;
        e.TakeDamage(9999f, null);
        var vfx = FindVfx();
        int soul = 0, white = 0;
        foreach (var sr in vfx.GetComponentsInChildren<SpriteRenderer>())
        {
            if (sr.name != "Particle") continue;
            var c = sr.color;
            if (Mathf.Approximately(c.r, EnemyHealth.BruteSoulColor.r) && Mathf.Approximately(c.b, EnemyHealth.BruteSoulColor.b) && c.g < 0.9f) soul++;
            else if (c.r > 0.99f && c.g > 0.99f && c.b > 0.99f) white++;
        }
        Assert.AreEqual(EnemyDeathVfx.SoulCount, soul, "영혼 12개(원본 :1845)");
        Assert.AreEqual(EnemyDeathVfx.ShardCount, white, "흰 파편 6개(원본 :1846)");
    }

    [UnityTest]
    public IEnumerator DeathAnimatedEnemy_GetsSoulsButNoCorpse()
    {
        var e = NewEnemy(new Vector3(4f, 1f, 0f), deathAnimated: true);
        var fake = e.GetComponent<FakeDeathAnimated>();
        yield return null;
        e.TakeDamage(9999f, null);
        Assert.IsTrue(fake.Played, "자기 사망 연출에 맡긴다");
        var vfx = FindVfx();
        Assert.IsNotNull(vfx);
        Assert.IsNull(vfx.Corpse, "자기 사망 그림이 있는 몹은 시체를 따로 안 남긴다");
        Assert.Greater(vfx.VisibleParticles, 0);
    }

    [Test]
    public void SoulColorFor_MatchesOriginalEnemyColors()
    {
        Assert.AreEqual(EnemyHealth.FlyerSoulColor, EnemyHealth.SoulColorFor(EnemyType.Flyer));
        Assert.AreEqual(EnemyHealth.BruteSoulColor, EnemyHealth.SoulColorFor(EnemyType.Brute));
        Assert.AreEqual(EnemyHealth.DefaultSoulColor, EnemyHealth.SoulColorFor(EnemyType.Grunt));
        Assert.AreEqual(EnemyHealth.DefaultSoulColor, EnemyHealth.SoulColorFor(EnemyType.Charger), "목록에 없는 종류는 고블린 색(원본 || ENEMY_COLORS.oni)");
    }
}
}
