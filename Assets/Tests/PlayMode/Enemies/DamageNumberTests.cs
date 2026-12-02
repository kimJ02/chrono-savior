using System.Collections;
using System.Collections.Generic;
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
/// 몹 피해 숫자(2026-12-02) — 원본 `dealDamage`의 `popDmg(e.x, e.y - e.h - 6, fmtNum(dmg), 색, 크기)`(project_test.html:1680).
/// 맞으면 실제로 깎인 피해(대상 배수·반올림 뒤)를 머리 위에 띄워 달라고 알리는지, 색·크기가 일반/치명타/화상 틱으로 갈리는지 본다.
/// 화면에 그리는 쪽(HUD)은 `PixelUiTests`.
/// </summary>
public class DamageNumberTests
{
    struct Req { public Vector2 pos; public string text; public Color color; public int size; }
    readonly List<Req> reqs = new List<Req>();

    [SetUp]
    public void Setup()
    {
        CombatModifiers.Reset();
        CombatEvents.Reset(); RunEvents.Reset();
        RunState.Reset();
        ProfileService.Reset();
        reqs.Clear();
        CombatEvents.PopupRequested += (pos, text, color, size) => reqs.Add(new Req { pos = pos, text = text, color = color, size = size });
    }

    [TearDown]
    public void Cleanup()
    {
        CombatEvents.Reset();
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            if (go != null && go.name.StartsWith("Test")) Object.DestroyImmediate(go);
    }

    static EnemyHealth NewEnemy(Vector3 pos, bool spawnProtected = false)
    {
        var go = new GameObject("TestEnemy");
        go.tag = "Enemy";
        go.transform.position = pos;
        go.AddComponent<SpriteRenderer>();
        go.AddComponent<CircleCollider2D>().radius = 0.3f;
        var move = go.AddComponent<EnemyMove>();
        var health = go.AddComponent<EnemyHealth>();
        if (!spawnProtected)
            typeof(EnemyMove).GetField("spawnProtectTimer", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(move, 0f);
        go.GetComponent<Rigidbody2D>().gravityScale = 0f;
        return health;
    }

    [UnityTest]
    public IEnumerator Hit_PopsWhiteNumber_OfDamageActuallyDealt_AboveHead()
    {
        var e = NewEnemy(new Vector3(3f, 1f, 0f));
        yield return null;
        e.TakeDamage(9.4f, null);

        Assert.AreEqual(1, reqs.Count, "한 번 맞으면 숫자 하나");
        Assert.AreEqual("9", reqs[0].text, "반올림해 실제로 깎인 피해(원본 max(1, round))");
        Assert.AreEqual(e.MaxHp - 9f, e.CurrentHp, 0.001f);
        Assert.AreEqual(EnemyHealth.DamageNumberColor, reqs[0].color);
        Assert.AreEqual(EnemyHealth.DamageNumberSize, reqs[0].size);
        float top = e.GetComponent<Collider2D>().bounds.max.y;
        Assert.AreEqual(top + EnemyHealth.DamageNumberHeadGap, reqs[0].pos.y, 0.001f, "판정 맨 위 + 6px(원본 e.y - e.h - 6)");
        Assert.AreEqual(3f, reqs[0].pos.x, 0.001f);
    }

    [UnityTest]
    public IEnumerator CritRoll_PopsBigOrangeNumber_NormalRollStaysWhite()
    {
        var e = NewEnemy(new Vector3(3f, 1f, 0f));
        yield return null;

        float crit = DamageCalculator.Roll(5f, 1f, out bool isCrit);
        Assert.IsTrue(isCrit);
        e.TakeDamage(crit, null);
        Assert.AreEqual(EnemyHealth.CritNumberColor, reqs[0].color, "치명타는 주황('#ffb340')");
        Assert.AreEqual(EnemyHealth.CritNumberSize, reqs[0].size, "치명타는 크게(원본 27)");

        // 치명타 기억은 한 번만 쓴다 — 같은 값을 다시 받아도 흰 숫자
        e.TakeDamage(crit, null);
        Assert.AreEqual(EnemyHealth.DamageNumberColor, reqs[1].color, "같은 값이 두 번 치명타로 보이면 안 된다");

        float normal = DamageCalculator.Roll(5f, 0f, out bool notCrit);
        Assert.IsFalse(notCrit);
        e.TakeDamage(normal, null);
        Assert.AreEqual(EnemyHealth.DamageNumberColor, reqs[2].color);
        Assert.AreEqual(EnemyHealth.DamageNumberSize, reqs[2].size);
    }

    [UnityTest]
    public IEnumerator BurnTick_PopsSmallGreenNumber()
    {
        var e = NewEnemy(new Vector3(3f, 1f, 0f));
        yield return null;
        e.ApplyBurn(3);
        float wait = e.burnTickInterval + 0.1f;
        for (float t = 0f; t < wait && reqs.Count == 0; t += Time.deltaTime) yield return null;

        Assert.IsTrue(reqs.Count > 0, "화상 틱 숫자가 떴다");
        Assert.AreEqual(EnemyHealth.BurnTickNumberColor, reqs[0].color, "화상 틱은 초록('#8ef08a', 원본 :1735)");
        Assert.AreEqual(EnemyHealth.BurnTickNumberSize, reqs[0].size);
    }

    [UnityTest]
    public IEnumerator SpawnProtected_NoNumber()
    {
        var e = NewEnemy(new Vector3(3f, 1f, 0f), spawnProtected: true);
        yield return null;
        e.TakeDamage(9f, null);
        Assert.AreEqual(0, reqs.Count, "무적이라 피해가 안 들어가면 숫자도 없다(원본은 :1659에서 popDmg 전에 돌아간다)");
    }

    [Test]
    public void NumberFormat_MatchesOriginalFmtNum()
    {
        Assert.AreEqual("9", NumberFormat.Short(9.9));
        Assert.AreEqual("9999", NumberFormat.Short(9999));
        Assert.AreEqual("12.3K", NumberFormat.Short(12345));
        Assert.AreEqual("123K", NumberFormat.Short(123456));
        Assert.AreEqual("1.23M", NumberFormat.Short(1234567));
    }
}
}
