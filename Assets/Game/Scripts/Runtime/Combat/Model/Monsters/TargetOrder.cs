using System.Collections.Generic;
using System.Linq;

namespace Game.Combat
{
    /// <summary>How equal targets are told apart: less health first, then the one placed first.</summary>
    internal static class TargetOrder
    {
        internal static IOrderedEnumerable<Piece> ThenByTargetOrder(this IOrderedEnumerable<Piece> pieces) =>
            pieces.ThenBy(piece => piece.Health).ThenBy(piece => piece.PieceNumber);

        /// <summary>The piece with the least health, or null when there are none.</summary>
        internal static Piece Weakest(IEnumerable<Piece> pieces) =>
            pieces.OrderBy(piece => piece.Health).ThenBy(piece => piece.PieceNumber).FirstOrDefault();
    }
}
