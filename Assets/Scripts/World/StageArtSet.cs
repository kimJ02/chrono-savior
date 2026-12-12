using UnityEngine;

namespace ChronoSavior.World
{
    /// <summary>
    /// 한 스테이지의 그림 묶음 — 땅·발판·배경·보스 포탈(2026-11-06 에셋 교체 경계 3.5-b). `StageVisuals`가 직렬화로 받는다(예전엔 `Resources` 경로 문자열로 읽었다).
    /// **그림을 바꿀 땐 이 에셋만 바꾼다** — 그림 파일·그 그림에 딸린 숫자(배경 배율·보여 줄 범위·풀밭 높이, 포탈 배율)를 같이 둔다(배경을 바꾸면 이 숫자도 바뀌므로).
    /// 지역별 배경이 생기면 에셋을 하나 더 만든다. 지금 칸은 지금 쓰는 것만 — 미리 늘리지 않는다.
    /// 에셋: `Assets/Data/Stages/`. 도트 배율 기준은 `docs/pixel-standard.md`.
    /// </summary>
    [CreateAssetMenu(menuName = "ChronoSavior/Stage Art Set", fileName = "StageArt")]
    public class StageArtSet : ScriptableObject
    {
        [Header("땅·발판 (판정 상자 위에 타일로 깐다)")]
        [Tooltip("땅 맨 윗줄 타일(풀).")]
        public Sprite groundTop;
        [Tooltip("땅 아랫줄 타일(흙).")]
        public Sprite groundDirt;
        [Tooltip("발판 윗줄 가운데 타일(풀).")]
        public Sprite platformTile;
        [Tooltip("발판 윗줄 왼쪽·오른쪽 끝 — 비우면 끝 마감 없이 가운데 타일만 깐다.")]
        public Sprite platformLeft, platformRight;
        [Tooltip("타일 맨 위에서 발이 서야 할 줄까지(타일 px) — 위쪽 듬성한 풀잎만큼 그림을 올려 발이 풀 면에 닿게(2026-12-08 사용자 \"풀 때문에 캐릭터가 떠 있다\").")]
        [Min(0)] public int surfaceInsetPx;

        /// <summary>땅·발판 그림을 판정 윗면보다 올리는 높이(유닛).</summary>
        public float SurfaceLift => groundTop == null ? 0f : surfaceInsetPx / groundTop.pixelsPerUnit;

        /// <summary>배경 한 겹.</summary>
        [System.Serializable]
        public struct BackgroundLayer
        {
            public Sprite sprite;
            [Tooltip("카메라를 따라가는 비율 — 1이면 화면에 붙어 멈춰 보이고, 작을수록 빨리 흐른다. 하늘 0.96, 가장 앞은 0.65쯤(더 빠르면 몹·공격이 묻힌다).")]
            [Range(0f, 1f)] public float follow;
        }

        [Header("배경 (뒤에서 앞 순서로 겹치고, 겹마다 다른 빠르기로 흐른다)")]
        [Tooltip("모두 같은 크기(640×360)여야 한다. 첫 장은 빈틈없는 하늘.")]
        public BackgroundLayer[] backgroundLayers;
        [Tooltip("배경 배율 = 공통 도트 배율(Core.DotScale, 2026-11-09 — 예전 3). 640×360이 10×5.6유닛으로 화면(7.5×4.2)을 덮는다.")]
        [Min(1)] public int backgroundScale = 2;
        [Tooltip("배경 그림 속 땅(풀밭)의 높이(원본 px, 위 기준) — 땅에 섰을 때 이 높이가 우리 지면에 온다.")]
        public float backgroundGrassYPx = 181.8f;
        [Tooltip("배경 그림에서 보여도 되는 맨 윗줄(원본 px, 위 기준) — 그 위는 테두리라 화면에 안 걸리게(1스테이지 숲: 위 19px가 어두운 바위 테두리, 2026-11-09 배율 2로 줄이며 드러났다).")]
        public float backgroundTopPx = 0f;

        /// <summary>배경이 있고 빈 칸이 없는지.</summary>
        public bool HasBackground => backgroundLayers != null && backgroundLayers.Length > 0 && System.Array.TrueForAll(backgroundLayers, l => l.sprite != null);

        [Header("보스 포탈")]
        public Sprite portal;
        [Tooltip("포탈 그림 배율(땅 위에 세운다) — 1스테이지: 1.5배(48×96px, 사용자 결정 2026-10-24 — Figma는 1배(캐릭터와 키가 같다)인데 작아서 '좀만 키우자'. " +
                 "정수배가 아니라 확대하면 픽셀 크기가 들쭉날쭉하다 — 1·1.5·2배 비교 캡처를 보고 고름, 2배는 선명하지만 크다).")]
        public float portalScale = 2f;
    }
}
