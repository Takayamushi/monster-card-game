namespace SharedEngine.Abilities.Tests
{
    internal class RefusingScript : AbilityScript
    {
        public override bool CanExecute(Ability ability, AbilityContext abilityContext) => false;

        public override void Execute(Ability ability, AbilityContext abilityContext)
        {
        }
    }
}
