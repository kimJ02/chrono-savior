using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Editor
{
    /// <summary>
    /// 유물 표 받기(2026-12-10 — 유물의 원본은 팀 구글 시트, <see cref="RelicSheet"/>).
    /// 시트를 고친 뒤 메뉴 **`ChronoSavior/유물 표/구글 시트에서 받기`** → 검사를 통과하면 `Assets/Resources/Relics/RelicTable.csv`를 덮어쓴다
    /// (잘못된 줄이 하나라도 있으면 아무것도 바꾸지 않고 이유를 보여 준다). 받은 CSV는 git에 커밋한다 — 빌드는 이 파일을 쓴다.
    ///
    /// 시트 주소는 `Assets/Editor/RelicSheetUrl.txt` 첫 줄(`#`로 시작하는 줄은 설명). 둘 중 하나:
    /// ① 시트 "파일 → 공유 → 웹에 게시 → (유물 탭) → CSV"의 링크, ② "링크가 있는 모든 사용자 보기"로 공유한 시트의
    /// `https://docs.google.com/spreadsheets/d/<시트ID>/export?format=csv&amp;gid=<탭ID>`.
    /// </summary>
    public static class RelicSheetMenu
    {
        const string CsvPath = "Assets/Resources/Relics/RelicTable.csv";
        const string UrlFile = "Assets/Editor/RelicSheetUrl.txt";

        [MenuItem("ChronoSavior/유물 표/구글 시트에서 받기")]
        public static void Download()
        {
            string url = ReadUrl();
            if (string.IsNullOrEmpty(url))
            {
                EditorUtility.DisplayDialog("유물 표", $"시트 주소가 없다 — {UrlFile} 첫 줄에 CSV 링크를 넣을 것(파일 안 설명 참고).", "확인");
                return;
            }
            string text;
            try
            {
                using (var http = new System.Net.Http.HttpClient { Timeout = System.TimeSpan.FromSeconds(20) })
                    text = http.GetStringAsync(url).GetAwaiter().GetResult();
            }
            catch (System.Exception e)
            {
                EditorUtility.DisplayDialog("유물 표", "받기 실패: " + e.Message + "\n(시트가 웹에 게시됐는지·링크 공유가 켜졌는지 확인)", "확인");
                return;
            }
            if (text.TrimStart().StartsWith("<")) // 로그인 화면 HTML — 공유가 안 열린 시트
            {
                EditorUtility.DisplayDialog("유물 표", "CSV가 아니라 웹 페이지가 왔다 — 시트를 '웹에 게시'하거나 링크 공유를 '보기'로 열 것.", "확인");
                return;
            }
            Apply(text, "구글 시트");
        }

        [MenuItem("ChronoSavior/유물 표/CSV 파일에서 가져오기")]
        public static void ImportFile()
        {
            string path = EditorUtility.OpenFilePanel("유물 표 CSV", "", "csv");
            if (string.IsNullOrEmpty(path)) return;
            Apply(File.ReadAllText(path, Encoding.UTF8), Path.GetFileName(path));
        }

        [MenuItem("ChronoSavior/유물 표/검사")]
        public static void Check()
        {
            var errors = new List<string>();
            var defs = RelicSheet.Parse(File.ReadAllText(CsvPath, Encoding.UTF8), errors);
            EditorUtility.DisplayDialog("유물 표", errors.Count == 0 ? $"문제없음 — 유물 {defs.Count}종" : "문제:\n" + Clip(errors), "확인");
        }

        /// <summary>검사하고, 통과하면 CSV를 덮어쓴다. 바뀐 것(추가·삭제·수정된 id)을 보고한다.</summary>
        static void Apply(string text, string from)
        {
            var errors = new List<string>();
            var next = RelicSheet.Parse(text, errors);
            if (errors.Count > 0)
            {
                EditorUtility.DisplayDialog("유물 표 — 반영 안 함", $"{from}에 문제가 있어 그대로 두었다:\n" + Clip(errors), "확인");
                return;
            }
            var prevErrors = new List<string>();
            var prev = File.Exists(CsvPath) ? RelicSheet.Parse(File.ReadAllText(CsvPath, Encoding.UTF8), prevErrors) : new List<ItemDef>();
            var before = prev.ToDictionary(d => d.id, Describe);
            var after = next.ToDictionary(d => d.id, Describe);
            var added = after.Keys.Where(k => !before.ContainsKey(k)).ToList();
            var removed = before.Keys.Where(k => !after.ContainsKey(k)).ToList();
            var changed = after.Keys.Where(k => before.TryGetValue(k, out var b) && b != after[k]).ToList();

            if (removed.Count > 0 && !EditorUtility.DisplayDialog("유물 표", $"표에서 빠지는 유물 {removed.Count}종: {string.Join(", ", removed)}\n" +
                    "이미 가진 세이브의 그 유물은 효과가 없어진다. 계속?", "반영", "취소"))
                return;

            string normalized = text.Replace("\r\n", "\n").TrimStart('﻿');
            File.WriteAllText(CsvPath, normalized, new UTF8Encoding(true));
            AssetDatabase.ImportAsset(CsvPath);
            ItemDatabase.Reload();
            string report = $"{from} → 유물 {next.Count}종\n추가 {added.Count} · 삭제 {removed.Count} · 수정 {changed.Count}" +
                            (changed.Count > 0 ? "\n수정: " + string.Join(", ", changed.Take(20)) : "") +
                            "\n\nRelicTable.csv를 커밋할 것.";
            Debug.Log("[유물 표] " + report.Replace("\n", " "));
            EditorUtility.DisplayDialog("유물 표", report, "확인");
        }

        static string Describe(ItemDef d) =>
            $"{d.name}|{d.owner}|{d.branch}|{d.grade}|{d.stat}|{d.per}|{string.Join(",", d.tags)}|{d.description}|" +
            string.Join(";", d.values.Select(v => string.Join("/", v)));

        static string ReadUrl()
        {
            if (!File.Exists(UrlFile)) return null;
            return File.ReadAllLines(UrlFile).Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0 && !l.StartsWith("#"));
        }

        static string Clip(List<string> errors) =>
            string.Join("\n", errors.Take(15)) + (errors.Count > 15 ? $"\n… 외 {errors.Count - 15}건" : "");
    }
}
