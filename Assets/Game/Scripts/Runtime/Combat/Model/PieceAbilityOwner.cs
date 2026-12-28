using SharedEngine.Abilities;
using SharedEngine.Stats;

namespace Game.Combat
{
    /// <summary>
    /// Holds a piece's ability system. It is kept apart from <see cref="Piece"/> so that only the Combat model can
    /// change a piece.
    /// </summary>
    internal sealed class PieceAbilityOwner : IAbilitySystemOwner
    {
        internal PieceAbilityOwner(StatSet statSet) : this(new AbilitySystem(new StatCollection(statSet)))
        {
        }

        private PieceAbilityOwner(AbilitySystem abilitySystem) => AbilitySystem = abilitySystem;

        public AbilitySystem AbilitySystem { get; }

        internal PieceAbilityOwner Copy() =>
            new PieceAbilityOwner(AbilitySystem.Copy(AbilitySystem.StatCollection.Copy()));
    }
}
