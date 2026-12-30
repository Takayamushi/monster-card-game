using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>The search box, the new button and the list of cards or effects in their groups.</summary>
    public class CardListView
    {
        private const string HiddenClass = "card-editor__hidden";

        private readonly ToolbarSearchField search;
        private readonly TreeView tree;
        private readonly Label count;
        private readonly VisualElement noResult;
        private readonly Label noResultText;
        private readonly HashSet<string> collapsedGroups = new();
        private readonly Dictionary<int, string> groupTitles = new();
        private readonly Dictionary<DataDefinition, int> ids = new();
        private string shownEntries;

        public CardListView(VisualElement root)
        {
            CardEditorLayouts.CloneInto(root, "CardList");
            search = root.Q<ToolbarSearchField>("search");
            tree = root.Q<TreeView>("tree");
            count = root.Q<Label>("count");
            noResult = root.Q("no-result");
            noResultText = root.Q<Label>("no-result-text");

            NewButton = root.Q<Button>("new");
            NewButton.clicked += () => NewRequested?.Invoke(NewButton);
            search.RegisterValueChangedCallback(_ => SearchChanged?.Invoke());
            root.Q<Button>("clear-search").clicked += () => search.value = "";

            tree.makeItem = MakeItem;
            tree.bindItem = BindItem;
            tree.selectionChanged += OnSelectionChanged;
            tree.itemExpandedChanged += arguments =>
            {
                if (!groupTitles.TryGetValue(arguments.id, out var title))
                {
                    return;
                }

                if (arguments.isExpanded)
                {
                    collapsedGroups.Remove(title);
                }
                else
                {
                    collapsedGroups.Add(title);
                }
            };
            tree.RegisterCallback<KeyDownEvent>(keyDown =>
            {
                if (keyDown.keyCode == KeyCode.Delete)
                {
                    DeleteRequested?.Invoke();
                    keyDown.StopPropagation();
                }
            }, TrickleDown.TrickleDown);
        }

        public event Action SearchChanged;
        public event Action<VisualElement> NewRequested;
        public event Action<DataDefinition> Selected;
        public event Action DuplicateRequested;
        public event Action DeleteRequested;

        public Button NewButton { get; }

        public string SearchText => search.value?.Trim() ?? "";

        public void FocusSearch() => search.Focus();

        /// <summary>The groups already hold only what the search finds.</summary>
        public void Show(List<CardListGroup> groups, DataDefinition selected, string countText, string noResultMessage)
        {
            count.text = countText;
            var isEmptyResult = SearchText != "" && groups.All(group => group.Entries.Count == 0);
            noResult.EnableInClassList(HiddenClass, !isEmptyResult);
            noResultText.text = noResultMessage;

            // Rebuilding the tree loses its place, so it happens only when what it lists is different.
            var signature = string.Join("\n", groups.SelectMany(group => group.Entries
                .Select(entry => $"{entry.Definition.GetInstanceID()} {entry.Label} {entry.ProblemCount}")
                .Prepend(group.Title)));
            if (signature != shownEntries)
            {
                shownEntries = signature;
                Rebuild(groups.Where(group => group.Entries.Count > 0).ToList());
            }

            if (selected != null && ids.TryGetValue(selected, out var id))
            {
                tree.SetSelectionByIdWithoutNotify(new[] { id });
            }
            else
            {
                tree.SetSelectionByIdWithoutNotify(Array.Empty<int>());
            }
        }

        private void Rebuild(List<CardListGroup> groups)
        {
            ids.Clear();
            groupTitles.Clear();
            var nextId = 1;
            var items = new List<TreeViewItemData<CardListEntry>>();
            foreach (var group in groups)
            {
                var groupId = nextId++;
                groupTitles[groupId] = group.Title;
                var children = group.Entries.Select(entry =>
                {
                    ids[entry.Definition] = nextId;
                    return new TreeViewItemData<CardListEntry>(nextId++, entry);
                }).ToList();
                items.Add(new TreeViewItemData<CardListEntry>(groupId, new CardListEntry(group.Title), children));
            }

            tree.SetRootItems(items);
            tree.Rebuild();
            foreach (var (groupId, title) in groupTitles.ToList())
            {
                if (collapsedGroups.Contains(title))
                {
                    tree.CollapseItem(groupId);
                }
                else
                {
                    tree.ExpandItem(groupId);
                }
            }
        }

        private VisualElement MakeItem()
        {
            var item = new VisualElement();
            item.AddToClassList("card-list__item");
            item.Add(new Label { name = "label" });
            var problems = new Label { name = "problems" };
            problems.AddToClassList("card-list__problems");
            item.Add(problems);
            item.AddManipulator(new ContextualMenuManipulator(menu =>
            {
                if (item.userData is not CardListEntry { IsGroup: false } entry)
                {
                    return;
                }

                Selected?.Invoke(entry.Definition);
                menu.menu.AppendAction("Duplicate", _ => DuplicateRequested?.Invoke());
                menu.menu.AppendAction("Delete", _ => DeleteRequested?.Invoke());
            }));
            return item;
        }

        private void BindItem(VisualElement item, int index)
        {
            var entry = tree.GetItemDataForIndex<CardListEntry>(index);
            item.userData = entry;
            item.EnableInClassList("card-list__item--group", entry.IsGroup);
            item.Q<Label>("label").text = entry.Label;
            item.Q<Label>("problems").text = entry.ProblemCount > 0 ? $"⚠ {entry.ProblemCount}" : "";
        }

        private void OnSelectionChanged(IEnumerable<object> selection)
        {
            if (selection.FirstOrDefault() is CardListEntry { IsGroup: false } entry)
            {
                Selected?.Invoke(entry.Definition);
            }
        }
    }
}
