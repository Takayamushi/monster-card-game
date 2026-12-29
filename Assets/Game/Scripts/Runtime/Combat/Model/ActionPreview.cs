namespace Game.Combat
{
    /// <summary>
    /// What an action would do, found by performing it on a copy of the fight. Use it through
    /// <see cref="Encounter.PreviewAction"/>.
    /// </summary>
    public class ActionPreview
    {
        private ActionPreview(ActionReport actionReport, Encounter outcome)
        {
            ActionReport = actionReport;
            Outcome = outcome;
        }

        /// <summary>Why it is refused, or everything that would happen.</summary>
        public ActionReport ActionReport { get; }

        /// <summary>The copy of the fight as it would be afterwards.</summary>
        public Encounter Outcome { get; }

        internal static ActionPreview Create(Encounter encounter, CombatAction combatAction)
        {
            var copy = encounter.Copy();
            return new ActionPreview(copy.PerformAction(combatAction), copy);
        }
    }
}
