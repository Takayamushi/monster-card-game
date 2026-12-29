namespace Game.Combat.Controller
{
    /// <summary>
    /// The one card or square that is open. Pointing at something shows it for as long as the pointer stays; clicking
    /// keeps it open.
    /// </summary>
    public class CombatSelection
    {
        private int pinnedCardNumber;
        private int hoveredCardNumber;
        private int pinnedPieceNumber;
        private int hoveredPieceNumber;
        private UnityEngine.Vector2Int? pinnedSquare;
        private UnityEngine.Vector2Int? hoveredSquare;

        private bool IsHovering => hoveredCardNumber != 0 || hoveredSquare.HasValue;

        /// <summary>The card kept open, or 0, whatever is pointed at.</summary>
        public int PinnedCardNumber => pinnedCardNumber;

        /// <summary>The piece kept open, or 0, whatever is pointed at.</summary>
        public int PinnedPieceNumber => pinnedPieceNumber;

        /// <summary>The card shown, or 0.</summary>
        public int CardNumber => IsHovering ? hoveredCardNumber : pinnedCardNumber;

        /// <summary>The piece shown, or 0. It stays shown when it moves.</summary>
        public int PieceNumber => IsHovering ? hoveredPieceNumber : pinnedPieceNumber;

        /// <summary>The square selected, or null. For a piece, where it was when selected.</summary>
        public UnityEngine.Vector2Int? Square => IsHovering ? hoveredSquare : pinnedSquare;

        public void HoverCard(int cardNumber)
        {
            hoveredCardNumber = cardNumber;
            hoveredPieceNumber = 0;
            hoveredSquare = null;
        }

        /// <summary>Points at a square and the piece on it, or at nothing for null.</summary>
        public void HoverSquare(UnityEngine.Vector2Int? square, int pieceNumber)
        {
            hoveredSquare = square;
            hoveredPieceNumber = pieceNumber;
            hoveredCardNumber = 0;
        }

        /// <summary>Keeps a card open, or closes it when it is open already.</summary>
        public void PressCard(int cardNumber)
        {
            var wasPinned = pinnedCardNumber == cardNumber;
            Close();
            if (!wasPinned)
                pinnedCardNumber = cardNumber;
        }

        /// <summary>Keeps a piece or an empty square open, or closes it when it is open already.</summary>
        public void PressSquare(UnityEngine.Vector2Int square, int pieceNumber)
        {
            var wasPinned = pieceNumber != 0 ? pinnedPieceNumber == pieceNumber : pinnedSquare == square;
            Close();
            if (wasPinned)
                return;
            pinnedSquare = square;
            pinnedPieceNumber = pieceNumber;
        }

        public void Close()
        {
            pinnedCardNumber = hoveredCardNumber = 0;
            pinnedPieceNumber = hoveredPieceNumber = 0;
            pinnedSquare = hoveredSquare = null;
        }
    }
}
