using Game.Data;

namespace Game.Combat
{
    /// <summary>A hero, built from the settings.</summary>
    public class HeroPiece : Piece
    {
        internal HeroPiece(int pieceNumber, CombatSide side, int maximumHealth, GameSettings settings)
            : base(pieceNumber, side, maximumHealth, settings.heroAttackDamage, settings.heroMoveDistance,
                settings.heroAttackRange)
        {
        }
    }
}
