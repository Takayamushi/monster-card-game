using System;
using System.Collections.Generic;

namespace SharedEngine.Abilities
{
    /// <summary>One use of an ability. A game derives from it to add more, such as a chosen position.</summary>
    public class AbilityContext
    {
        public IAbilitySystemOwner Owner { get; }
        public IReadOnlyList<IAbilitySystemOwner> Targets { get; }

        public AbilityContext(IAbilitySystemOwner owner, params IAbilitySystemOwner[] targets)
        {
            Owner = owner ?? throw new ArgumentNullException(nameof(owner));
            Targets = targets ?? throw new ArgumentNullException(nameof(targets));
        }
    }
}
