using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Simulation
{
    /// <summary>Everything that decides how one simulated fight goes.</summary>
    public class FightSetup
    {
        public DeckList PlayerDeck;
        public int RandomSeed;
        public Vector2Int PlayerHeroSquare;
        public EnemyAiTemplate PlayerAiTemplate;
        public EnemyAiTemplate RivalAiTemplate;

        /// <summary>The player's side puts its monsters on any allowed square.</summary>
        public bool PlayerPlacesAtRandom;
    }
}
