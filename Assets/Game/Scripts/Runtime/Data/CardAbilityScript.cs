using SharedEngine.Abilities;

namespace Game.Data
{
    /// <summary>
    /// What an ability on a card does, shared by every card that uses it. The fight's rules are in the Combat model.
    /// A new script needs a <see cref="SheetScriptAttribute"/>.
    /// </summary>
    public abstract class CardAbilityScript : AbilityScript
    {
    }
}
