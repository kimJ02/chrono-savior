using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ChronoSavior.Core
{
    /// <summary>
    /// 유물 표(2026-12-10 사용자 "유물을 실제 DB로 관리" → 구글 시트). **원본은 팀 구글 시트**, 게임은 그걸 CSV로 받아 둔
    /// `Assets/Resources/Relics/RelicTable.csv` 한 파일을 읽는다(메뉴 `ChronoSavior/유물 표/…`). 유물의 **발동 동작은 코드**에 남고
    /// 표와는 `id`로 이어진다 — 표에서 바꾸는 건 이름·주인·갈래·등급·수치·설명·세트 태그.
    ///
    /// 열(첫 줄 머리글 이름으로 찾는다 — 순서는 바뀌어도 된다):
    /// `id` · `이름` · `주인`(공용/마법사/메카닉/살수) · `갈래`(빈칸=전부, 기본공격/폭발/중력/레이저/설치/집중/폭풍) ·
    /// `등급`(노말/레어/에픽/레전드) · `능력치`(능력치 유물만 — Atk·Hp·… <see cref="ItemStat"/> 이름) · `랭크당`(능력치 유물의 랭크당 세기) ·
    /// `세트태그`(`|`로 여럿) · `설명` · `값1`~`값4`(랭크별 값, `4 / 3 / 3` — 구글 시트가 날짜로 바꾸지 않게 띄어 쓴다) · `값 뜻(메모)`(게임은 안 읽음).
    /// 값 칸의 랭크 수는 등급 상한(<see cref="ItemDatabase.Cap"/>)과 같아야 한다.
    /// </summary>
    public static class RelicSheet
    {
        /// <summary>`Resources.Load` 경로(확장자 없이).</summary>
        public const string ResourcePath = "Relics/RelicTable";
        public const int ValueColumns = 4;

        static readonly Dictionary<string, RelicOwner> Owners = new Dictionary<string, RelicOwner>
        {
            ["공용"] = RelicOwner.Common, ["마법사"] = RelicOwner.Mage, ["메카닉"] = RelicOwner.Gunner, ["살수"] = RelicOwner.Blade, ["섬영"] = RelicOwner.Blade,
        };
        static readonly Dictionary<string, RelicBranch> Branches = new Dictionary<string, RelicBranch>
        {
            [""] = RelicBranch.Any, ["기본공격"] = RelicBranch.Base, ["폭발"] = RelicBranch.Explosion, ["중력"] = RelicBranch.Gravity,
            ["레이저"] = RelicBranch.Laser, ["설치"] = RelicBranch.Installer, ["집중"] = RelicBranch.Focus, ["폭풍"] = RelicBranch.Storm,
        };
        static readonly Dictionary<string, ItemGrade> Grades = new Dictionary<string, ItemGrade>
        {
            ["노말"] = ItemGrade.Common, ["레어"] = ItemGrade.Rare, ["에픽"] = ItemGrade.Epic, ["레전드"] = ItemGrade.Legend,
        };

        /// <summary>
        /// CSV 글을 유물 정의로 읽는다. 잘못된 줄은 건너뛰고 <paramref name="errors"/>에 "N행: 이유"를 담는다(빈 목록이면 문제없음).
        /// </summary>
        public static List<ItemDef> Parse(string csv, List<string> errors)
        {
            var defs = new List<ItemDef>();
            var rows = ReadCsv(csv ?? "");
            if (rows.Count == 0) { errors.Add("표가 비었다"); return defs; }

            var head = rows[0];
            int Col(string name)
            {
                for (int i = 0; i < head.Count; i++) if (head[i].Trim() == name) return i;
                return -1;
            }
            int cId = Col("id"), cName = Col("이름"), cOwner = Col("주인"), cBranch = Col("갈래"), cGrade = Col("등급"),
                cStat = Col("능력치"), cPer = Col("랭크당"), cTags = Col("세트태그"), cDesc = Col("설명");
            var cVal = new int[ValueColumns];
            for (int k = 0; k < ValueColumns; k++) cVal[k] = Col("값" + (k + 1));
            foreach (var (c, n) in new[] { (cId, "id"), (cName, "이름"), (cOwner, "주인"), (cBranch, "갈래"), (cGrade, "등급"), (cStat, "능력치"), (cPer, "랭크당"), (cTags, "세트태그"), (cDesc, "설명") })
                if (c < 0) errors.Add($"머리글에 '{n}' 열이 없다");
            if (errors.Count > 0) return defs;

            var seen = new HashSet<string>();
            for (int r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                string Cell(int c) => c >= 0 && c < row.Count ? row[c].Trim() : "";
                string id = Cell(cId);
                if (id.Length == 0) continue; // 빈 줄
                int line = r + 1;
                string Bad(string why) { errors.Add($"{line}행({id}): {why}"); return null; }

                if (!seen.Add(id)) { Bad("id가 겹친다"); continue; }
                if (!Owners.TryGetValue(Cell(cOwner), out var owner)) { Bad($"주인 '{Cell(cOwner)}'을 모른다(공용/마법사/메카닉/살수)"); continue; }
                if (!Branches.TryGetValue(Cell(cBranch), out var branch)) { Bad($"갈래 '{Cell(cBranch)}'을 모른다"); continue; }
                if (!Grades.TryGetValue(Cell(cGrade), out var grade)) { Bad($"등급 '{Cell(cGrade)}'을 모른다(노말/레어/에픽/레전드)"); continue; }
                int cap = ItemDatabase.Cap(grade);

                var def = new ItemDef
                {
                    id = id, name = Cell(cName), owner = owner, branch = branch, grade = grade, description = Cell(cDesc),
                    tags = SplitTags(Cell(cTags)),
                };
                if (def.name.Length == 0) { Bad("이름이 비었다"); continue; }

                string statText = Cell(cStat);
                if (statText.Length > 0)
                {
                    // 능력치 유물 — 랭크마다 '랭크당'씩 합연산(values = 랭크별 누적값, 화면·테스트용)
                    if (!System.Enum.TryParse(statText, out ItemStat stat) || stat == ItemStat.None) { Bad($"능력치 '{statText}'를 모른다"); continue; }
                    if (owner != RelicOwner.Common || branch != RelicBranch.Any) { Bad("능력치 유물은 공용·갈래 빈칸만"); continue; }
                    if (!TryNum(Cell(cPer), out float per)) { Bad($"랭크당 '{Cell(cPer)}'이 숫자가 아니다"); continue; }
                    var vals = new float[cap];
                    for (int i = 0; i < cap; i++) vals[i] = per * (i + 1);
                    def.kind = ItemKind.Stat; def.stat = stat; def.per = per; def.values = new[] { vals };
                }
                else
                {
                    var values = new List<float[]>();
                    bool ok = true;
                    for (int k = 0; k < ValueColumns && ok; k++)
                    {
                        string text = Cell(cVal[k]);
                        if (text.Length == 0) continue;
                        var parts = text.Split('/', ';');
                        if (parts.Length != cap) { Bad($"값{k + 1} '{text}'의 랭크 수 {parts.Length} ≠ 등급 상한 {cap}"); ok = false; break; }
                        var v = new float[cap];
                        for (int i = 0; i < cap; i++)
                            if (!TryNum(parts[i], out v[i])) { Bad($"값{k + 1} '{text}'에 숫자가 아닌 것"); ok = false; break; }
                        values.Add(v);
                    }
                    if (!ok) continue;
                    def.values = values.ToArray();
                }
                defs.Add(def);
            }
            return defs;
        }

        static string[] SplitTags(string text)
        {
            if (text.Length == 0) return System.Array.Empty<string>();
            var list = new List<string>();
            foreach (var t in text.Split('|')) { var s = t.Trim(); if (s.Length > 0) list.Add(s); }
            return list.ToArray();
        }

        static bool TryNum(string s, out float v) =>
            float.TryParse(s.Trim().TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out v);

        /// <summary>RFC 4180 CSV — 큰따옴표 칸(쉼표·줄바꿈·"" 포함)을 읽는다. 구글 시트 "CSV로 다운로드"와 같은 모양.</summary>
        public static List<List<string>> ReadCsv(string text)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var cell = new StringBuilder();
            bool quoted = false, any = false;
            int i = 0;
            if (text.Length > 0 && text[0] == '﻿') i = 1; // BOM
            for (; i < text.Length; i++)
            {
                char ch = text[i];
                if (quoted)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; }
                        else quoted = false;
                    }
                    else cell.Append(ch);
                    continue;
                }
                switch (ch)
                {
                    case '"': quoted = true; any = true; break;
                    case ',': row.Add(cell.ToString()); cell.Clear(); any = true; break;
                    case '\r': break;
                    case '\n': row.Add(cell.ToString()); cell.Clear(); rows.Add(row); row = new List<string>(); any = false; break;
                    default: cell.Append(ch); any = true; break;
                }
            }
            if (any || cell.Length > 0) { row.Add(cell.ToString()); rows.Add(row); }
            return rows;
        }
    }
}
