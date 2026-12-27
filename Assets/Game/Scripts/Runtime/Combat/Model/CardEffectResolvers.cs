using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Combat
{
    /// <summary>Finds the resolver of each one-time effect. A new kind of effect is added here.</summary>
    internal static class CardEffectResolvers
    {
        private static readonly Dictionary<Type, CardEffectResolver> ResolversByEffect =
            new Dictionary<Type, CardEffectResolver>
            {
                { typeof(DamageEffect), new DamageResolver() },
                { typeof(HealEffect), new HealResolver() },
                { typeof(JumpEffect), new JumpResolver() },
                { typeof(PushEffect), new PushResolver() },
                { typeof(ChooseTargetEffect), new ChooseTargetResolver() },
                { typeof(HoldEffect), new HoldResolver() }
            };

        internal static CardEffectResolver For(CardEffect cardEffect) => ResolversByEffect[cardEffect.GetType()];

        internal static bool Has(Type effectType) => ResolversByEffect.ContainsKey(effectType);
    }
}
