using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Combat;
using ChronoSavior.Core;

namespace ChronoSavior.Characters
{
    /// <summary>
    /// 메카닉 스킬(빔·드론·설치기·장판)이 같이 쓰는 "맞힐 수 있는 적" 조회.
    ///
    /// 원본은 전역 `enemies` 배열을 돌며 `e.dead || e.spawnInvuln > 0`인 적을 거르고, 위치는 **몸통 중심**
    /// (`e.x`, `e.y - e.h/2`), 크기는 **폭** `e.w`를 쓴다. Unity엔 그런 전역 배열이 없어서 Physics2D 원 조회로
    /// 후보를 모은 뒤 같은 조건으로 거른다 — `Characters`는 `Enemies`를 참조할 수 없으므로(asmdef 계층 규칙)
    /// 태그 `Enemy`와 `Core`의 `IDamageable`·`ISpawnProtectable`만 쓴다.
    /// </summary>
    public static class GunnerTargets
    {
        public struct Target
        {
            public Collider2D collider;
            public IDamageable damageable;
            /// <summary>몸통 중심 — 원본 `(e.x, e.y - e.h/2)`.</summary>
            public Vector2 center;
            /// <summary>폭 — 원본 `e.w`.</summary>
            public float width;
        }

        /// <summary>
        /// 조회 반경에 더하는 여유. 판정은 "몸통 중심이 범위 안"으로 따로 하므로, 콜라이더가 조회 원에
        /// 걸치기만 하면 되는 Physics2D 조회 쪽은 넉넉하게 잡는다(보스·엘리트처럼 큰 적 포함).
        /// </summary>
        public const float QueryMargin = 1.5f;

        /// <summary>
        /// <paramref name="center"/>에서 <paramref name="radius"/> 안에 콜라이더가 걸치는 유효한 적 전부.
        /// 같은 적이 콜라이더를 여러 개 갖고 있어도 한 번만 들어간다.
        /// **빌린 목록**이다 — 다 쓰면 <see cref="Release"/>로 돌려준다(2026-12-09 렉 최적화 16번: 예전엔 호출마다 목록·집합·배열 3개를 새로
        /// 만들었다). 순회하며 피해를 주다 처치 연쇄로 다시 불려도(재진입) 서로 다른 목록이라 안전하다. 돌려주지 않으면 GC될 뿐이다.
        /// </summary>
        public static List<Target> Query(Vector2 center, float radius)
        {
            var list = pool.Count > 0 ? pool.Pop() : new List<Target>(32);
            seen.Clear(); // 이 함수 안에서만 쓰고(안에서 다른 코드를 부르지 않는다) 비운다 — 재진입 걱정 없음
            var cols = PhysicsQuery.Circle(center, radius);
            foreach (var col in cols)
            {
                if (!TryMake(col, out var t)) continue;
                if (!seen.Add(t.damageable)) continue;
                list.Add(t);
            }
            PhysicsQuery.Release(cols);
            seen.Clear();
            return list;
        }

        static readonly Stack<List<Target>> pool = new Stack<List<Target>>();
        static readonly HashSet<IDamageable> seen = new HashSet<IDamageable>();

        /// <summary><see cref="Query"/>로 빌린 목록을 비우고 돌려준다. null이면 무시.</summary>
        public static void Release(List<Target> list)
        {
            if (list == null) return;
            list.Clear();
            pool.Push(list);
        }

        /// <summary>
        /// 이 콜라이더가 지금 맞힐 수 있는 적이면 정보를 채워 true. 원본의 `e.dead || e.spawnInvuln > 0` 스킵과 같다.
        /// </summary>
        public static bool TryMake(Collider2D col, out Target target)
        {
            target = default;
            if (col == null || !col.enabled || !col.gameObject.activeInHierarchy) return false;
            if (!col.CompareTag("Enemy")) return false;
            var parts = TargetParts.Of(col); // 부품은 한 번 찾아 기억(2026-12-09 최적화 16번 — 드론·탄이 매 프레임 표적을 확인한다)
            var dmg = parts.Damageable;
            if (dmg == null || dmg.IsDead) return false;
            if (parts.IsSpawnProtected) return false;

            var b = col.bounds;
            target = new Target { collider = col, damageable = dmg, center = b.center, width = b.size.x };
            return true;
        }
    }
}
