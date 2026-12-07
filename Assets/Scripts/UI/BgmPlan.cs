using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.UI
{
    /// <summary>
    /// 어느 화면·판에서 어느 배경음을 틀지 정하는 표(상태 없는 순수 함수 — <see cref="BgmPlayer"/>가 이걸 읽고 재생한다).
    /// 키는 `Assets/Resources/Audio/Bgm/&lt;키&gt;.mp3`의 파일 이름과 같다(2026-12-05 사운드팩 `D:\sound pack` 적용).
    ///
    /// | 화면 | 소리 |
    /// |---|---|
    /// | 타이틀 | `title` |
    /// | 로비 | `lobby` |
    /// | 사냥·일시정지(일반 스테이지·중간 보스) | `stage_N` |
    /// | 사냥·일시정지(챕터 보스 스테이지) | `boss_N` |
    /// | 보스 격파 | `clear_N` (한 번) |
    /// | 사망 | `dead` (한 번) |
    /// | 결과 | 없음(징글이 울리는 중이면 그대로 끝까지) |
    ///
    /// N은 챕터(= <see cref="RunState.Region"/>). 곡이 있는 챕터는 종류마다 다르다(<see cref="MaxStageChapter"/>·<see cref="MaxBossChapter"/>·<see cref="MaxClearChapter"/>) —
    /// 곡이 없는 챕터는 그 종류의 마지막 곡을 쓴다(지금 사냥 곡은 1챕터 것뿐이라 2챕터도 `stage_1`).
    /// 중간 보스(N-5 포탈)는 일반 스테이지 곡이 그대로 이어진다 — 챕터 보스 곡은 보스 스테이지(N-6)만(<see cref="RunState.IsMidBoss"/>).
    /// </summary>
    public static class BgmPlan
    {
        public const string Title = "title";
        public const string Lobby = "lobby";
        public const string Dead = "dead";

        /// <summary>
        /// 사망 때 사망 곡(`dead`)을 틀지 — **지금은 꺼 둠**(2026-12-05 사용자 "사망 브금을 잠시 빼두자, 예전 효과음이 더 괜찮다").
        /// 꺼져 있으면 사망 때 배경음을 줄여 끄기만 하고, 소리는 예전 사망 효과음(`GameplaySfx`의 `maybe_can_use_player_dead`)만 난다.
        /// 다시 켜려면 true로(파일 `dead.mp3`는 그대로 둔다). `const`가 아니라 `static readonly` — 꺼진 쪽 코드가 경고(CS0162)가 안 되게.
        /// </summary>
        public static readonly bool PlayDeathTrack = false;

        /// <summary>종류별로 곡이 있는 챕터 수 — 새 챕터 곡을 받으면 올린다(파일 이름 `stage_2`·`boss_3`·`clear_3` …).</summary>
        public const int MaxStageChapter = 1;
        public const int MaxBossChapter = 2;
        public const int MaxClearChapter = 2;

        static int Chapter(int region, int max) => Mathf.Clamp(region, 1, max);

        public static string Stage(int region) => "stage_" + Chapter(region, MaxStageChapter);
        public static string Boss(int region) => "boss_" + Chapter(region, MaxBossChapter);
        public static string Clear(int region) => "clear_" + Chapter(region, MaxClearChapter);

        /// <summary>한 번만 울리고 끝나는 곡인지(격파·사망). 나머지는 반복.</summary>
        public static bool IsStinger(string key) => key == Dead || (key != null && key.StartsWith("clear_"));

        /// <summary>키마다 음량 보정 — 사망 곡은 다른 곡보다 4~5 LU 작게 만들어져 있어(2026-12-05 측정) 키워 맞춘다.</summary>
        public static float VolumeScale(string key) => key == Dead ? 1.6f : 1f;

        /// <summary>
        /// 그 화면에서 깔아 둘 배경음. null이면 "조용히"(결과 화면) — 호출부가 징글이 울리는 중이면 건드리지 않는다.
        /// </summary>
        public static string For(GameScene scene, int region, RunMode mode, bool isMidBoss)
        {
            switch (scene)
            {
                case GameScene.Title:
                    return Title;
                case GameScene.Lobby:
                    return Lobby;
                case GameScene.Run:
                case GameScene.Pause:
                    return mode == RunMode.Boss && !isMidBoss ? Boss(region) : Stage(region);
                default: // Result
                    return null;
            }
        }
    }
}
