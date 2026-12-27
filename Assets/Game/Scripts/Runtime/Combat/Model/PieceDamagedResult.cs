namespace Game.Combat
{
    /// <summary>A piece lost health.</summary>
    public class PieceDamagedResult : CombatResult
    {
        internal PieceDamagedResult(int pieceNumber, int damage, int healthLeft)
        {
            PieceNumber = pieceNumber;
            Damage = damage;
            HealthLeft = healthLeft;
        }

        public int PieceNumber { get; }
        public int Damage { get; }
        public int HealthLeft { get; }
    }
}
