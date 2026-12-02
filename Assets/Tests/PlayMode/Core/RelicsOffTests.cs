using NUnit.Framework;
using ChronoSavior.Core;

namespace ChronoSavior.Tests.PlayMode
{
    /// <summary>
    /// 유물 전체 끄기(2026-12-02 사용자 "다 유물 빼 UI도 빼버리고") — 꺼지면 유물 효과·능력치 유물이 모두 0. 유물 뽑기(로비 가챠)는 그대로 둔다(사용자 2026-12-02 "뽑기는 놔둬야지").
    /// 테스트 전체는 유물을 켠 채로 돌므로(<see cref="TestSaveSandbox"/>) 여기서만 껐다가 되돌린다.
    /// </summary>
    public class RelicsOffTests
    {
        [SetUp]
        public void Setup()
        {
            var p = new PlayerProfile { character = CharacterId.Mage, mageBranch = MageBranch.Explosion };
            foreach (var d in ItemDatabase.All)
                while (p.items.Count(d.id) < ItemDatabase.Cap(d.grade)) p.items.Add(d.id);
            ProfileService.Replace(p);
        }

        [TearDown]
        public void Teardown()
        {
            Relics.Enabled = true;
            ProfileService.Reset();
        }

        [Test]
        public void Off_AllRelicsAndStatRelicsDoNothing()
        {
            Assume.That(Relics.Rank("flameCrown"), Is.GreaterThan(0), "전제: 켜져 있으면 화염왕관이 켜진다");
            Assume.That(ProfileService.Current.items.Add(ItemStat.Atk), Is.GreaterThan(0f), "전제: 켜져 있으면 능력치 유물이 붙는다");
            Relics.Enabled = false;
            Assert.AreEqual(0, Relics.Rank("flameCrown"), "폭발 전용 화염왕관 꺼짐");
            Assert.AreEqual(0, Relics.Rank("paperBirds"), "공용 종이새 떼 꺼짐");
            Assert.AreEqual(0f, Relics.V("lantern", 0));
            Assert.AreEqual(0, Relics.CharacterSetCount());
            Assert.AreEqual(0f, ProfileService.Current.items.Add(ItemStat.Atk), "능력치 유물도 효과 없음");
            Assert.AreEqual(1f, ProfileService.Current.items.Mul(ItemStat.Atk));
        }
    }
}
