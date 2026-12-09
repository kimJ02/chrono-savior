using System.Collections.Generic;
using UnityEngine;

namespace ChronoSavior.Combat
{
    /// <summary>
    /// 할당 없는 범위 질의(2026-12-09 렉 최적화 13번 — 예전 RelicFx 전용이던 것을 공용으로).
    /// `Physics2D.OverlapCircleAll`은 부를 때마다 새 배열을 만들어, 매 프레임·틱마다 부르는 곳(중력점·불길·대시·통과 판정)에서
    /// 쓰레기가 쌓인다. 여기선 목록을 **빌려 쓰고 돌려준다** — 피해 → 처치 → 유물·분열이 질의 안에서 질의를 또 부를 수 있어(재진입)
    /// 버퍼 하나를 돌려쓰면 순회 중인 목록이 덮어써진다.
    ///
    /// 쓰는 법: <c>var hits = PhysicsQuery.Circle(pos, r, mask); foreach (var c in hits) { ... } PhysicsQuery.Release(hits);</c>
    /// 조건은 `OverlapCircleAll`과 같다(레이어 마스크, 트리거는 `Physics2D.queriesHitTriggers`, 깊이 제한 없음).
    /// 다른 점 하나: `OverlapCircleAll`은 결과를 Z 오름차순으로 주지만 목록판은 순서를 보장하지 않는다 — 이 게임의 몹은 모두 Z=0이라
    /// 예전에도 같은 Z끼리의 순서는 정해져 있지 않았다(정렬하지 않는다, GPT 검토 2026-12-09).
    /// 돌려주지 않아도 틀리진 않는다(목록이 GC로 갈 뿐) — 예외 경로에서 굳이 finally를 두지 않는 이유.
    /// </summary>
    public static class PhysicsQuery
    {
        static readonly Stack<List<Collider2D>> pool = new Stack<List<Collider2D>>();

        static ContactFilter2D FilterFor(int layerMask) => new ContactFilter2D
        {
            useTriggers = Physics2D.queriesHitTriggers,
            useLayerMask = true,
            layerMask = layerMask,
        };

        static List<Collider2D> Borrow() => pool.Count > 0 ? pool.Pop() : new List<Collider2D>(64);

        /// <summary>원 안의 콜라이더(`OverlapCircleAll(pos, radius, layerMask)`와 같은 조건) — 다 쓰면 <see cref="Release"/>.</summary>
        public static List<Collider2D> Circle(Vector2 pos, float radius, int layerMask = Physics2D.DefaultRaycastLayers)
        {
            var l = Borrow();
            Physics2D.OverlapCircle(pos, radius, FilterFor(layerMask), l);
            return l;
        }

        /// <summary>돌린 사각형 안의 콜라이더(`OverlapBoxAll`과 같은 조건) — 다 쓰면 <see cref="Release"/>.</summary>
        public static List<Collider2D> Box(Vector2 center, Vector2 size, float angle, int layerMask = Physics2D.DefaultRaycastLayers)
        {
            var l = Borrow();
            Physics2D.OverlapBox(center, size, angle, FilterFor(layerMask), l);
            return l;
        }

        /// <summary>빌린 목록을 비우고 돌려준다. null이면 무시.</summary>
        public static void Release(List<Collider2D> l)
        {
            if (l == null) return;
            l.Clear();
            pool.Push(l);
        }
    }
}
