namespace Game.Combat
{
    /// <summary>A piece got health back.</summary>
    public class PieceHealedResult : CombatResult
    {
        internal PieceHealedResult(int pieceNumber, int healthRestored, int health)
        {
            PieceNumber = pieceNumber;
            HealthRestored = healthRestored;
            Health = health;
        }

        public int PieceNumber { get; }
        public int HealthRestored { get; }
        public int Health { get; }
    }
}
