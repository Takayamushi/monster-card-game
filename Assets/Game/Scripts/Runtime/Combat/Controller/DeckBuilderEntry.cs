using Game.Cards;
using Game.Cards.Controller;
using Game.Data;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>
    /// Opens the deck builder over the fight and keeps the saved deck for the next one. The in-game menu (T-45) takes
    /// this over.
    /// </summary>
    public class DeckBuilderEntry : MonoBehaviour
    {
        [SerializeField] private CombatSceneController combatSceneController;
        [SerializeField] private CombatHudController combatHudController;
        [SerializeField] private DeckBuilderController deckBuilderController;

        public DeckBuilderController DeckBuilderController => deckBuilderController;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatSceneController sceneController, CombatHudController hudController,
            DeckBuilderController builderController)
        {
            combatSceneController = sceneController;
            combatHudController = hudController;
            deckBuilderController = builderController;
        }

        public void Open()
        {
            if (deckBuilderController.IsOpen)
                return;
            // So that the keys of the deck builder do nothing to the fight behind it.
            combatHudController.enabled = false;
            deckBuilderController.Open(GameDatabase.Load(), combatSceneController.NextDeck);
        }

        private void OnEnable()
        {
            deckBuilderController.Saved += Keep;
            deckBuilderController.Closed += GiveBackTheFight;
        }

        private void OnDisable()
        {
            deckBuilderController.Saved -= Keep;
            deckBuilderController.Closed -= GiveBackTheFight;
        }

        private void Keep(DeckList deckList) => combatSceneController.PlayerDeck = deckList;

        private void GiveBackTheFight() => combatHudController.enabled = true;
    }
}
