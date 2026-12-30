using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;
using SharedEngine.Abilities;
using SharedEngine.Stats;
using UnityEngine;

namespace Game.Combat.Tests
{
    /// <summary>Settings, cards and fights made for the tests, so that changing the sheet does not break them.</summary>
    public static class CombatTestData
    {
        public const int HeroHealth = 20;

        public static Vector2Int Square(int column, int row) => new Vector2Int(column, row);

        public static GameSettings Settings(int heroHealth = HeroHealth, int heroAttackRange = 1)
        {
            var settings = ScriptableObject.CreateInstance<GameSettings>();
            settings.heroHealth = heroHealth;
            settings.heroAttackDamage = 2;
            settings.heroMoveDistance = 3;
            settings.heroAttackRange = heroAttackRange;
            settings.gridWidth = 7;
            settings.gridHeight = 7;
            settings.heroStartRows = 2;
            settings.startingMana = 2;
            settings.manaPerTurn = 1;
            settings.maximumMana = 8;
            settings.deckSizeLimit = 20;
            settings.startingHand = 3;
            settings.cardsDrawnPerTurn = 1;
            settings.monsterPlacementDistanceFromHero = 2;
            settings.copiesOfEachMonster = 1;
            settings.copiesOfEachEquipment = 2;
            settings.copiesOfEachAbility = 2;
            settings.playerHeroStatSet = CombatStatSets.Hero(null, settings.heroHealth, settings.heroAttackDamage,
                settings.heroMoveDistance, settings.heroAttackRange, settings.startingMana, settings.manaPerTurn,
                settings.maximumMana);
            return settings;
        }

        public static MonsterCard Monster(int health = 5, int speed = 3, int attackDamage = 3)
        {
            var monsterCard = ScriptableObject.CreateInstance<MonsterCard>();
            monsterCard.cardStatSet = CombatStatSets.Card(null, 0, 0);
            monsterCard.creatureStatSet = CombatStatSets.Creature(null, health, attackDamage, 3, 1, speed);
            monsterCard.cardAbilities = new[] { CardAbility<SummonCreatureScript>() };
            return monsterCard;
        }

        /// <summary>A monster card that acts on its own. The cards from <see cref="Monster"/> pass their turn.</summary>
        public static MonsterCard Behaving(MonsterBehaviour monsterBehaviour, int health = 5, int speed = 3,
            int attackDamage = 3, int moveDistance = 3, int attackRange = 1)
        {
            var monsterCard = Monster(health, speed, attackDamage);
            monsterCard.behaviour = ScriptableObject.CreateInstance<BehaviourDefinition>();
            monsterCard.behaviour.monsterBehaviour = monsterBehaviour;
            SetMoveDistance(monsterCard, moveDistance);
            SetAttackRange(monsterCard, attackRange);
            return monsterCard;
        }

        /// <summary>The same card, with a keyword.</summary>
        public static MonsterCard With(MonsterKeyword monsterKeyword, MonsterCard monsterCard)
        {
            var keyword = ScriptableObject.CreateInstance<KeywordDefinition>();
            keyword.monsterKeyword = monsterKeyword;
            monsterCard.keywords = new[] { keyword };
            return monsterCard;
        }

        public static MonsterCard Healer(int healAmount, int attackRange = 1)
        {
            var monsterCard = Behaving(MonsterBehaviour.Supporter, attackRange: attackRange);
            monsterCard.creatureAbilities = new[] { Heal(healAmount) };
            return monsterCard;
        }

        public static void SetManaCost(CardDefinition card, int manaCost) =>
            card.cardStatSet.SetStartingValue(StatReferences.Load().manaCost, manaCost);

        public static void SetAttackDamage(MonsterCard monsterCard, int attackDamage) =>
            monsterCard.creatureStatSet.SetStartingValue(StatReferences.Load().attackDamage, attackDamage);

        public static void SetMoveDistance(MonsterCard monsterCard, int moveDistance) =>
            monsterCard.creatureStatSet.SetStartingValue(StatReferences.Load().moveDistance, moveDistance);

        public static void SetAttackRange(MonsterCard monsterCard, int attackRange) =>
            monsterCard.creatureStatSet.SetStartingValue(StatReferences.Load().attackRange, attackRange);

        public static EncounterMonster At(MonsterCard monsterCard, int column, int row) =>
            new EncounterMonster { monster = monsterCard, square = Square(column, row) };

        public static EncounterDefinition Wild(params EncounterMonster[] encounterMonsters)
        {
            var encounterDefinition = ScriptableObject.CreateInstance<EncounterDefinition>();
            encounterDefinition.encounterType = EncounterType.Wild;
            encounterDefinition.monsters = encounterMonsters;
            encounterDefinition.playerMonsterLimit = 3;
            return encounterDefinition;
        }

        public static EncounterDefinition Leader(int enemyHeroHealth, Vector2Int enemyHeroSquare,
            params EncounterMonster[] encounterMonsters)
        {
            var encounterDefinition = Wild(encounterMonsters);
            encounterDefinition.encounterType = EncounterType.Leader;
            encounterDefinition.enemyHeroStatSet = CombatStatSets.Hero(null, enemyHeroHealth, 2, 3, 1, 2, 1, 8);
            encounterDefinition.enemyHeroSquare = enemyHeroSquare;
            return encounterDefinition;
        }

        /// <summary>A Leader alone on D7, with one copy of each of these cards.</summary>
        public static EncounterDefinition LeaderWithDeck(CardDefinition[] startingHand, CardDefinition[] otherCards)
        {
            var encounterDefinition = Leader(HeroHealth, Square(4, 7));
            encounterDefinition.enemyDeck = ScriptableObject.CreateInstance<EnemyDeck>();
            encounterDefinition.enemyDeck.cards = startingHand
                .Select(card => new EnemyDeckCard { card = card, copiesInDeck = 1, copiesInStartingHand = 1 })
                .Concat(otherCards.Select(card => new EnemyDeckCard { card = card, copiesInDeck = 1 }))
                .ToArray();
            return encounterDefinition;
        }

        /// <summary>A fight with the player's hero placed, so it is the hero's turn in round 1.</summary>
        public static Encounter Started(EncounterDefinition encounterDefinition, int column = 4, int row = 1)
        {
            var encounter = new Encounter(encounterDefinition, Settings());
            encounter.PerformAction(new PlaceHeroAction(Square(column, row)));
            return encounter;
        }

        public static CardAbilityDefinition Damage(int damage) =>
            ChangeStats(Instant(StatReferences.Load().health, -damage));

        public static CardAbilityDefinition Heal(int healAmount) =>
            ChangeStats(Instant(StatReferences.Load().health, healAmount));

        public static CardAbilityDefinition Hold(int durationInTurns) => ChangeStats(HoldEffect(durationInTurns));

        public static CardAbilityDefinition Push(int pushDistance) => CardAbility<PushScript>(pushDistance);

        public static CardAbilityDefinition Jump() => CardAbility<JumpScript>();

        public static CardAbilityDefinition ChooseTarget(int durationInTurns) =>
            CardAbility<ChooseTargetScript>(durationInTurns: durationInTurns);

        public static CardAbilityDefinition HealthBonus(int bonus) =>
            Bonus(StatReferences.Load().maximumHealth, bonus);

        public static CardAbilityDefinition AttackBonus(int bonus) => Bonus(StatReferences.Load().attackDamage, bonus);

        public static CardAbilityDefinition MoveBonus(int bonus) => Bonus(StatReferences.Load().moveDistance, bonus);

        public static CardAbilityDefinition RangeBonus(int bonus) => Bonus(StatReferences.Load().attackRange, bonus);

        public static CardAbilityDefinition BlockDamage(int bonus) => Bonus(StatReferences.Load().blockedDamage, bonus);

        /// <summary>Holds a monster as a card would.</summary>
        public static void HoldStill(Piece piece, int durationInTurns = 1) =>
            piece.AbilityOwner.AbilitySystem.ApplyEffect(HoldEffect(durationInTurns), piece);

        /// <summary>All bonuses become effects of the card's one ability.</summary>
        public static EquipmentCard Equipment(params CardAbilityDefinition[] bonuses)
        {
            var equipmentCard = ScriptableObject.CreateInstance<EquipmentCard>();
            equipmentCard.cardStatSet = CombatStatSets.Card(null, 1, 0);
            var equipItem = CardAbility<EquipItemScript>();
            equipItem.abilityEffects = bonuses.SelectMany(bonus => bonus.abilityEffects).ToArray();
            equipmentCard.cardAbilities = new[] { equipItem };
            return equipmentCard;
        }

        public static AbilityCard Ability(AllowedTarget allowedTarget, int rangeFromHero,
            params CardAbilityDefinition[] cardAbilities)
        {
            var abilityCard = ScriptableObject.CreateInstance<AbilityCard>();
            abilityCard.cardStatSet = CombatStatSets.Card(null, 1, rangeFromHero);
            abilityCard.allowedTarget = allowedTarget;
            abilityCard.cardAbilities = cardAbilities;
            return abilityCard;
        }

        private static CardAbilityDefinition CardAbility<TScript>(int effectAmount = 0, int durationInTurns = 0)
            where TScript : CardAbilityScript
        {
            var cardAbility = ScriptableObject.CreateInstance<CardAbilityDefinition>();
            cardAbility.name = typeof(TScript).Name;
            cardAbility.abilityScript = ScriptableObject.CreateInstance<TScript>();
            cardAbility.effectAmount = effectAmount;
            cardAbility.durationInTurns = durationInTurns;
            return cardAbility;
        }

        private static CardAbilityDefinition ChangeStats(AbilityEffect abilityEffect)
        {
            var cardAbility = CardAbility<ChangeStatsScript>();
            cardAbility.abilityEffects = new[] { abilityEffect };
            return cardAbility;
        }

        private static CardAbilityDefinition Bonus(StatDefinition statDefinition, int bonus)
        {
            var cardAbility = CardAbility<EquipItemScript>();
            cardAbility.abilityEffects = new[]
            {
                Effect(AbilityEffectDurationType.UntilRemoved, statDefinition, StatModifierOperation.Add, bonus)
            };
            return cardAbility;
        }

        private static AbilityEffect Instant(StatDefinition statDefinition, int amount) =>
            Effect(AbilityEffectDurationType.Instant, statDefinition, StatModifierOperation.Add, amount);

        private static AbilityEffect HoldEffect(int durationInTurns) => Effect(AbilityEffectDurationType.Timed,
            StatReferences.Load().moveDistance, StatModifierOperation.Override, 0, durationInTurns);

        private static AbilityEffect Effect(AbilityEffectDurationType durationType, StatDefinition statDefinition,
            StatModifierOperation operation, int amount, int durationInTurns = 0)
        {
            var abilityEffect = ScriptableObject.CreateInstance<AbilityEffect>();
            abilityEffect.name = statDefinition.name;
            abilityEffect.durationType = durationType;
            abilityEffect.duration = durationInTurns;
            abilityEffect.modifiers = new[] { new AbilityEffectModifier(statDefinition, operation, amount) };
            return abilityEffect;
        }

        /// <summary>
        /// Like <see cref="Started"/>, with these cards, at most three, in hand. A deck needs a full starting hand, so
        /// monsters too dear to ever play make up the rest.
        /// </summary>
        public static Encounter StartedWithCards(EncounterDefinition encounterDefinition,
            params CardDefinition[] cards)
        {
            var startingHand = cards.ToList();
            while (startingHand.Count < Settings().startingHand)
            {
                var filler = Monster();
                SetManaCost(filler, 99);
                startingHand.Add(filler);
            }
            var encounter = new Encounter(encounterDefinition, Settings(),
                new DeckList(startingHand, startingHand));
            encounter.PerformAction(new PlaceHeroAction(Square(4, 1)));
            return encounter;
        }

        /// <summary>The number of this card in the player's hand.</summary>
        public static int InHand(Encounter encounter, CardDefinition card) =>
            encounter.CardsOf(CombatSide.Player).Piles.Hand.First(cardInstance => cardInstance.Card == card)
                .CardNumber;

        public static int PlayerHeroNumber(Encounter encounter) => encounter.FindHero(CombatSide.Player).PieceNumber;

        /// <summary>Ends the turn of whoever has it.</summary>
        public static ActionReport EndTurn(Encounter encounter)
        {
            var activePieceNumber = encounter.TurnOrder.ActivePieceNumber;
            return encounter.FindPiece(activePieceNumber) is HeroPiece
                ? encounter.PerformAction(new EndHeroTurnAction(activePieceNumber))
                : encounter.PerformAction(new TakeMonsterTurnAction());
        }

        /// <summary>Ends turns until this monster has had its next one, and tells what happened on it.</summary>
        public static ActionReport PlayMonsterTurn(Encounter encounter, int pieceNumber)
        {
            for (var turn = 0; turn < 20 && encounter.TurnOrder.ActivePieceNumber != pieceNumber; turn++)
                EndTurn(encounter);
            return EndTurn(encounter);
        }

        /// <summary>What a monster would do if it acted now.</summary>
        internal static MonsterPlan PlanOf(Encounter encounter, int pieceNumber) =>
            MonsterPlanner.Plan(encounter, (MonsterPiece)encounter.FindPiece(pieceNumber));

        /// <summary>Where a plan ends, what the monster does there and to whom.</summary>
        internal static (Vector2Int, MonsterActType, int) Summary(MonsterPlan monsterPlan) =>
            (monsterPlan.Path[monsterPlan.Path.Count - 1], monsterPlan.MonsterActType, monsterPlan.TargetPieceNumber);

        /// <summary>What a report says happened, as text, so that two reports can be compared.</summary>
        public static string Describe(ActionReport actionReport) => Describe(actionReport.CombatResults);

        public static string Describe(IEnumerable<CombatResult> combatResults) => string.Join("; ",
            combatResults.Select(combatResult => combatResult.GetType().Name + " " + string.Join(",",
                combatResult.GetType().GetProperties().OrderBy(property => property.Name).Select(property =>
                {
                    var value = property.GetValue(combatResult);
                    return value is IEnumerable<Vector2Int> squares
                        ? string.Join(" ", squares)
                        : value.ToString();
                }))));
    }
}
