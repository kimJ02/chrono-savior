using System.Collections.Generic;
using UnityEngine;

namespace ChronoSavior.Core
{
    /// <summary>유물 등급 — Figma 이름은 노말·레어·에픽·레전드.</summary>
    public enum ItemGrade { Common, Rare, Epic, Legend }

    /// <summary>
    /// 유물 종류. 2026-11-19 테스트 유물(`C:\dev\유물_테스트기획_초안.md`)은 전부 <c>Special</c>(발동형)이다.
    /// <c>Stat</c>은 예전 원본 35종의 스탯 유물 자리 — 집계 코드(`ItemInventory.Add/Mul`)가 남아 있어 그대로 둔다(지금 해당 유물 없음).
    /// </summary>
    public enum ItemKind { Stat, Special }

    /// <summary>능력치 유물이 올리는 스탯(2026-11-22 공용 능력치 유물 14종이 쓴다 — ItemInventory.Add/Mul이 집계).</summary>
    public enum ItemStat { None, Atk, Hp, Gold, Exp, Ms, AtkSpeed, Crit, Mob, Rate, CritDmg, Dmg, Cd, Dr }

    /// <summary>유물 주인 — 공용이거나 캐릭터 전용(그 캐릭터일 때만 켜진다).</summary>
    public enum RelicOwner { Common, Mage, Gunner, Blade }

    /// <summary>
    /// 유물이 켜지는 갈래. <c>Any</c> = 공용, <c>Base</c> = 그 캐릭터 기본공격(갈래 무관),
    /// 나머지는 그 갈래를 골랐을 때만 켜진다.
    /// </summary>
    public enum RelicBranch { Any, Base, Explosion, Gravity, Laser, Installer, Focus, Storm }

    /// <summary>유물 정의 한 줄.</summary>
    public class ItemDef
    {
        public string id;
        public string name;
        public string icon;
        public ItemGrade grade;
        public ItemKind kind = ItemKind.Special;
        public ItemStat stat = ItemStat.None;
        /// <summary>예전 원본식 "중첩 1개당 세기"(`ItemInventory.Pow`). 테스트 유물은 <see cref="values"/>를 쓴다.</summary>
        public float per;
        public bool multiplicative;
        public string description;

        public RelicOwner owner = RelicOwner.Common;
        public RelicBranch branch = RelicBranch.Any;
        /// <summary>세트 태그(공용 "연쇄"·"시간", 저주 표시 "저주"). 캐릭터 세트는 <see cref="owner"/>로 센다.</summary>
        public string[] tags = System.Array.Empty<string>();
        /// <summary>랭크별 수치 — <c>values[k][rank-1]</c>. 효과마다 k번째 값의 뜻이 다르다(<see cref="Relics"/>의 상수 참고).</summary>
        public float[][] values = System.Array.Empty<float[]>();
    }

    /// <summary>
    /// 유물 정의 조회 — 표 자체는 구글 시트 → `Assets/Resources/Relics/RelicTable.csv`(<see cref="RelicSheet"/>, 2026-12-10 코드 표에서 옮김).
    /// 2026-11-19 테스트 유물(GPT와 3차 논의, 사용자 확정)로 시작했고, 팀원 기획서가 오면 시트에서 갈아 끼운다.
    ///
    /// - 보유 = 적용(장착 칸 없음). 같은 유물을 또 얻으면 **랭크**가 오른다 — 상한 일반·희귀 3, 영웅·전설 2.
    /// - 캐릭터 유물은 그 캐릭터일 때만, 갈래 유물은 그 갈래를 골랐을 때만 켜진다(<see cref="Relics.Rank"/>).
    /// - 뽑기 확률은 Figma 70/27/2/1%.
    /// </summary>
    public static class ItemDatabase
    {
        /// <summary>뽑기 등급 가중치 — Figma "시공 유물 소환"(32:17) 노말 70·레어 27·에픽 2·레전드 1%.</summary>
        public static int Weight(ItemGrade g) => g switch
        {
            ItemGrade.Common => 70,
            ItemGrade.Rare => 27,
            ItemGrade.Epic => 2,
            ItemGrade.Legend => 1,
            _ => 0,
        };

        /// <summary>랭크 상한 — 일반·희귀 3, 영웅·전설 2. 상한에 닿으면 각성.</summary>
        public static int Cap(ItemGrade g) => g switch
        {
            ItemGrade.Common => 3,
            ItemGrade.Rare => 3,
            ItemGrade.Epic => 2,
            ItemGrade.Legend => 2,
            _ => 0,
        };

        public static string GradeName(ItemGrade g) => g switch
        {
            ItemGrade.Common => "노말",
            ItemGrade.Rare => "레어",
            ItemGrade.Epic => "에픽",
            ItemGrade.Legend => "레전드",
            _ => "?",
        };

        public static Color GradeColor(ItemGrade g) => g switch
        {
            ItemGrade.Common => new Color(0.62f, 0.71f, 0.63f),
            ItemGrade.Rare => new Color(0.44f, 0.78f, 1f),
            ItemGrade.Epic => new Color(0.79f, 0.54f, 1f),
            ItemGrade.Legend => new Color(1f, 0.77f, 0.30f),
            _ => Color.white,
        };

        public static string OwnerName(RelicOwner o) => o switch
        {
            RelicOwner.Mage => "마법사",
            RelicOwner.Gunner => "메카닉",
            RelicOwner.Blade => "섬영",
            _ => "공용",
        };

        public static string BranchName(RelicBranch b) => b switch
        {
            RelicBranch.Base => "기본공격",
            RelicBranch.Explosion => "폭발",
            RelicBranch.Gravity => "중력",
            RelicBranch.Laser => "레이저",
            RelicBranch.Installer => "설치",
            RelicBranch.Focus => "집중",
            RelicBranch.Storm => "폭풍",
            _ => "",
        };

        static ItemDef[] all;
        static Dictionary<string, ItemDef> byId;

        /// <summary>
        /// 유물 전체 — 표 순서 = 유물 화면 칸 순서. **원본은 구글 시트 → `Resources/Relics/RelicTable.csv`**(<see cref="RelicSheet"/>, 2026-12-10).
        /// 처음 부를 때 한 번 읽는다. 잘못된 줄은 빠지고 오류 로그가 남는다(에디터 메뉴 `ChronoSavior/유물 표/검사`가 미리 잡는다).
        /// </summary>
        public static ItemDef[] All => all ??= Load();

        static ItemDef[] Load()
        {
            var text = Resources.Load<TextAsset>(RelicSheet.ResourcePath);
            if (text == null) { Debug.LogError($"[유물 표] Resources/{RelicSheet.ResourcePath}.csv가 없다"); return System.Array.Empty<ItemDef>(); }
            var errors = new List<string>();
            var defs = RelicSheet.Parse(text.text, errors);
            foreach (var e in errors) Debug.LogError("[유물 표] " + e);
            return defs.ToArray();
        }

        /// <summary>표를 다시 읽게 한다(에디터에서 표를 받은 뒤).</summary>
        public static void Reload() { all = null; byId = null; }

        public static ItemDef Get(string id)
        {
            if (byId == null)
            {
                byId = new Dictionary<string, ItemDef>(All.Length);
                foreach (var d in All) byId[d.id] = d;
            }
            return id != null && byId.TryGetValue(id, out var def) ? def : null;
        }

        public static int CapOf(string id)
        {
            var d = Get(id);
            return d != null ? Cap(d.grade) : 0;
        }
    }
}
