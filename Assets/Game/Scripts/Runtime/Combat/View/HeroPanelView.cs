using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>Your health, mana, move and attack, bottom left.</summary>
    public class HeroPanelView
    {
        private const string UsedClass = "hero-panel__chip--used";

        private readonly Label healthLabel;
        private readonly VisualElement healthFill;
        private readonly Label manaLabel;
        private readonly VisualElement pipRow;
        private readonly List<ManaPip> manaPips = new List<ManaPip>();
        private readonly VisualElement moveChip;
        private readonly Label moveLabel;
        private readonly VisualElement attackChip;
        private readonly Label attackLabel;

        internal HeroPanelView(VisualElement root)
        {
            var panel = root.Q("hero-panel");
            healthLabel = panel.Q<Label>("hero-health");
            healthFill = panel.Q("hero-health-fill");
            manaLabel = panel.Q<Label>("hero-mana");
            pipRow = panel.Q("hero-pips");
            moveChip = panel.Q("move-chip");
            moveLabel = moveChip.Q<Label>();
            attackChip = panel.Q("attack-chip");
            attackLabel = attackChip.Q<Label>();
        }

        public string HealthText => healthLabel.text;
        public string ManaText => manaLabel.text;
        public IReadOnlyList<ManaPip> ManaPips => manaPips;

        internal void Show(HeroPanelState heroPanelState)
        {
            healthLabel.text = $"{heroPanelState.health} / {heroPanelState.maximumHealth}";
            healthFill.style.width = Length.Percent(heroPanelState.maximumHealth == 0
                ? 0f
                : 100f * heroPanelState.health / heroPanelState.maximumHealth);
            manaLabel.text = $"{heroPanelState.mana} / {heroPanelState.manaOfTurn}";

            while (manaPips.Count < heroPanelState.maximumMana)
            {
                var manaPip = new ManaPip();
                manaPip.AddToClassList("hero-panel__pip");
                manaPips.Add(manaPip);
                pipRow.Add(manaPip);
            }

            for (var index = 0; index < manaPips.Count; index++)
            {
                manaPips[index].State = index < heroPanelState.mana - heroPanelState.manaToSpend
                    ? ManaPipState.Available
                    : index < heroPanelState.mana ? ManaPipState.WouldSpend
                    : index < heroPanelState.manaOfTurn ? ManaPipState.Spent
                    : ManaPipState.Later;
            }

            ShowChip(moveChip, moveLabel, "Move", heroPanelState.isMoveReady);
            ShowChip(attackChip, attackLabel, "Attack", heroPanelState.isAttackReady);
        }

        private static void ShowChip(VisualElement chip, Label label, string actionName, bool isReady)
        {
            chip.EnableInClassList(UsedClass, !isReady);
            label.text = $"{actionName} {(isReady ? "ready" : "used")}";
        }
    }
}
