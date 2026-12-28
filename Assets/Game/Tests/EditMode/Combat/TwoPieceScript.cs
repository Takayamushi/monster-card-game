using System.Collections.Generic;
using System.Linq;

namespace Game.Combat.Tests
{
    /// <summary>A made-up splash: the main target and every other piece on its side.</summary>
    internal class TwoPieceScript : ChangeStatsScript
    {
        internal override IEnumerable<Piece> FindPieces(CombatAbilityContext context) => context.Encounter.Pieces
            .Where(piece => piece.Side == context.TargetPiece.Side)
            .OrderByDescending(piece => piece == context.TargetPiece);
    }
}
