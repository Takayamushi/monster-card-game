using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Game.Data.Tests
{
    public class GameDataTests
    {
        [Test]
        public void CommittedDataLoadsWithEveryKindOfEntry()
        {
            var data = GameDataLoader.Load();

            Assert.IsNotEmpty(data.Monsters);
            Assert.IsNotEmpty(data.Equipment);
            Assert.IsNotEmpty(data.Abilities);
            Assert.IsNotEmpty(data.Encounters);
            Assert.AreEqual(SettingIds.Count, data.Settings.Length);
            Assert.Greater(data.WholeSetting(SettingIds.HeroHealth), 0);
            Assert.IsNotEmpty(data.Encounter("ENC-001").monsters);
            Assert.IsNotEmpty(data.Monster("MON-001").name);
        }

        [Test]
        public void UnknownBehaviourIsReported()
        {
            var data = GameDataLoader.Load();
            data.Monsters[0].behaviourId = "BEH-999";

            AssertReported(data, "unknown behaviour");
        }

        [Test]
        public void UnknownEffectIsReported()
        {
            var data = GameDataLoader.Load();
            data.Abilities[0].effect = "Explode";

            AssertReported(data, "unknown effect");
        }

        [Test]
        public void ZeroHealthIsReported()
        {
            var data = GameDataLoader.Load();
            data.Monsters[0].health = 0;

            AssertReported(data, "health and range");
        }

        [Test]
        public void RepeatedIdIsReported()
        {
            var data = GameDataLoader.Load();
            data.Monsters[1].id = data.Monsters[0].id;

            AssertReported(data, "used twice");
        }

        [Test]
        public void UnknownMonsterInAnEncounterIsReported()
        {
            var data = GameDataLoader.Load();
            data.Encounters[0].monsters[0].monsterId = "MON-999";

            AssertReported(data, "unknown monster");
        }

        [Test]
        public void SquareOutsideTheGridIsReported()
        {
            var data = GameDataLoader.Load();
            data.Encounters[0].monsters[0].square = "H1";

            AssertReported(data, "not on the grid");
        }

        [Test]
        public void EnemyHeroInAWildEncounterIsReported()
        {
            var data = GameDataLoader.Load();
            var wild = data.Encounters.First(encounter => !encounter.IsLeader);
            wild.enemyHeroHealth = 20;

            AssertReported(data, "cannot have an enemy hero");
        }

        [Test]
        public void MissingSettingIsReported()
        {
            var data = GameDataLoader.Load();
            data.Settings = data.Settings.Where(setting => setting.id != SettingIds.HeroHealth).ToArray();

            AssertReported(data, "SET-001 is missing");
        }

        [Test]
        public void BrokenFileIsReported()
        {
            var problems = new List<string>();

            GameDataLoader.Parse<MonsterDefinition>("monsters", "{ not json", problems);

            Assert.That(problems, Has.Some.Contains("monsters"));
        }

        private static void AssertReported(GameData data, string expected)
        {
            Assert.That(GameDataValidator.Validate(data), Has.Some.Contains(expected));
        }
    }
}
