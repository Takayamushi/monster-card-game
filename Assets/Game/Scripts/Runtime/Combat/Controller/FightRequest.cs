using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>
    /// What a fight is started with, and the scene to go back to. Whoever wants a fight sends a request and then loads
    /// the Combat scene, which takes it.
    /// </summary>
    public class FightRequest
    {
        private static FightRequest waiting;

        public FightRequest(EncounterDefinition encounterDefinition, int? monsterLimit = null,
            DeckList playerDeck = null, string returnScene = null)
        {
            EncounterDefinition = encounterDefinition;
            MonsterLimit = monsterLimit;
            PlayerDeck = playerDeck;
            ReturnScene = returnScene;
        }

        public EncounterDefinition EncounterDefinition { get; }

        /// <summary>Null for the Encounter's own limit.</summary>
        public int? MonsterLimit { get; }

        /// <summary>Null for the deck fights use when none is asked for.</summary>
        public DeckList PlayerDeck { get; }

        /// <summary>Null when there is no scene to go back to.</summary>
        public string ReturnScene { get; }

        /// <summary>Leaves a request for the next Combat scene to start.</summary>
        public static void Send(FightRequest fightRequest) => waiting = fightRequest;

        /// <summary>The waiting request, which is then gone. Null when there is none.</summary>
        public static FightRequest Take()
        {
            var fightRequest = waiting;
            waiting = null;
            return fightRequest;
        }

        /// <summary>Entering Play mode can keep static fields, so an old request is dropped then.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => waiting = null;
    }
}
