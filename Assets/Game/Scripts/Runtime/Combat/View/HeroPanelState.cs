namespace Game.Combat.View
{
    /// <summary>What the panel in the bottom left shows.</summary>
    public struct HeroPanelState
    {
        public int health;
        public int maximumHealth;
        public int mana;
        public int manaOfTurn;
        public int maximumMana;

        /// <summary>The mana the selected card would spend, 0 for none.</summary>
        public int manaToSpend;

        public bool isMoveReady;
        public bool isAttackReady;
    }
}
