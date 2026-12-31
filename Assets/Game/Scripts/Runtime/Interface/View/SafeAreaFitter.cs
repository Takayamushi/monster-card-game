using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Interface.View
{
    /// <summary>
    /// Moves the parts of a screen clear of the phone's safe area, and again when the screen or the safe area changes.
    /// An element says which edge it keeps to with a class: safe-left, safe-right and safe-bottom add the gap to its
    /// margin, and safe-centre, for a cover with its content in the middle, to its padding. Backgrounds take none.
    /// </summary>
    public class SafeAreaFitter
    {
        private const long CheckMilliseconds = 100;

        private readonly VisualElement layer;
        private readonly Action<SafeAreaGaps> fitted;

        private Vector2 fittedGaps = new Vector2(-1f, -1f);
        private float fittedBottomShare;

        private SafeAreaFitter(VisualElement layer, Action<SafeAreaGaps> fitted)
        {
            this.layer = layer;
            this.fitted = fitted;
            layer.RegisterCallback<GeometryChangedEvent>(changed => Refresh());
            layer.schedule.Execute(Refresh).Every(CheckMilliseconds);
            Refresh();
        }

        /// <summary>Used in place of the device's safe area, in screen pixels. For tests; null for the device's.</summary>
        public static Rect? SafeAreaOverride { get; set; }

        /// <summary>Keeps everything under a screen's layer inside the safe area from now on.</summary>
        /// <param name="layer">Holds the elements with the classes, and is on a panel that covers the screen.</param>
        /// <param name="fitted">Told the gaps each time they change, for what a class cannot say.</param>
        public static void Fit(VisualElement layer, Action<SafeAreaGaps> fitted = null) =>
            new SafeAreaFitter(layer, fitted);

        private void Refresh()
        {
            if (layer.panel == null)
                return;
            var panelSize = layer.panel.visualTree.layout.size;
            if (!(panelSize.x > 0f && panelSize.y > 0f) || Screen.width <= 0)
                return;

            var gaps = SafeAreaGaps.Of(SafeAreaOverride ?? Screen.safeArea, new Vector2(Screen.width, Screen.height),
                panelSize);
            var sizes = new Vector2(gaps.Side, gaps.Bottom);
            if (sizes == fittedGaps && Mathf.Approximately(gaps.BottomShare, fittedBottomShare))
                return;
            fittedGaps = sizes;
            fittedBottomShare = gaps.BottomShare;

            var side = Length(gaps.Side);
            var bottom = Length(gaps.Bottom);
            layer.Query(className: "safe-left").ForEach(element => element.style.marginLeft = side);
            layer.Query(className: "safe-right").ForEach(element => element.style.marginRight = side);
            layer.Query(className: "safe-bottom").ForEach(element => element.style.marginBottom = bottom);
            layer.Query(className: "safe-centre").ForEach(element => element.style.paddingBottom = bottom);
            fitted?.Invoke(gaps);
        }

        /// <summary>No gap leaves the style sheet's own value.</summary>
        private static StyleLength Length(float gap) =>
            gap > 0f ? new StyleLength(gap) : new StyleLength(StyleKeyword.Null);

        /// <summary>Entering Play mode can keep static fields, so the override is dropped then.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => SafeAreaOverride = null;
    }
}
