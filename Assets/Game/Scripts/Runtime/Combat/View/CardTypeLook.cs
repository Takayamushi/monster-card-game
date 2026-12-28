using Game.Data;

namespace Game.Combat.View
{
    /// <summary>The name, shape and style class of each card type.</summary>
    internal static class CardTypeLook
    {
        internal static string NameOf(CardDefinition card) => card switch
        {
            MonsterCard _ => "Monster",
            EquipmentCard _ => "Equipment",
            _ => "Ability"
        };

        internal static CardIconShape ShapeOf(CardDefinition card) => card switch
        {
            MonsterCard _ => CardIconShape.Circle,
            EquipmentCard _ => CardIconShape.Square,
            _ => CardIconShape.Triangle
        };

        /// <summary>Gives an element the colours of this card type.</summary>
        internal static void Colour(UnityEngine.UIElements.VisualElement element, CardDefinition card)
        {
            element.EnableInClassList("card-type--monster", card is MonsterCard);
            element.EnableInClassList("card-type--equipment", card is EquipmentCard);
            element.EnableInClassList("card-type--ability", card is AbilityCard);
        }
    }
}
