namespace Game.Combat
{
    /// <summary>Why an action is not allowed. None when it is allowed.</summary>
    public enum ActionRefusal
    {
        None,
        EncounterOver,
        HeroAlreadyPlaced,
        HeroNotPlaced,
        SquareOutsideGrid,
        SquareOutsideStartRows,
        SquareTaken,
        SquareOutOfReach,
        PieceNotOnGrid,
        NotThisPiecesTurn,
        PieceActsOnItsOwn,
        NoMonsterTurn,
        AlreadyMoved,
        AlreadyAttacked,
        TargetOnOwnSide,
        TargetOutOfRange
    }
}
