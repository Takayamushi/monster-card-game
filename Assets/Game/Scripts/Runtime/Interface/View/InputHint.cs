using UnityEngine.UIElements;

namespace Game.Interface.View
{
    /// <summary>
    /// The name of the key or gamepad button that does an action, shown beside or inside its button. Without a name it
    /// takes no room. Its looks are in InputGlyph.uss.
    /// </summary>
    [UxmlElement]
    public partial class InputHint : Label
    {
        private const string HiddenClass = "input-glyph--hidden";
        private const string RoundClass = "input-glyph--round";

        public InputHint()
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("input-glyph");
            AddToClassList("input-hint");
            ButtonName = null;
        }

        /// <summary>Null or empty hides the hint. The four face buttons of a gamepad are round.</summary>
        public string ButtonName
        {
            get => text;
            set
            {
                text = value ?? "";
                EnableInClassList(HiddenClass, text.Length == 0);
                EnableInClassList(RoundClass, text == "A" || text == "B" || text == "X" || text == "Y");
            }
        }
    }
}
