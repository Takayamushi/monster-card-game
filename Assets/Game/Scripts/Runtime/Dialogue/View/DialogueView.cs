using System.Globalization;
using Game.Interface.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Dialogue.View
{
    /// <summary>
    /// The dialogue panel along the bottom of the screen: picture, name, text, Next and Hold to skip. Its layout is in
    /// UI/Dialogue.
    /// </summary>
    public class DialogueView
    {
        private const string HiddenClass = "dialogue--hidden";
        private const string NoPictureClass = "dialogue__picture--hidden";
        private const string NextUnseenClass = "dialogue__next--unseen";

        private static readonly CustomStyleProperty<float> LineHeightProperty =
            new CustomStyleProperty<float>("--dialogue-line-height");

        private readonly VisualElement cover;
        private readonly VisualElement picture;
        private readonly Label speakerName;
        private readonly Label text;
        private readonly VisualElement next;
        private readonly Label nextWord;
        private readonly NextMark nextMark;
        private readonly InputHint nextHint;
        private readonly Label skipLine;
        private readonly HoldWheel holdWheel;

        private string line = "";
        private float lineHeight;

        public DialogueView(VisualElement root, VisualTreeAsset template)
        {
            template.CloneTree(root);
            cover = root.Q("dialogue");
            picture = cover.Q("dialogue-picture");
            speakerName = cover.Q<Label>("dialogue-name");
            text = cover.Q<Label>("dialogue-text");
            next = cover.Q("dialogue-next");
            nextWord = cover.Q<Label>("dialogue-next-word");
            nextMark = cover.Q<NextMark>();
            nextHint = cover.Q<InputHint>();
            skipLine = cover.Q<Label>("dialogue-skip-line");
            holdWheel = cover.Q<HoldWheel>();

            text.RegisterCallback<CustomStyleResolvedEvent>(resolved =>
            {
                if (resolved.customStyle.TryGetValue(LineHeightProperty, out var height))
                    lineHeight = height;
                WriteText();
            });
            SafeAreaFitter.Fit(cover);
        }

        public bool IsShown => !cover.ClassListContains(HiddenClass);

        public string SpeakerName => speakerName.text;

        public bool HasPicture => !picture.ClassListContains(NoPictureClass);

        /// <summary>The whole line being shown.</summary>
        public string Line => line;

        public int ShownLetters { get; private set; }

        public bool IsNextShown => !next.ClassListContains(NextUnseenClass);

        public string NextWord => nextWord.text;

        public string SkipLine => skipLine.text;

        public string HintName => nextHint.ButtonName;

        public float WheelFill => holdWheel.Fill;

        public void Hide() => cover.AddToClassList(HiddenClass);

        /// <summary>Opens the panel on a new line, none of it shown yet.</summary>
        /// <param name="name">Empty for a narrator.</param>
        /// <param name="icon">Null for a narrator or a speaker without a picture.</param>
        public void ShowLine(string name, Sprite icon, string dialogueText, bool isLastLine)
        {
            cover.RemoveFromClassList(HiddenClass);
            speakerName.text = name;
            picture.EnableInClassList(NoPictureClass, icon == null);
            // The picture itself comes from the speaker; how it is shown is in the style sheet.
            picture.style.backgroundImage =
                icon != null ? new StyleBackground(icon) : new StyleBackground(StyleKeyword.Null);
            nextWord.text = isLastLine ? "Close" : "Next";
            nextMark.IsClose = isLastLine;
            line = dialogueText;
            ShowLetters(0);
        }

        /// <summary>Shows the first letters of the line. Next appears once all are shown.</summary>
        public void ShowLetters(int letterCount)
        {
            letterCount = Mathf.Clamp(letterCount, 0, line.Length);
            // Two characters that make one symbol appear together.
            if (letterCount > 0 && letterCount < line.Length && char.IsHighSurrogate(line[letterCount - 1]))
                letterCount++;
            ShownLetters = letterCount;
            next.EnableInClassList(NextUnseenClass, letterCount < line.Length);
            WriteText();
        }

        /// <param name="pressName">The key or button that presses, or null for the mouse and touch.</param>
        public void ShowHint(string pressName)
        {
            nextHint.ButtonName = pressName;
            skipLine.text = pressName == null ? "Hold to skip" : $"Hold {pressName} to skip";
        }

        public void ShowWheel(float fill) => holdWheel.Fill = fill;

        /// <summary>
        /// The whole line is always laid out, with the letters still to come transparent, so that no word moves to the
        /// next row while it appears. The line's own text is never read as tags.
        /// </summary>
        private void WriteText()
        {
            var height = lineHeight > 0f
                ? $"<line-height={lineHeight.ToString(CultureInfo.InvariantCulture)}px>"
                : "";
            var written = ShownLetters >= line.Length
                ? $"<noparse>{line}</noparse>"
                : $"<noparse>{line.Substring(0, ShownLetters)}</noparse><alpha=#00>"
                  + $"<noparse>{line.Substring(ShownLetters)}</noparse>";
            text.text = height + written;
        }
    }
}
