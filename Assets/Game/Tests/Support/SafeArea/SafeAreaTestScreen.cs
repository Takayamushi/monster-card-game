using System.Collections;
using Game.Interface.View;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Tests.SafeArea
{
    /// <summary>Makes the game think it is on an iPhone, and checks where elements are on such a screen.</summary>
    public static class SafeAreaTestScreen
    {
        // An iPhone 16 Pro in landscape, in points.
        private const float SideShare = 62f / 874f;
        private const float BottomShare = 21f / 402f;

        private const float Tolerance = 0.5f;

        public static void UseIPhone() => SafeAreaFitter.SafeAreaOverride = Rect.MinMaxRect(
            Screen.width * SideShare, Screen.height * BottomShare, Screen.width * (1f - SideShare), Screen.height);

        /// <summary>The whole screen is safe, as on a computer.</summary>
        public static void UseComputer() =>
            SafeAreaFitter.SafeAreaOverride = new Rect(0f, 0f, Screen.width, Screen.height);

        public static void UseDevice() => SafeAreaFitter.SafeAreaOverride = null;

        /// <summary>Waits until the screens have moved to a safe area that was just set.</summary>
        public static IEnumerator Settle()
        {
            yield return new WaitForSecondsRealtime(0.3f);
            yield return null;
        }

        public static SafeAreaGaps GapsOn(VisualElement element) => SafeAreaGaps.Of(
            SafeAreaFitter.SafeAreaOverride ?? Screen.safeArea, new Vector2(Screen.width, Screen.height),
            PanelSize(element));

        public static Vector2 PanelSize(VisualElement element) => element.panel.visualTree.layout.size;

        /// <summary>How far UI Toolkit may move an edge to put it on a whole screen pixel, in panel units.</summary>
        public static float PixelRounding(VisualElement element) =>
            0.5f * PanelSize(element).x / Screen.width + 0.01f;

        /// <summary>The element is on screen, clear of the iPhone's sides and swipe bar.</summary>
        public static void AssertInside(VisualElement element)
        {
            var size = PanelSize(element);
            var bounds = element.worldBound;
            var name = $"{element.name} {bounds} on {size}";
            Assert.That(bounds.width, Is.GreaterThan(0f), name);
            Assert.That(bounds.xMin, Is.GreaterThanOrEqualTo(size.x * SideShare - Tolerance), name);
            Assert.That(bounds.xMax, Is.LessThanOrEqualTo(size.x * (1f - SideShare) + Tolerance), name);
            Assert.That(bounds.yMax, Is.LessThanOrEqualTo(size.y * (1f - BottomShare) + Tolerance), name);
        }

        /// <summary>A background or dimming still reaches every edge.</summary>
        public static void AssertCoversScreen(VisualElement element)
        {
            var size = PanelSize(element);
            var bounds = element.worldBound;
            var name = $"{element.name} {bounds} on {size}";
            Assert.That(bounds.xMin, Is.EqualTo(0f).Within(Tolerance), name);
            Assert.That(bounds.yMin, Is.EqualTo(0f).Within(Tolerance), name);
            Assert.That(bounds.width, Is.EqualTo(size.x).Within(Tolerance), name);
            Assert.That(bounds.height, Is.EqualTo(size.y).Within(Tolerance), name);
        }
    }
}
