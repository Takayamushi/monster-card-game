using System;
using Game.Cards;
using Game.Combat.View;
using Game.Data;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>Starts the chosen line-up, places the hero and shows the fight.</summary>
    public class CombatSceneController : MonoBehaviour
    {
        [SerializeField, Tooltip("The fight shown when the scene starts")]
        private EncounterDefinition lineUp;

        [SerializeField, Tooltip("Column and row, counted from 1. Row 1 is the player's side")]
        private Vector2Int heroSquare = new Vector2Int(4, 1);

        [SerializeField] private CombatView combatView;

        public Encounter Encounter { get; private set; }
        public CombatView CombatView => combatView;

        /// <summary>
        /// The deck the player saved, used by the fights started from now on. Null until one is saved. It is lost on
        /// quitting until T-42.4.
        /// </summary>
        public DeckList PlayerDeck { get; set; }

        /// <summary>The deck the next fight gives the player when no other is asked for.</summary>
        public DeckList NextDeck => PlayerDeck ?? PrototypeDeck.Create(GameDatabase.Load());

        /// <summary>The line-up on the board now.</summary>
        public EncounterDefinition ShownLineUp { get; private set; }

        /// <summary>A line-up was put on the board.</summary>
        public event Action LineUpStarted;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(EncounterDefinition firstLineUp, CombatView view)
        {
            lineUp = firstLineUp;
            combatView = view;
        }

        public void StartLineUp(EncounterDefinition encounterDefinition, DeckList playerDeck = null)
        {
            var gameDatabase = GameDatabase.Load();
            var encounter = new Encounter(encounterDefinition, gameDatabase.settings,
                playerDeck ?? NextDeck);
            var actionReport = encounter.PerformAction(new PlaceHeroAction(heroSquare));
            if (!actionReport.IsAllowed)
                Debug.LogError($"The hero cannot start on {heroSquare}: {actionReport.ActionRefusal}.", this);
            Encounter = encounter;
            ShownLineUp = encounterDefinition;
            combatView.Show(encounter);
            LineUpStarted?.Invoke();
        }

        private void Start() => StartLineUp(lineUp);
    }
}
