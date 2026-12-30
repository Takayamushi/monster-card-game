using System.Linq;
using Game.Data;
using Game.Data.Editor;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>What a card sets for the selected effect, how it reads, and the cards that have it.</summary>
    public class EffectFactsView
    {
        private const string HiddenClass = "card-editor__hidden";

        public EffectFactsView(VisualElement parent)
        {
            Root = new VisualElement();
            parent.Add(Root);
            CardEditorLayouts.CloneInto(Root, "EffectFacts");
        }

        public VisualElement Root { get; }

        public void Show(CardEffectDefinition effect, CardCatalog catalog)
        {
            Root.Q<Label>("each-card-sets").text = (effect.UsesAmount, effect.UsesDuration) switch
            {
                (true, true) => "Amount and Turns",
                (true, false) => "Amount",
                (false, true) => "Turns",
                _ => "Nothing"
            };

            var cards = CardUsage.Of(effect, catalog.Cards);
            var first = cards.FirstOrDefault();
            Root.Q("reads").EnableInClassList(HiddenClass, first == null);
            if (first != null)
            {
                var entry = first.effects.First(cardEntry => cardEntry.effect == effect);
                Root.Q<Label>("reads-title").text = $"On {first.displayName} it reads";
                Root.Q<Label>("reads-text").text = $"“{CardAbilityAssets.Describe(entry, first.RangeFromHero)}”";
            }

            Root.Q<Label>("used-by").text =
                cards.Count == 0 ? "No card yet" : string.Join(" · ", cards.Select(card => card.displayName));
            Root.Q("used-by-hint").EnableInClassList(HiddenClass, cards.Count == 0);
        }
    }
}
