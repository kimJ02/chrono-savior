using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ChronoSavior.Core;
using ChronoSavior.Enemies;
using ChronoSavior.Systems;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 몹의 때리는 판정(몸통 접촉 피해)을 맞는 판정(몸 원)과 따로 — `Enemies/EnemyContactBox`(2026-12-08 사용자 "피격과 타격 분리").
/// 비워 두면 예전과 같고(몸 원), 종류 데이터(`EnemyData.contactSize`·`contactOffset`)를 넣으면 상자로, 보는 쪽으로 뒤집힌다.
/// </summary>
public class EnemyContactBoxTests
{
    static readonly Vector2 PlayerExt = new Vector2(0.25f, 0.25f); // 플레이어 판정(반지름 0.25)

    [TearDown]
    public void Teardown()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (go != null && go.transform.parent == null && go.name.StartsWith("TestContact")) Object.DestroyImmediate(go);
        RunState.Reset(); ProfileService.Reset(); CombatModifiers.Reset();
    }

#if UNITY_EDITOR
    static EnemyData GruntData()
    {
        var catalog = UnityEditor.AssetDatabase.LoadAssetAtPath<MonsterCatalog>("Assets/Data/Enemies/MonsterCatalog.asset");
        foreach (var d in catalog.types)
            if (d != null && d.type == EnemyType.Grunt) return Object.Instantiate(d); // 복제 — 진짜 에셋은 안 건드린다
        Assert.Fail("고블린 데이터가 없다");
        return null;
    }

    static (GameObject go, EnemyContactBox box, EnemyMove move) Spawn(EnemyData data, bool elite = false)
    {
        RunState.Begin(1, RunMode.Normal);
        var go = Object.Instantiate(data.prefab, new Vector3(5f, 5f, 0f), Quaternion.identity);
        go.name = "TestContact_" + data.type;
        go.GetComponent<Rigidbody2D>().simulated = false; // 떨어지지 않게 — 판정 모양만 잰다
        EnemySetup.Apply(go, data, allowElite: elite, eliteChance: elite ? 1f : 0f, shapeSprite: null);
        return (go, go.GetComponent<EnemyContactBox>(), go.GetComponent<EnemyMove>());
    }

    [Test]
    public void EveryEnemyPrefab_HasTheBox_ExceptBrokenGoddessWithItsOwnShape()
    {
        foreach (var guid in UnityEditor.AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/Enemies" }))
        {
            var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            var go = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.AreEqual(1, go.GetComponents<IEnemyContactArea>().Length, $"{path}: 때리는 판정은 하나여야 한다");
            bool goddess = go.GetComponent<BrokenGoddessBoss>() != null;
            Assert.AreEqual(!goddess, go.GetComponent<EnemyContactBox>() != null, $"{path}: 여신상만 빼고 EnemyContactBox가 있어야 한다");
        }
    }

    [Test]
    public void EmptyBox_KeepsTheOldBodyCircle()
    {
        var (go, box, move) = Spawn(GruntData());
        Assert.IsFalse(box.HasBox, "데이터가 비면 상자도 빈다");
        Vector2 c = go.transform.position;
        float reach = move.WorldRadius + PlayerExt.x;
        Assert.IsTrue(box.ContactOverlaps(c + new Vector2(reach - 0.02f, 0f), PlayerExt));
        Assert.IsFalse(box.ContactOverlaps(c + new Vector2(reach + 0.02f, 0f), PlayerExt));
        Vector2 diag = new Vector2(1f, 1f).normalized;
        Assert.IsTrue(box.ContactOverlaps(c + diag * (reach - 0.02f), PlayerExt), "대각선도 예전처럼 원");
        Assert.IsFalse(box.ContactOverlaps(c + diag * (reach + 0.02f), PlayerExt), "대각선도 예전처럼 원(상자 모서리 아님)");
    }

    [Test]
    public void BoxFromData_IsSeparateFromTheHurtCircle_AndFlipsWithFacing()
    {
        var data = GruntData();
        data.contactSize = new Vector2(0.4f, 0.6f);
        data.contactOffset = new Vector2(0.1f, 0f);
        var (go, box, move) = Spawn(data);
        Assert.AreEqual(data.contactSize, box.Size);
        Assert.AreEqual(data.colliderRadius, move.WorldRadius, 1e-4f, "맞는 판정(몸 원)은 그대로");

        Vector2 c = go.transform.position;
        float front = 0.1f + 0.2f + PlayerExt.x; // 앞쪽 끝까지 닿는 거리
        float back = -0.1f + 0.2f + PlayerExt.x; // 뒤쪽
        move.SetDirection(1);
        Assert.IsTrue(box.ContactOverlaps(c + new Vector2(front - 0.02f, 0f), PlayerExt), "오른쪽을 볼 때 앞(오른쪽)");
        Assert.IsFalse(box.ContactOverlaps(c + new Vector2(front + 0.02f, 0f), PlayerExt));
        Assert.IsFalse(box.ContactOverlaps(c + new Vector2(-(back + 0.02f), 0f), PlayerExt), "뒤는 더 짧다");
        Assert.IsFalse(box.ContactOverlaps(c + new Vector2(move.WorldRadius + PlayerExt.x - 0.02f, 0.3f + PlayerExt.y + 0.02f), PlayerExt),
            "몸 원이면 맞던 자리라도 상자 밖이면 안 맞는다");

        move.SetDirection(-1);
        Assert.IsTrue(box.ContactOverlaps(c + new Vector2(-(front - 0.02f), 0f), PlayerExt), "왼쪽을 보면 앞이 왼쪽");
        Assert.IsFalse(box.ContactOverlaps(c + new Vector2(back + 0.02f, 0f), PlayerExt));
    }

    [Test]
    public void Elite_ScalesTheBoxLikeTheHitCircle()
    {
        var data = GruntData();
        data.contactSize = new Vector2(0.4f, 0.6f);
        data.contactOffset = new Vector2(0.1f, 0.05f);
        var (_, box, _) = Spawn(data, elite: true);
        Assert.AreEqual(0.4f * DifficultyScalingConfig.EliteScale, box.Size.x, 1e-4f);
        Assert.AreEqual(0.6f * DifficultyScalingConfig.EliteScale, box.Size.y, 1e-4f);
        Assert.AreEqual(0.1f * DifficultyScalingConfig.EliteScale, box.Offset.x, 1e-4f);
    }

    /// <summary>실제 접촉 피해(`EnemyMove`)가 상자를 쓴다 — 몸 원 안이지만 상자 밖이면 안 맞고, 상자 안이면 맞는다.</summary>
    [UnityTest]
    public IEnumerator EnemyMove_DealsContactDamage_ByTheBox()
    {
        var data = GruntData();
        data.contactSize = new Vector2(0.2f, 0.2f); // 몸 원(반지름 0.5)보다 훨씬 작게
        var (go, _, move) = Spawn(data);
        var target = new GameObject("TestContactTarget");
        target.AddComponent<BoxCollider2D>().size = PlayerExt * 2f;
        var dummy = target.AddComponent<Dummy>();
        move.Target = target.transform;

        target.transform.position = go.transform.position + new Vector3(0f, 0.6f, 0f); // 원(0.5+0.25=0.75) 안, 상자(0.1+0.25=0.35) 밖
        move.SetSpawnProtection(0f);
        yield return null; yield return null; yield return null;
        Assert.AreEqual(0, dummy.hits, "몸 원 안이라도 때리는 상자 밖이면 안 맞는다");

        target.transform.position = go.transform.position + new Vector3(0f, 0.3f, 0f);
        yield return null; yield return null;
        Assert.Greater(dummy.hits, 0, "때리는 상자 안이면 맞는다");
    }

    class Dummy : MonoBehaviour, IDamageable
    {
        public int hits;
        public bool IsDead => false;
        public void TakeDamage(float amount, GameObject source) => hits++;
    }
#endif
}

}
