using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using ChronoSavior.Core;

namespace ChronoSavior.Tests.PlayMode
{
    /// <summary>유물 표(구글 시트 → `Resources/Relics/RelicTable.csv`, 2026-12-10) — 표가 깨지지 않았고 코드가 부르는 유물이 표에 다 있는지.</summary>
    public class RelicSheetTests
    {
        const string Head = "id,이름,주인,갈래,등급,능력치,랭크당,세트태그,설명,값1,값2,값3,값4,값 뜻(메모)\n";

        [Test]
        public void ShippedTable_ParsesWithoutErrors()
        {
            var text = Resources.Load<TextAsset>(RelicSheet.ResourcePath);
            Assert.IsNotNull(text, "Resources/Relics/RelicTable.csv");
            var errors = new List<string>();
            var defs = RelicSheet.Parse(text.text, errors);
            CollectionAssert.IsEmpty(errors);
            Assert.AreEqual(defs.Count, ItemDatabase.All.Length);
            foreach (var d in defs)
                foreach (var v in d.values) Assert.AreEqual(ItemDatabase.Cap(d.grade), v.Length, $"{d.id} 랭크 수 = 등급 상한");
        }

        /// <summary>코드가 id로 부르는 유물(`Relics.Rank("…")` 등)은 표에 있어야 한다 — 시트에서 줄을 지우거나 id를 바꾸면 효과가 조용히 꺼진다.</summary>
        [Test]
        public void EveryRelicIdUsedInCode_IsInTable()
        {
            var ids = new HashSet<string>(ItemDatabase.All.Select(d => d.id));
            var pat = new Regex(@"\b(?:Relics\.)?(?:Rank|V|VI|Value|Proc|SinceProc|Awakened|Echo|Every)\((?:[^""()]*,\s*)?""([a-z][A-Za-z0-9]+)""");
            var missing = new List<string>();
            foreach (var f in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories))
                foreach (Match m in pat.Matches(File.ReadAllText(f)))
                    if (!ids.Contains(m.Groups[1].Value)) missing.Add($"{Path.GetFileName(f)}: {m.Groups[1].Value}");
            CollectionAssert.IsEmpty(missing, "표에 없는 유물 id");
        }

        [Test]
        public void Parse_ReadsQuotedCells_TagsAndSpacedValues()
        {
            var errors = new List<string>();
            var defs = RelicSheet.Parse(Head +
                "a,가,마법사,폭발,레어,,,연쇄|시간,\"쉼표, 따옴표 \"\"x\"\"\",4 / 3 / 3,0.3/0.4/0.45,,,메모\n" +
                "b,나,공용,,에픽,Atk,6,,공격력 +6,,,,,\n", errors);
            CollectionAssert.IsEmpty(errors);
            Assert.AreEqual(2, defs.Count);
            Assert.AreEqual("쉼표, 따옴표 \"x\"", defs[0].description);
            CollectionAssert.AreEqual(new[] { "연쇄", "시간" }, defs[0].tags);
            Assert.AreEqual(RelicOwner.Mage, defs[0].owner); Assert.AreEqual(RelicBranch.Explosion, defs[0].branch);
            CollectionAssert.AreEqual(new[] { 4f, 3f, 3f }, defs[0].values[0]);
            Assert.AreEqual(0.45f, defs[0].values[1][2], 1e-6f);
            Assert.AreEqual(ItemKind.Stat, defs[1].kind); Assert.AreEqual(ItemStat.Atk, defs[1].stat);
            CollectionAssert.AreEqual(new[] { 6f, 12f }, defs[1].values[0], "에픽 상한 2 — 랭크별 누적");
        }

        [Test]
        public void Parse_RejectsBadRows_KeepsGoodOnes()
        {
            var errors = new List<string>();
            var defs = RelicSheet.Parse(Head +
                "ok,가,공용,,노말,,,,설명,1 / 2 / 3,,,,\n" +
                "ok,중복,공용,,노말,,,,설명,1 / 2 / 3,,,,\n" +
                "rank,랭크,공용,,레전드,,,,설명,1 / 2 / 3,,,,\n" +
                "grade,등급,공용,,전설급,,,,설명,1 / 2,,,,\n" +
                "owner,주인,드루이드,,노말,,,,설명,1 / 2 / 3,,,,\n" +
                "date,날짜,공용,,노말,,,,설명,2026-08-06,,,,\n", errors);
            Assert.AreEqual(1, defs.Count);
            Assert.AreEqual(5, errors.Count, string.Join("\n", errors));
            StringAssert.Contains("겹친다", errors[0]);
            StringAssert.Contains("등급 상한 2", errors[1]);
        }

        [Test]
        public void Parse_MissingColumn_IsReported()
        {
            var errors = new List<string>();
            RelicSheet.Parse("id,이름\nx,y\n", errors);
            Assert.IsTrue(errors.Any(e => e.Contains("'주인'")));
        }
    }
}
