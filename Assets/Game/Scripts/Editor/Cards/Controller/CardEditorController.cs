using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>Turns the window's input into changes to cards and effects, and keeps what it shows up to date.</summary>
    public class CardEditorController
    {
        private const string TabSetting = "Game.CardEditor.Tab";
        private const string CardSetting = "Game.CardEditor.Card";
        private const string EffectSetting = "Game.CardEditor.Effect";
        private const string SheetUrl = "https://claude.ai/artifact/WetuuFKKNQKN1d8TqCyfkq";
        private const string HiddenClass = "card-editor__hidden";
        private const string NarrowClass = "card-window__columns--narrow";
        private const string SelectedTabClass = "card-window__tab--selected";
        private const float NarrowWidth = 760;

        private readonly CardCatalog catalog;
        private readonly CardEdits edits;
        private readonly CardAssetCommands commands;

        private readonly VisualElement root;
        private readonly Button cardsTab;
        private readonly Button effectsTab;
        private readonly CardListView list;
        private readonly CardHeaderView header;
        private readonly CardDetailView cardDetail;
        private readonly CardFactsView cardFacts;
        private readonly EffectDetailView effectDetail;
        private readonly EffectFactsView effectFacts;

        private CardEditorTab tab;
        private CardDefinition selectedCard;
        private CardEffectDefinition selectedEffect;
        private bool isRefreshQueued;

        public CardEditorController(VisualElement root, CreationHistory creationHistory)
        {
            this.root = root;
            catalog = new CardCatalog();
            edits = new CardEdits(catalog);
            commands = new CardAssetCommands(catalog, creationHistory);

            CardEditorLayouts.CloneInto(root, "CardEditorWindow");
            cardsTab = root.Q<Button>("cards-tab");
            effectsTab = root.Q<Button>("effects-tab");
            cardsTab.clicked += () => ShowTab(CardEditorTab.Cards);
            effectsTab.clicked += () => ShowTab(CardEditorTab.Effects);

            list = new CardListView(root.Q("list"));
            list.SearchChanged += Refresh;
            list.NewRequested += OpenNewMenu;
            list.Selected += Select;
            list.DuplicateRequested += Duplicate;
            list.DeleteRequested += Delete;
            var emptyNew = root.Q<Button>("empty-new");
            emptyNew.clicked += () => OpenNewMenu(emptyNew);

            var main = root.Q("main");
            var side = root.Q("side");
            header = new CardHeaderView(main);
            cardDetail = new CardDetailView(main);
            effectDetail = new EffectDetailView(main);
            cardFacts = new CardFactsView(side);
            effectFacts = new EffectFactsView(side);
            ConnectHeader();
            ConnectCardDetail();
            ConnectEffectDetail();
            cardFacts.OpenSheetRequested += OpenSheet;

            var scroll = root.Q<ScrollView>("scroll");
            scroll.RegisterCallback<GeometryChangedEvent>(change =>
                root.Q("columns").EnableInClassList(NarrowClass, change.newRect.width < NarrowWidth));

            tab = EditorUserSettings.GetConfigValue(TabSetting) == CardEditorTab.Effects.ToString()
                ? CardEditorTab.Effects
                : CardEditorTab.Cards;
            selectedCard = Remembered<CardDefinition>(CardSetting);
            selectedEffect = Remembered<CardEffectDefinition>(EffectSetting);
            Refresh();
        }

        private DataDefinition Selected => tab == CardEditorTab.Cards ? selectedCard : selectedEffect;

        public void Select(DataDefinition definition)
        {
            if (definition is CardDefinition card)
            {
                selectedCard = card;
                tab = CardEditorTab.Cards;
                Remember(CardSetting, card);
            }
            else if (definition is CardEffectDefinition effect)
            {
                selectedEffect = effect;
                tab = CardEditorTab.Effects;
                Remember(EffectSetting, effect);
            }

            EditorUserSettings.SetConfigValue(TabSetting, tab.ToString());
            QueueRefresh();
        }

        public void Reload()
        {
            catalog.Reload();
            QueueRefresh();
        }

        /// <summary>
        /// An undo brings back a card's values, but its abilities have to be built from them again. Undoing a new
        /// card or effect also deletes its file.
        /// </summary>
        public void AfterUndo()
        {
            commands.DeleteUndone();
            foreach (var card in catalog.Cards)
            {
                catalog.Refresh(card);
            }

            foreach (var effect in catalog.Effects)
            {
                CardCatalog.MatchFileName(effect);
            }

            QueueRefresh();
        }

        public void FocusSearch() => list.FocusSearch();

        public void New()
        {
            if (tab == CardEditorTab.Effects)
            {
                NewEffect();
            }
            else
            {
                OpenNewMenu(list.NewButton);
            }
        }

        public void Duplicate()
        {
            if (tab == CardEditorTab.Cards && selectedCard != null)
            {
                Select(commands.Duplicate(selectedCard));
                header.FocusName();
            }
            else if (tab == CardEditorTab.Effects && selectedEffect != null)
            {
                Select(commands.Duplicate(selectedEffect));
            }
        }

        private void Delete()
        {
            var selected = Selected;
            if (selected == null || WhyNotDeleted(selected) != null
                || !EditorUtility.DisplayDialog($"Delete {selected.displayName}?",
                    "Its file is removed. This cannot be undone.", "Delete", "Cancel"))
            {
                return;
            }

            if (selected is CardDefinition card && commands.Delete(card))
            {
                selectedCard = null;
            }
            else if (selected is CardEffectDefinition effect && commands.Delete(effect))
            {
                selectedEffect = null;
            }

            QueueRefresh();
        }

        private string WhyNotDeleted(DataDefinition definition)
        {
            if (definition is CardDefinition card)
            {
                var uses = CardUsage.Of(card, catalog.Database);
                return uses.Count == 0
                    ? null
                    : $"Used in {string.Join(", ", uses)}. Remove it there in the balancing sheet first.";
            }

            var cards = CardUsage.Of((CardEffectDefinition)definition, catalog.Cards);
            return cards.Count == 0
                ? null
                : $"Used by {string.Join(", ", cards.Select(other => other.displayName))}. Remove it from them first.";
        }

        private void OpenNewMenu(VisualElement button)
        {
            if (tab == CardEditorTab.Effects)
            {
                NewEffect();
                return;
            }

            var menu = new GenericDropdownMenu();
            foreach (var cardType in (CardType[])Enum.GetValues(typeof(CardType)))
            {
                menu.AddItem(cardType.ToString(), false, () =>
                {
                    Select(commands.CreateCard(cardType));
                    // The name is ready to type once the card is on screen.
                    root.schedule.Execute(header.FocusName).StartingIn(100);
                });
            }

            menu.DropDown(button.worldBound, button, false);
        }

        private void NewEffect()
        {
            var cardType = selectedEffect == null ? CardType.Ability : selectedEffect.cardType;
            Select(commands.CreateEffect(cardType));
            root.schedule.Execute(header.FocusName).StartingIn(100);
        }

        private void ShowTab(CardEditorTab shownTab)
        {
            tab = shownTab;
            EditorUserSettings.SetConfigValue(TabSetting, tab.ToString());
            QueueRefresh();
        }

        // Redrawing while a list or field is still reporting its own change would pull it from under itself.
        private void QueueRefresh()
        {
            if (isRefreshQueued)
            {
                return;
            }

            isRefreshQueued = true;
            root.schedule.Execute(() =>
            {
                isRefreshQueued = false;
                Refresh();
            });
        }

        private void Refresh()
        {
            cardsTab.EnableInClassList(SelectedTabClass, tab == CardEditorTab.Cards);
            effectsTab.EnableInClassList(SelectedTabClass, tab == CardEditorTab.Effects);
            ShowList();

            var selected = Selected;
            var hasSelection = selected != null;
            var isCard = hasSelection && tab == CardEditorTab.Cards;
            var isEffect = hasSelection && tab == CardEditorTab.Effects;
            root.Q("empty").EnableInClassList(HiddenClass, hasSelection);
            root.Q("scroll").EnableInClassList(HiddenClass, !hasSelection);
            root.Q<Label>("empty-text").text = tab == CardEditorTab.Cards
                ? "Pick a card on the left, or make one."
                : "Pick an effect on the left, or make one.";
            root.Q<Button>("empty-new").text = tab == CardEditorTab.Cards ? "+ New ▾" : "+ New";
            list.NewButton.text = tab == CardEditorTab.Cards ? "+ New ▾" : "+ New";
            cardDetail.Root.EnableInClassList(HiddenClass, !isCard);
            cardFacts.Root.EnableInClassList(HiddenClass, !isCard);
            effectDetail.Root.EnableInClassList(HiddenClass, !isEffect);
            effectFacts.Root.EnableInClassList(HiddenClass, !isEffect);

            if (isCard)
            {
                header.Show(selectedCard, CardProblems.Of(selectedCard, catalog), WhyNotDeleted(selectedCard));
                cardDetail.Show(selectedCard, catalog);
                cardFacts.Show(selectedCard, catalog);
            }
            else if (isEffect)
            {
                header.Show(selectedEffect, CardProblems.Of(selectedEffect, catalog), WhyNotDeleted(selectedEffect));
                effectDetail.Show(selectedEffect, catalog);
                effectFacts.Show(selectedEffect, catalog);
            }
        }

        private void ShowList()
        {
            var search = list.SearchText;
            bool Found(DataDefinition definition) => search == ""
                || (definition.displayName ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

            var groups = new List<CardListGroup>();
            foreach (var cardType in (CardType[])Enum.GetValues(typeof(CardType)))
            {
                var entries = tab == CardEditorTab.Cards
                    ? catalog.Cards.Where(card => card.CardType == cardType && Found(card))
                        .OrderBy(card => card.displayName)
                        .Select(card => new CardListEntry(card.displayName, card,
                            CardProblems.Of(card, catalog).Count))
                        .ToList()
                    : catalog.Effects.Where(effect => effect.cardType == cardType && Found(effect))
                        .OrderBy(effect => effect.displayName)
                        .Select(effect => new CardListEntry(effect.displayName, effect,
                            CardProblems.Of(effect, catalog).Count))
                        .ToList();
                groups.Add(new CardListGroup(
                    tab == CardEditorTab.Cards ? CardNames.Cards(cardType) : CardNames.Effects(cardType), entries));
            }

            var noun = tab == CardEditorTab.Cards ? "card" : "effect";
            var total = tab == CardEditorTab.Cards ? catalog.Cards.Count : catalog.Effects.Count;
            list.Show(groups, Selected, $"{total} {noun}s", $"No {noun} is called “{search}”.");
        }

        private void ConnectHeader()
        {
            header.NameChanged += name =>
            {
                if (tab == CardEditorTab.Cards)
                {
                    edits.SetName(selectedCard, name);
                }
                else
                {
                    edits.SetName(selectedEffect, name);
                }

                QueueRefresh();
            };
            header.ShowRequested += () => EditorGUIUtility.PingObject(Selected);
            header.DuplicateRequested += Duplicate;
            header.DeleteRequested += Delete;
            header.GoToRequested += GoTo;
        }

        private void ConnectCardDetail()
        {
            cardDetail.NumberChanged += (field, value) => Edit(() => edits.SetNumber(selectedCard, field, value));
            cardDetail.TargetChanged += target => Edit(() => edits.SetTarget((AbilityCard)selectedCard, target));
            cardDetail.StatusChanged += status => Edit(() => edits.SetStatus(selectedCard, status));
            cardDetail.BehaviourChanged += behaviour =>
                Edit(() => edits.SetBehaviour((MonsterCard)selectedCard, behaviour));
            cardDetail.KeywordAdded += keyword => Edit(() => edits.AddKeyword((MonsterCard)selectedCard, keyword));
            cardDetail.KeywordChosen += (index, keyword) =>
                Edit(() => edits.SetKeyword((MonsterCard)selectedCard, index, keyword));
            cardDetail.KeywordRemoved += index => Edit(() => edits.RemoveKeyword((MonsterCard)selectedCard, index));
            cardDetail.EffectAdded += effect => Edit(() => edits.AddEffect(selectedCard, effect));
            cardDetail.EffectChosen += (index, effect) => Edit(() => edits.SetEffect(selectedCard, index, effect));
            cardDetail.AmountChanged += (index, amount) => Edit(() => edits.SetAmount(selectedCard, index, amount));
            cardDetail.TurnsChanged += (index, turns) => Edit(() => edits.SetTurns(selectedCard, index, turns));
            cardDetail.EffectRemoved += index => Edit(() => edits.RemoveEffect(selectedCard, index));
            cardDetail.EffectMoved += (from, to) =>
            {
                Edit(() => edits.MoveEffect(selectedCard, from, to));
                // The moved effect keeps the focus, so it can be moved again.
                root.schedule.Execute(() => cardDetail.FocusEffect(to)).StartingIn(100);
            };
        }

        private void ConnectEffectDetail()
        {
            effectDetail.CardTypeChanged += cardType => Edit(() => edits.SetCardType(selectedEffect, cardType));
            effectDetail.ScriptChanged += script => Edit(() => edits.SetScript(selectedEffect, script));
            effectDetail.StatChanged += stat => Edit(() => edits.SetStat(selectedEffect, stat));
            effectDetail.ChangeChanged += change => Edit(() => edits.SetStatChange(selectedEffect, change));
            effectDetail.DurationChanged += duration => Edit(() => edits.SetDuration(selectedEffect, duration));
            effectDetail.TextChanged += text => Edit(() => edits.SetText(selectedEffect, text));
        }

        private void Edit(Action edit)
        {
            edit();
            QueueRefresh();
        }

        private void GoTo(CardProblem problem)
        {
            if (tab == CardEditorTab.Effects)
            {
                effectDetail.Focus(problem.Field);
            }
            else if (problem.Field == CardField.DefaultCopies && selectedCard.defaultCopies == 0)
            {
                // What is missing is the recipe, which is made in the sheet.
                OpenSheet();
            }
            else if (problem.Field == CardField.Name)
            {
                header.FocusName();
            }
            else
            {
                cardDetail.Focus(problem.Field);
            }
        }

        private static void OpenSheet() => Application.OpenURL(SheetUrl);

        private static void Remember(string setting, DataDefinition definition) => EditorUserSettings.SetConfigValue(
            setting, AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(definition)));

        private static T Remembered<T>(string setting) where T : DataDefinition
        {
            var guid = EditorUserSettings.GetConfigValue(setting);
            return string.IsNullOrEmpty(guid)
                ? null
                : AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
        }
    }
}
