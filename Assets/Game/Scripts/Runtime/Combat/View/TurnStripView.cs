using System.Collections.Generic;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The steps of a round along the top, and the round number.</summary>
    public class TurnStripView
    {
        private const string CurrentClass = "turn-strip__step--current";
        private const string HiddenClass = "turn-strip__hidden";

        private readonly Label roundLabel;
        private readonly List<VisualElement> steps = new List<VisualElement>();

        internal TurnStripView(VisualElement root)
        {
            var strip = root.Q("turn-strip");
            roundLabel = strip.Q<Label>("round");
            // In the order of TurnStep.
            foreach (var stepName in new[] { "player-hero", "player-monsters", "enemy-hero", "enemy-monsters" })
                steps.Add(strip.Q(stepName));
        }

        public string RoundText => roundLabel.text;

        public void Show(EncounterType encounterType, TurnStep turnStep, int round, bool hasStarted = true)
        {
            roundLabel.text = $"Round {(hasStarted ? round : 1)}";
            // A Wild Encounter has no enemy Cardmancer.
            var isWild = encounterType == EncounterType.Wild;
            steps[(int)TurnStep.EnemyHero].EnableInClassList(HiddenClass, isWild);
            var number = 0;
            for (var index = 0; index < steps.Count; index++)
            {
                if (!steps[index].ClassListContains(HiddenClass))
                    steps[index].Q<Label>("number").text = (++number).ToString();
                steps[index].EnableInClassList(CurrentClass, hasStarted && index == (int)turnStep);
            }
        }
    }
}
