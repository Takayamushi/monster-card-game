namespace Game.Combat.View
{
    /// <summary>What a piece is called on screen.</summary>
    public static class PieceName
    {
        public static string Of(Piece piece) => piece is MonsterPiece monsterPiece
            ? monsterPiece.MonsterCard.displayName
            : piece.Side == CombatSide.Player ? "Your Cardmancer" : "Enemy Cardmancer";
    }
}
