using Game.Interface.Controller;
using Game.Interface.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.OverworldMenu.Controller
{
    /// <summary>The Quit game entry: asks the same question as the other menus.</summary>
    public class QuitMenuScreen : OverworldMenuFullScreen
    {
        private const string LayerClass = "quit-question-layer";

        [SerializeField] private VisualTreeAsset quitQuestionTemplate;

        private VisualElement layer;
        private bool? hasQuit;

        public QuitQuestionView QuitQuestionView { get; private set; }

        public override string EntryName => "Quit game";

        /// <summary>Phones and tablets quit in their own way, so they have no entry.</summary>
        public bool HasQuit
        {
            get => hasQuit ?? !Application.isMobilePlatform;
            set => hasQuit = value;
        }

        public override bool IsAvailable => HasQuit;

        public override bool IsOpen => layer != null;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(VisualTreeAsset template) => quitQuestionTemplate = template;

        public override void Open(VisualElement root)
        {
            if (IsOpen)
                return;
            layer = quitQuestionTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            root.Add(layer);
            SafeAreaFitter.Fit(layer);
            QuitQuestionView = new QuitQuestionView(layer);
            QuitQuestionView.StayPressed += Close;
            QuitQuestionView.QuitPressed += GameQuit.Quit;
            QuitQuestionView.Ask();
        }

        public override void Close()
        {
            if (!IsOpen)
                return;
            layer.RemoveFromHierarchy();
            layer = null;
            QuitQuestionView = null;
            RaiseClosed();
        }

        public override void Perform(OverworldMenuCommand overworldMenuCommand)
        {
            if (!IsOpen)
                return;
            switch (overworldMenuCommand)
            {
                case OverworldMenuCommand.Left:
                    QuitQuestionView.FocusStay();
                    break;
                case OverworldMenuCommand.Right:
                    QuitQuestionView.FocusQuit();
                    break;
                case OverworldMenuCommand.Confirm:
                    QuitQuestionView.PressFocused();
                    break;
                case OverworldMenuCommand.Escape:
                case OverworldMenuCommand.Back:
                    Close();
                    break;
            }
        }
    }
}
