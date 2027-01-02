using System;
using System.Collections.Generic;
using Game.Interface.View;
using UnityEngine.UIElements;

namespace Game.OverworldMenu.View
{
    /// <summary>
    /// The Menu button over the world and the menu it opens: the list of screens, the chosen entry, the key names and
    /// the room for a screen on the right.
    /// </summary>
    public class OverworldMenuView
    {
        private const string LayerClass = "overworld-menu-layer";
        private const string NarrowClass = "overworld-menu-layer--narrow";
        private const string HiddenClass = "overworld-menu--hidden";
        private const string HiddenPanelClass = "overworld-menu__panel--hidden";
        private const string ChosenClass = "overworld-menu__entry--chosen";
        private const string SeparatedClass = "overworld-menu__ring--separated";
        private const string FocusedClass = "overworld-menu__ring--focused";

        /// <summary>Screens narrower than this, such as 4:3, get a narrower list.</summary>
        private const float NarrowAspect = 1.5f;

        private readonly VisualElement layer;
        private readonly VisualElement menu;
        private readonly VisualElement list;
        private readonly VisualElement keyNames;
        private readonly InputHint openHint;
        private readonly VisualTreeAsset entryTemplate;
        private readonly List<VisualElement> rings = new List<VisualElement>();

        public OverworldMenuView(VisualElement root, VisualTreeAsset menuTemplate, VisualTreeAsset entry)
        {
            entryTemplate = entry;
            // The other screens of the scene share the panel, so this one lies over the whole of it.
            root.StretchToParentSize();
            root.pickingMode = PickingMode.Ignore;
            Root = root;
            layer = menuTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            root.Add(layer);

            menu = layer.Q("menu");
            list = layer.Q("list");
            keyNames = layer.Q("key-names");
            Panel = layer.Q("panel");
            OpenButton = layer.Q("open-button");
            CloseButton = layer.Q("close-button");
            openHint = layer.Q<InputHint>("open-hint");

            OpenButton.RegisterCallback<ClickEvent>(click => OpenPressed?.Invoke());
            CloseButton.RegisterCallback<ClickEvent>(click => ClosePressed?.Invoke());
            Panel.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 0)
                    PanelPressed?.Invoke();
            }, TrickleDown.TrickleDown);
            // A right click goes one step back.
            menu.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 1)
                    BackPressed?.Invoke();
            }, TrickleDown.TrickleDown);
            layer.RegisterCallback<GeometryChangedEvent>(changed => FitToScreen());
            SafeAreaFitter.Fit(layer);
            SetShown(false);
        }

        public event Action OpenPressed;
        public event Action ClosePressed;
        public event Action BackPressed;

        /// <summary>The place of the clicked or tapped entry in the list.</summary>
        public event Action<int> EntryPressed;

        /// <summary>A click or tap on the right side.</summary>
        public event Action PanelPressed;

        /// <summary>Where screens that open over the menu are put.</summary>
        public VisualElement Root { get; }

        /// <summary>The right side of the menu.</summary>
        public VisualElement Panel { get; }

        public VisualElement OpenButton { get; }
        public VisualElement CloseButton { get; }

        /// <summary>The key name in the Menu button, or empty while it shows none.</summary>
        public string OpenHint => openHint.ButtonName;

        public bool IsShown => !menu.ClassListContains(HiddenClass);

        public bool IsPanelShown => !Panel.ClassListContains(HiddenPanelClass);

        public int ChosenPlace => rings.FindIndex(ring => ring.Q("entry").ClassListContains(ChosenClass));

        public bool IsRingShown => rings.Exists(ring => ring.ClassListContains(FocusedClass));

        public VisualElement Entry(int place) => rings[place].Q("entry");

        /// <summary>Fills the list.</summary>
        /// <param name="names">The words of the entries.</param>
        /// <param name="separatedPlace">The entry that starts the second group, or -1.</param>
        public void ShowEntries(IReadOnlyList<string> names, int separatedPlace)
        {
            list.Clear();
            rings.Clear();
            for (var index = 0; index < names.Count; index++)
            {
                var place = index;
                var ring = entryTemplate.Instantiate().Q("ring");
                ring.Q<Label>("entry-name").text = names[index];
                ring.EnableInClassList(SeparatedClass, index == separatedPlace && index > 0);
                ring.Q("entry").RegisterCallback<ClickEvent>(click => EntryPressed?.Invoke(place));
                list.Add(ring);
                rings.Add(ring);
            }
        }

        public void ShowChosen(int place, bool isRingShown)
        {
            for (var index = 0; index < rings.Count; index++)
            {
                rings[index].Q("entry").EnableInClassList(ChosenClass, index == place);
                rings[index].EnableInClassList(FocusedClass, isRingShown && index == place);
            }
        }

        /// <summary>The Menu button shows only while the menu is closed.</summary>
        public void SetShown(bool isShown)
        {
            menu.EnableInClassList(HiddenClass, !isShown);
            OpenButton.EnableInClassList(HiddenClass, isShown);
        }

        public void SetPanelShown(bool isShown) => Panel.EnableInClassList(HiddenPanelClass, !isShown);

        public void ShowOpenHint(string buttonName) => openHint.ButtonName = buttonName;

        /// <summary>The keys under the list. A null key name leaves its line out.</summary>
        public void ShowKeyNames((string name, string action) press, (string name, string action) choose,
            (string name, string action) otherScreen, (string name, string action) back)
        {
            var isAnyShown = ShowKeyName("press", press);
            isAnyShown |= ShowKeyName("choose", choose);
            isAnyShown |= ShowKeyName("other", otherScreen);
            isAnyShown |= ShowKeyName("back", back);
            keyNames.EnableInClassList(HiddenClass, !isAnyShown);
        }

        public void Remove() => layer.RemoveFromHierarchy();

        private bool ShowKeyName(string line, (string name, string action) keyName)
        {
            var row = keyNames.Q($"key-{line}");
            row.EnableInClassList(HiddenClass, keyName.name == null);
            row.Q<InputHint>().ButtonName = keyName.name;
            row.Q<Label>("key-action").text = keyName.action ?? "";
            return keyName.name != null;
        }

        private void FitToScreen()
        {
            var size = layer.layout.size;
            if (size.x > 0f && size.y > 0f)
                layer.EnableInClassList(NarrowClass, size.x / size.y < NarrowAspect);
        }
    }
}
