using System;
using Game.Cards;
using Game.Combat.View;
using Game.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        private DeckList requestedDeck;
        private int? requestedMonsterLimit;
        private string returnScene;

        public Encounter Encounter { get; private set; }
        public CombatView CombatView => combatView;

        /// <summary>The line-up on the board now.</summary>
        public EncounterDefinition ShownLineUp { get; private set; }

        /// <summary>Whether the fight was asked for by a scene that can be gone back to.</summary>
        public bool CanGoBack => !string.IsNullOrEmpty(returnScene);

        /// <summary>A line-up was put on the board.</summary>
        public event Action LineUpStarted;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(EncounterDefinition firstLineUp, CombatView view)
        {
            lineUp = firstLineUp;
            combatView = view;
        }

        public void StartLineUp(EncounterDefinition encounterDefinition, DeckList playerDeck = null,
            int? monsterLimit = null)
        {
            requestedDeck = playerDeck;
            requestedMonsterLimit = monsterLimit;
            var gameDatabase = GameDatabase.Load();
            var encounter = new Encounter(encounterDefinition, gameDatabase.settings,
                playerDeck ?? PrototypeDeck.Create(gameDatabase), monsterLimit: monsterLimit);
            var actionReport = encounter.PerformAction(new PlaceHeroAction(heroSquare));
            if (!actionReport.IsAllowed)
                Debug.LogError($"The hero cannot start on {heroSquare}: {actionReport.ActionRefusal}.", this);
            Encounter = encounter;
            ShownLineUp = encounterDefinition;
            combatView.Show(encounter);
            LineUpStarted?.Invoke();
        }

        /// <summary>Starts the shown line-up from its beginning, with the same deck and monster limit.</summary>
        public void Restart() => StartLineUp(ShownLineUp, requestedDeck, requestedMonsterLimit);

        /// <summary>Leaves the fight for the scene that asked for it. Does nothing when none did.</summary>
        public void GoBack()
        {
            if (CanGoBack)
                SceneManager.LoadScene(returnScene);
        }

        /// <summary>Starts the requested fight, or the one set in the Inspector when none was requested.</summary>
        private void Start()
        {
            var fightRequest = FightRequest.Take();
            if (fightRequest == null)
            {
                StartLineUp(lineUp);
                return;
            }

            returnScene = fightRequest.ReturnScene;
            StartLineUp(fightRequest.EncounterDefinition, fightRequest.PlayerDeck, fightRequest.MonsterLimit);
        }
    }
}
