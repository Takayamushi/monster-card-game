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

        /// <summary>Static, so that it outlives the scene when the player leaves for another one.</summary>
        private static DeckList savedDeck;

        private DeckList requestedDeck;
        private int? requestedMonsterLimit;
        private string returnScene;

        public Encounter Encounter { get; private set; }
        public CombatView CombatView => combatView;

        /// <summary>
        /// The deck the player saved, used by the fights started from now on. Null until one is saved. It is lost on
        /// quitting until T-42.4.
        /// </summary>
        public DeckList PlayerDeck
        {
            get => savedDeck;
            set => savedDeck = value;
        }

        /// <summary>The deck the next fight gives the player when no other is asked for.</summary>
        public DeckList NextDeck => PlayerDeck ?? PrototypeDeck.Create(GameDatabase.Load());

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
                playerDeck ?? NextDeck, monsterLimit: monsterLimit);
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

        /// <summary>Entering Play mode can keep static fields, so the saved deck is dropped then.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => savedDeck = null;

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
