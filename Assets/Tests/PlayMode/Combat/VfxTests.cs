using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ChronoSavior.Combat;
using ChronoSavior.Core;

namespace ChronoSavior.Tests.PlayMode
{

/// <summary>
/// 라이선스 이펙트 그림의 바탕(2026-11-07 VFX 스프린트 2단계, `HANDOFF.md` 0-3) — 키 규칙, 가져오기 목록이 모든 키를 덮는지,
/// 그림이 **없어도** 안전한지(빈 배열·null), 그림이 **있으면** 가져오기 설정이 도트용인지, 단순 재생기가 끝나면 사라지는지.
/// 그림을 보는 검사는 팩을 안 가져온 클론에선 '미설치로 생략'(Inconclusive)이다.
/// </summary>
public class VfxTests
{
    [TearDown]
    public void Teardown()
    {
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            if (go != null && (go.name.StartsWith("Test") || go.name.StartsWith("Vfx_"))) Object.Destroy(go);
        foreach (var o in made) if (o != null) Object.Destroy(o); // 테스트가 만든 텍스처·스프라이트
        made.Clear();
        RunTransient.Reset();
    }

    [Test]
    public void Keys_FollowTheNamingRule_AndAreUnique()
    {
        var keys = VfxKeys.All;
        var rule = new Regex(@"^(mage|mechanic|assassin|common)/[a-z0-9]+(_[a-z0-9]+)*$"); // common = 캐릭터 공용(경험치 구슬, 2026-11-24)
        foreach (var k in keys) Assert.IsTrue(rule.IsMatch(k), $"키 규칙(<캐릭터>/<효과>_…, 소문자 snake_case)에 안 맞는다: {k}");
        Assert.AreEqual(keys.Length, keys.Distinct().Count(), "같은 키가 두 번 있다");
    }

#if UNITY_EDITOR
    /// <summary>가져오기 도구의 목록이 모든 키를 **한 번씩** 덮는다(어느 팩에서 오는지 모르는 키가 없게).</summary>
    [Test]
    public void ImporterManifest_CoversEveryKeyOnce()
    {
        var type = System.Type.GetType("ChronoSavior.Editor.VfxPackImporter, Assembly-CSharp-Editor");
        Assert.IsNotNull(type, "가져오기 도구(Editor/VfxPackImporter)가 없다");
        var manifest = ((System.Collections.Generic.IEnumerable<string>)type.GetProperty("ManifestKeys").GetValue(null)).ToArray();
        CollectionAssert.AreEquivalent(VfxKeys.All, manifest, "목록과 키가 다르다");
        Assert.AreEqual(manifest.Length, manifest.Distinct().Count(), "목록에 같은 키가 두 번 있다");
    }

    /// <summary>그림이 들어와 있으면 키마다 프레임이 있고, 가져오기 설정이 도트용(Point·밉맵 없음·무압축·PPU 128)이다.</summary>
    [Test]
    public void InstalledFrames_AreImportedForPixelArt()
    {
        Assume.That(VfxKeys.All.Any(VfxFrames.Has), "이펙트 팩을 안 가져온 클론 — 미설치로 생략(메뉴 ChronoSavior/VFX 팩 가져오기)");
        foreach (var key in VfxKeys.All)
        {
            var frames = VfxFrames.Get(key);
            Assert.Greater(frames.Length, 0, $"{key}: 프레임이 없다 — 팩을 다시 가져올 것");
            for (int i = 0; i < frames.Length; i++)
                Assert.AreEqual($"frame_{i:000}", frames[i].name, $"{key}: 프레임 이름·순서");
            foreach (var frame in frames)
            {
                var path = UnityEditor.AssetDatabase.GetAssetPath(frame);
                var importer = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
                Assert.AreEqual(FilterMode.Point, importer.filterMode, $"{path}: 필터");
                Assert.IsFalse(importer.mipmapEnabled, $"{path}: 밉맵");
                Assert.AreEqual(UnityEditor.TextureImporterCompression.Uncompressed, importer.textureCompression, $"{path}: 압축");
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, $"{path}: PPU(월드와 같은 128)");
            }
            var size = frames[0].rect.size;
            Assert.IsTrue(frames.All(f => f.rect.size == size), $"{key}: 프레임 크기가 제각각이다");
        }
    }
#endif

    [Test]
    public void MissingKey_GivesNoFrames_AndSpawnsNothing()
    {
        var frames = VfxFrames.Get("mage/no_such_effect");
        Assert.IsNotNull(frames);
        Assert.AreEqual(0, frames.Length);
        Assert.IsNull(VfxPlayer.Spawn("mage/no_such_effect", Vector3.zero, 1f, 12f, 6), "그림이 없으면 세우지 않는다(부르는 쪽이 임시 그림)");
    }

    readonly System.Collections.Generic.List<Object> made = new System.Collections.Generic.List<Object>();

    Sprite[] SyntheticFrames(int n)
    {
        var tex = new Texture2D(4, 4);
        made.Add(tex);
        var sprites = Enumerable.Range(0, n).Select(i => Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 128f)).ToArray();
        made.AddRange(sprites);
        return sprites;
    }

    /// <summary>바깥에서 곱한 투명도(수명을 담당이 들고 있는 반복 재생용)가 색에 반영된다.</summary>
    [Test]
    public void Alpha_MultipliesTheColor()
    {
        var player = new GameObject("TestVfxAlpha", typeof(SpriteRenderer)).AddComponent<VfxPlayer>();
        player.Play(SyntheticFrames(2), 10f, true, 0f, new Color(1f, 0.5f, 0.5f, 0.8f));
        player.Alpha = 0.5f;
        Assert.AreEqual(0.4f, player.GetComponent<SpriteRenderer>().color.a, 1e-4f);
        Assert.AreEqual(0.5f, player.GetComponent<SpriteRenderer>().color.g, 1e-4f, "색은 그대로");
    }

    /// <summary>프레임 없이 재생하라고 하면 예외 없이 곧바로 사라진다.</summary>
    [UnityTest]
    public IEnumerator Player_WithNoFrames_JustDisappears()
    {
        var player = new GameObject("TestVfxEmpty", typeof(SpriteRenderer)).AddComponent<VfxPlayer>();
        player.Play(new Sprite[0], 12f, false, 0f, Color.white);
        Assert.IsTrue(player.Finished);
        yield return null;
        Assert.IsTrue(player == null, "빈 재생이 남아 있다");
    }

    /// <summary>한 번 재생은 프레임을 넘기다 끝나면 사라지고, 끝 무렵엔 투명해진다(fadeOut). 반복 재생은 계속 돈다.</summary>
    [UnityTest]
    public IEnumerator Player_PlaysOnceThenDisappears_OrLoops()
    {
        var once = new GameObject("TestVfxOnce", typeof(SpriteRenderer)).AddComponent<VfxPlayer>();
        once.Play(SyntheticFrames(4), 20f, false, 0.1f, Color.white); // 0.2초
        var looping = new GameObject("TestVfxLoop", typeof(SpriteRenderer)).AddComponent<VfxPlayer>();
        looping.Play(SyntheticFrames(3), 20f, true, 0f, Color.white);

        float until = Time.time + 1f;
        float minAlpha = 1f;
        while (once != null && Time.time < until)
        {
            minAlpha = Mathf.Min(minAlpha, once.GetComponent<SpriteRenderer>().color.a);
            yield return null;
        }
        Assert.IsTrue(once == null, "한 번 재생이 끝났는데 남아 있다");
        Assert.Less(minAlpha, 1f, "끝 무렵에 투명해지지 않았다");
        Assert.IsTrue(looping != null && !looping.Finished, "반복 재생은 계속 돈다");
    }

    /// <summary>2026-12-09 렉 최적화 36번 — 전투 씬이 켜질 때 그 캐릭터(+ 공용) 이펙트만 미리 읽고, 두 번째엔 아무것도 안 읽는다.</summary>
    [Test]
    public void Preload_ReadsOnlyThatCharactersKeys_Once()
    {
        Assume.That(VfxKeys.All.Any(VfxFrames.Has), "이펙트 팩을 안 가져온 클론 — 미설치로 생략");
        VfxFrames.ClearCache();
        int expected = VfxKeys.All.Count(k => k.StartsWith("assassin/") || k.StartsWith("common/"));
        Assert.AreEqual(expected, VfxFrames.Preload(CharacterId.Blade), "살수 + 공용 키 전부");
        Assert.AreEqual(0, VfxFrames.Preload(CharacterId.Blade), "이미 읽은 키는 건너뛴다");
        Assert.AreEqual(VfxKeys.All.Count(k => k.StartsWith("mage/")), VfxFrames.Preload(CharacterId.Mage), "다른 캐릭터는 그 캐릭터 키만 더");
    }

    /// <summary>
    /// 2026-12-09 렉 최적화 29번 — 적중마다 불리는 일회용 효과는 풀에서 꺼낸다(<see cref="VfxPlayer.Fire"/>). 끝나면 지우지 않고 꺼 두었다가
    /// 다음 효과로 다시 쓰고, 이름(<c>Vfx_키</c>)·회전·좌우 반전은 새로 세운 것과 같게 되돌린다.
    /// </summary>
    [UnityTest]
    public IEnumerator Fire_ReusesFinishedPlayers_AndResetsThem()
    {
        var keys = VfxKeys.All.Where(VfxFrames.Has).Take(2).ToArray();
        Assume.That(keys.Length == 2, "이펙트 팩을 안 가져온 클론 — 미설치로 생략");
        var a = VfxPlayer.Fire(keys[0], new Vector3(1f, 2f, 0f), 2f, 60f, 7);
        Assert.IsNotNull(a);
        Assert.AreEqual("Vfx_" + keys[0].Replace('/', '_'), a.name, "새로 세운 것과 같은 이름");
        a.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
        a.GetComponent<SpriteRenderer>().flipX = true;
        float t = 0f;
        while (!a.Finished && t < a.Duration + 1f) { t += Time.deltaTime; yield return null; }
        Assert.IsTrue(a.Finished);
        Assert.IsTrue(a != null && !a.gameObject.activeSelf, "끝나면 지우지 않고 끈다");
        Assert.GreaterOrEqual(VfxPlayer.PooledCount, 1);

        var b = VfxPlayer.Fire(keys[1], new Vector3(3f, 4f, 0f), 1f, 60f, 9);
        Assert.AreSame(a, b, "끝난 것을 다시 쓴다");
        Assert.IsTrue(b.gameObject.activeSelf);
        Assert.IsFalse(b.Finished);
        Assert.AreEqual(0, b.Frame, "처음 프레임부터");
        Assert.AreEqual("Vfx_" + keys[1].Replace('/', '_'), b.name, "키가 바뀌면 이름도");
        Assert.AreEqual(new Vector3(3f, 4f, 0f), b.transform.position);
        Assert.AreEqual(Quaternion.identity, b.transform.rotation, "회전은 되돌린다");
        Assert.AreEqual(new Vector3(1f, 1f, 1f), b.transform.localScale);
        var sr = b.GetComponent<SpriteRenderer>();
        Assert.IsFalse(sr.flipX, "좌우 반전도 되돌린다");
        Assert.AreEqual(9, sr.sortingOrder);
    }

}

}
