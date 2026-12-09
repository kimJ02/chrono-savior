using UnityEngine;

namespace ChronoSavior.Enemies
{
    /// <summary>
    /// 몹이 **때리는**(몸통 접촉 피해) 판정 상자 — 맞는 판정(몸 `CircleCollider2D`)과 따로 정한다(2026-12-08 사용자 "피격과 타격이 같은 콜리전인데 분리").
    ///
    /// > **의도적 편차 —** 원본은 맞는 판정과 때리는 판정이 같은 사각형 하나(`e.w`·`e.h`)다(`project_test.html:3290` 피격, `:4148` 접촉).
    /// > 우리는 둘을 따로 조절할 수 있게 나눴다(사용자 2026-12-08). 값을 비워 두면(크기 0) 예전과 똑같이 몸 원(반지름 + 대상 반폭 거리)으로 본다.
    ///
    /// 크기·위치는 **월드 유닛**이다 — 몹 크기는 그림 높이에 맞춰 `localScale`로 정해지므로(`Systems/EnemySetup`) 로컬 값으로는 종류마다 뜻이 달라진다.
    /// 잡몹은 종류 데이터(`EnemyData.contactSize`·`contactOffset`, 엘리트는 ×EliteScale)를 스폰 때 `EnemySetup`이 넣고,
    /// 보스·성소는 프리팹 인스펙터 값 그대로 쓴다. `offset.x`는 **보는 쪽이 +**(이동 방향 <see cref="EnemyMove.Direction"/>으로 뒤집는다).
    /// 부서진 여신상은 자기 모양(<see cref="BrokenGoddessBoss.ContactOverlaps"/>)이 있어 이 컴포넌트를 쓰지 않는다(프리팹에서 뺐다).
    /// 씬 뷰에서 몹을 고르면 빨간 상자로 보인다.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyMove))]
    public class EnemyContactBox : MonoBehaviour, IEnemyContactArea
    {
        [Tooltip("때리는 판정 상자 크기(월드 유닛). 0이면 몸 원과 같다(예전 방식). 잡몹은 스폰 때 EnemyData.contactSize로 덮어쓴다.")]
        [SerializeField] Vector2 size;
        [Tooltip("상자 가운데 위치(월드 유닛, 몸 가운데 기준). x는 보는 쪽이 +. 잡몹은 스폰 때 EnemyData.contactOffset으로 덮어쓴다.")]
        [SerializeField] Vector2 offset;

        EnemyMove mover;

        public Vector2 Size { get => size; set => size = value; }
        public Vector2 Offset { get => offset; set => offset = value; }

        /// <summary>상자 크기가 정해졌나 — 아니면 몸 원으로 본다.</summary>
        public bool HasBox => size.x > 0f && size.y > 0f;

        EnemyMove Mover => mover != null ? mover : (mover = GetComponent<EnemyMove>());

        int Facing => Mover != null && Mover.Direction < 0 ? -1 : 1;

        /// <summary>지금 상자의 가운데(월드).</summary>
        public Vector2 Center => (Vector2)transform.position + new Vector2(offset.x * Facing, offset.y);

        public bool ContactOverlaps(Vector2 targetPos, Vector2 targetExtents)
        {
            if (!HasBox) // 예전 방식 — 몸 원 반지름 + 대상 반폭 거리(`EnemyMove`가 상자 없을 때 하던 것과 같다)
                return Vector2.Distance(transform.position, targetPos) < Mover.WorldRadius + targetExtents.x;
            Vector2 c = Center, h = size / 2f;
            return Mathf.Abs(targetPos.x - c.x) < h.x + targetExtents.x
                && Mathf.Abs(targetPos.y - c.y) < h.y + targetExtents.y;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.9f);
            if (HasBox) Gizmos.DrawWireCube(Center, size);
            else if (Mover != null) Gizmos.DrawWireSphere(transform.position, Mover.WorldRadius);
        }
    }
}
