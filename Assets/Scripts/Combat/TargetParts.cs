using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Combat
{
    /// <summary>
    /// 콜라이더 → 그 오브젝트의 전투 부품(Core 인터페이스) 캐시(2026-12-09 렉 최적화 15·23번).
    /// 범위 판정이 맞은 콜라이더마다 `GetComponent&lt;인터페이스&gt;()`를 2~6번 부르던 것(인터페이스 검색은 일반 GetComponent보다 비싸다)을
    /// 한 번 찾아 기억해 두고 쓴다. 매 프레임 판정(블랙홀 끌어당김·노출)에서 몹 수 × 부품 수만큼 들던 비용이 사라진다.
    ///
    /// **낡은 캐시 방지**: 부품이 나중에 붙거나 떨어지면(엘리트·테스트가 붙이는 표식 등) 오브젝트의 부품 수가 바뀌므로, 매번 부품 수
    /// (`GameObject.GetComponentCount`, 네이티브 호출 1번)를 비교해 달라졌으면 다시 찾는다. 같은 프레임에 하나를 지우고 하나를 붙여
    /// 수가 같아지는 경우를 위해, 기억해 둔 부품이 파괴됐는지도 본다(인터페이스 변수는 Unity의 파괴 == null 비교를 타지 않아서
    /// 직접 확인해야 한다 — GPT 검토 2026-12-09). 지금 게임에 부품을 바꿔치기하는 코드는 없다.
    /// 파괴된 콜라이더 항목은 캐시가 커질 때 한꺼번에 비운다.
    /// </summary>
    public sealed class TargetParts
    {
        public IDamageable Damageable { get; private set; }
        public ISpawnProtectable Protectable { get; private set; }
        public IGravityAffectable Gravity { get; private set; }
        public ICrowdControlImmune CcImmune { get; private set; }
        public IVulnerable Vulnerable { get; private set; }
        public IElementAfflictable Element { get; private set; }
        public IStasisable Stasis { get; private set; }
        public IGrabExempt GrabExempt { get; private set; }

        /// <summary>스폰 보호 중인지(보호 부품이 없으면 false).</summary>
        public bool IsSpawnProtected => Protectable != null && Protectable.IsSpawnProtected;

        int componentCount = -1;

        const int PurgeAt = 1024;
        static readonly Dictionary<Collider2D, TargetParts> cache = new Dictionary<Collider2D, TargetParts>();
        static readonly List<Collider2D> dead = new List<Collider2D>();

        /// <summary><paramref name="col"/>(살아 있는 콜라이더)의 부품. 없는 부품은 null.</summary>
        public static TargetParts Of(Collider2D col)
        {
            var go = col.gameObject;
            int count = go.GetComponentCount();
            if (!cache.TryGetValue(col, out var p))
            {
                if (cache.Count >= PurgeAt) Purge();
                p = new TargetParts();
                cache[col] = p;
            }
            if (p.componentCount != count || p.AnyDestroyed()) p.Fill(go, count);
            return p;
        }

        static bool Dead(object part) => part is Object o && o == null;

        bool AnyDestroyed() =>
            Dead(Damageable) || Dead(Protectable) || Dead(Gravity) || Dead(CcImmune) ||
            Dead(Vulnerable) || Dead(Element) || Dead(Stasis) || Dead(GrabExempt);

        void Fill(GameObject go, int count)
        {
            componentCount = count;
            Damageable = go.GetComponent<IDamageable>();
            Protectable = go.GetComponent<ISpawnProtectable>();
            Gravity = go.GetComponent<IGravityAffectable>();
            CcImmune = go.GetComponent<ICrowdControlImmune>();
            Vulnerable = go.GetComponent<IVulnerable>();
            Element = go.GetComponent<IElementAfflictable>();
            Stasis = go.GetComponent<IStasisable>();
            GrabExempt = go.GetComponent<IGrabExempt>();
        }

        static void Purge()
        {
            dead.Clear();
            foreach (var kv in cache) if (kv.Key == null) dead.Add(kv.Key);
            foreach (var k in dead) cache.Remove(k);
            dead.Clear();
        }

        /// <summary>캐시에 든 항목 수(테스트용).</summary>
        public static int CachedCount => cache.Count;
    }
}
