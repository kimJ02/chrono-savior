using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Enemies
{
    /// <summary>
    /// 몹 지역 그림 재생(2026-11-17, 사용자 "2스테이지 몬스터 적용"). 몹 프리팹(`Enemy_Base` — 종류별 프리팹은 이걸 물려받는다)에 **배치**돼 있고,
    /// 스폰 때 `Systems/EnemySetup`이 그 지역 그림(<see cref="RegionSkin"/>)을 넘겨야(<see cref="Play"/>) 켜진다 — 안 넘기면(1지역 등) 아무것도 안 한다.
    ///
    /// - 움직임: 되풀이 그림을 게임 시간으로 넘긴다(히트스톱·일시정지 땐 같이 멈춘다).
    /// - 피격: 직접 타격마다(`EnemyHealth`가 <see cref="NotifyHit"/>로 직접 알린다 — 지속 피해는 안 알린다) <see cref="HitDuration"/>초 피격 그림.
    ///   흰 깜빡임(`EnemyHealth`)은 그대로 위에 겹친다.
    /// - 방향: 그림이 왼쪽을 보면(<see cref="RegionSkin.facesLeft"/>) 오른쪽으로 갈 때 뒤집는다(`EnemyMove.Direction`).
    /// </summary>
    [DisallowMultipleComponent]
    public class EnemySkinAnimator : MonoBehaviour
    {
        /// <summary>피격 그림이 보이는 시간(초) — 보스 피격 그림(`BlobLordBoss.HitFlashDuration`)과 같게.</summary>
        public const float HitDuration = 0.15f;

        SpriteRenderer sr;
        EnemyMove mover;
        RegionSkin skin;
        SpriteFlipbook move;
        Sprite hit;
        float t, hitTimer;

        /// <summary>지금 재생 중인 지역 그림(없으면 null — 테스트용).</summary>
        public RegionSkin Skin => skin;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            mover = GetComponent<EnemyMove>();
        }


        /// <summary>
        /// 이 그림으로 재생을 시작한다(스폰 때 한 번). 엘리트면 엘리트용 프레임 — 그림은 같고 기준점만 엘리트 판정 바닥에 발이 오게 잡혀 있다
        /// (그림은 도트 그대로, 판정만 ×1.35라 일반 기준점이면 떠 보인다 — `Editor/BuildEnemySkins`).
        /// </summary>
        public void Play(RegionSkin regionSkin, bool elite = false)
        {
            skin = regionSkin;
            move = skin != null ? skin.MoveFor(elite) : null;
            hit = skin != null ? skin.HitFor(elite) : null;
            t = Random.value * (move != null ? move.Duration : 0f); // 한 웨이브가 똑같이 날갯짓하지 않게 시작점만 흩는다
            hitTimer = 0f;
            Refresh(0f);
        }

        /// <summary>
        /// 직접 타격을 맞았다 — 같은 몹의 `EnemyHealth`가 부른다(지속 피해는 안 부른다).
        /// 예전엔 몹마다 전역 `CombatEvents.EnemyDamaged`를 구독해 한 대 맞을 때마다 살아 있는 몹 전원이 불렸다(2026-12-09 최적화 2번).
        /// </summary>
        public void NotifyHit()
        {
            if (hit != null) hitTimer = HitDuration;
        }

        void LateUpdate() => Refresh(Time.deltaTime);

        /// <summary>그림을 고른다(테스트가 직접 부른다).</summary>
        public void Refresh(float dt)
        {
            if (skin == null || sr == null || move == null) return;
            if (mover != null && mover.InStasis) return; // 살수 집중 칼선 정지 — 그림 프레임도 멈춘다
            t += dt;
            if (hitTimer > 0f) hitTimer = Mathf.Max(0f, hitTimer - dt);
            var frame = hitTimer > 0f ? hit : move.FrameAt(t);
            if (frame != null) sr.sprite = frame;
            int dir = mover != null ? mover.Direction : 0;
            if (dir != 0) sr.flipX = skin.facesLeft ? dir > 0 : dir < 0;
        }

        /// <summary>피격 그림이 지금 보이는가(테스트용).</summary>
        public bool ShowingHit => hitTimer > 0f;
    }
}
