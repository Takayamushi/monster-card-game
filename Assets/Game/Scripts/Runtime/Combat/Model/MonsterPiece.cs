using Game.Data;

namespace Game.Combat
{
    /// <summary>A monster, built from its card.</summary>
    public class MonsterPiece : Piece
    {
        internal MonsterPiece(int pieceNumber, CombatSide side, MonsterCard monsterCard)
            : base(pieceNumber, side, monsterCard.health, monsterCard.attackDamage, monsterCard.moveDistance,
                monsterCard.attackRange)
        {
            MonsterCard = monsterCard;
            Speed = monsterCard.speed;
        }

        /// <summary>Only read. The fight changes the piece, never the card.</summary>
        public MonsterCard MonsterCard { get; }

        public int Speed { get; internal set; }

        /// <summary>The round it was placed in, 0 before the first. It takes turns from the round after.</summary>
        public int PlacedInRound { get; internal set; }
        public BehaviourDefinition Behaviour => MonsterCard.behaviour;

        /// <summary>Null for a monster without a keyword.</summary>
        public KeywordDefinition Keyword => MonsterCard.keyword;
    }
}
