using System.Linq;
using Game.Cards;
using Game.Data;

namespace Game.Combat
{
    /// <summary>A monster, built from its card.</summary>
    public class MonsterPiece : Piece
    {
        internal MonsterPiece(int pieceNumber, CombatSide side, MonsterCard monsterCard, CardInstance cardInPlay)
            : base(pieceNumber, side, Definitions.creatureStatSet)
        {
            MonsterCard = monsterCard;
            CardInPlay = cardInPlay;
            SetBaseValue(Definitions.maximumHealth, monsterCard.health);
            SetBaseValue(Definitions.health, monsterCard.health);
            SetBaseValue(Definitions.attackDamage, monsterCard.attackDamage);
            SetBaseValue(Definitions.moveDistance, monsterCard.moveDistance);
            SetBaseValue(Definitions.attackRange, monsterCard.attackRange);
            SetBaseValue(Definitions.speed, monsterCard.speed);
        }

        /// <summary>Only read. The fight changes the piece, never the card.</summary>
        public MonsterCard MonsterCard { get; }

        /// <summary>
        /// The card that goes to the discard pile when the monster is defeated. Null when it did not come from a deck.
        /// </summary>
        public CardInstance CardInPlay { get; }

        public int Speed => ValueOf(Definitions.speed);

        /// <summary>The round it was placed in, 0 before the first. See <see cref="CanActInRound"/>.</summary>
        public int PlacedInRound { get; internal set; }

        /// <summary>How many more of its own turns it cannot move on.</summary>
        public int TurnsHeld { get; internal set; }

        /// <summary>The opponent it was told to attack, or 0 when it chooses for itself.</summary>
        public int ChosenTargetPieceNumber { get; internal set; }

        /// <summary>How many more of its own turns the chosen target lasts.</summary>
        public int TurnsWithChosenTarget { get; internal set; }

        /// <summary>The round of its latest Watchful hit, 0 before the first. It has one hit per round.</summary>
        public int LastWatchfulHitRound { get; internal set; }

        /// <summary>How much health it gives an ally instead of attacking, 0 when it cannot heal.</summary>
        public int HealAmount => MonsterCard.cardEffects.Where(entry => entry.effect is HealAllyEffect)
            .Sum(entry => entry.effectAmount);

        public BehaviourDefinition Behaviour => MonsterCard.behaviour;

        /// <summary>Null for a monster without a keyword.</summary>
        public KeywordDefinition Keyword => MonsterCard.keyword;

        public bool HasKeyword(MonsterKeyword monsterKeyword) =>
            Keyword != null && Keyword.monsterKeyword == monsterKeyword;

        /// <summary>It takes turns from the round after it is placed. Battle-Ready lets it act at once.</summary>
        internal bool CanActInRound(int round) =>
            PlacedInRound < round || HasKeyword(MonsterKeyword.BattleReady);

        /// <summary>Counts down what lasts a number of its turns. Called when its turn ends.</summary>
        internal void EndOwnTurn()
        {
            if (TurnsHeld > 0)
                TurnsHeld--;
            if (TurnsWithChosenTarget > 0 && --TurnsWithChosenTarget == 0)
                ChosenTargetPieceNumber = 0;
        }
    }
}
