using System.Collections.Generic;
using UnityEngine;

namespace Game.WorldMap.View
{
    /// <summary>Draws an arrow on each way the hero can go.</summary>
    public class WorldMapArrowsView : MonoBehaviour
    {
        private const float ArrowDepth = 1f;
        private const float OutlineWidth = 0.05f;

        [SerializeField] private WorldMapViewSettings worldMapViewSettings;

        private readonly List<GameObject> arrows = new List<GameObject>();

        private FlatMeshes flatMeshes;

        public int ShownArrowCount { get; private set; }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(WorldMapViewSettings settings) => worldMapViewSettings = settings;

        /// <summary>Puts an arrow at each point, pointing its way, and hides the rest.</summary>
        public void Show(IReadOnlyList<(Vector2 point, Vector2 direction)> places)
        {
            while (arrows.Count < places.Count)
                arrows.Add(NewArrow());

            for (var index = 0; index < arrows.Count; index++)
            {
                var isShown = index < places.Count;
                arrows[index].SetActive(isShown);
                if (!isShown)
                    continue;

                var (point, direction) = places[index];
                var arrow = arrows[index].transform;
                arrow.localPosition = new Vector3(point.x, point.y, ArrowDepth);
                arrow.localRotation = Quaternion.Euler(0f, 0f,
                    Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
                arrow.localScale = new Vector3(worldMapViewSettings.arrowSize, worldMapViewSettings.arrowSize, 1f);
            }

            ShownArrowCount = places.Count;
        }

        private GameObject NewArrow()
        {
            flatMeshes ??= new FlatMeshes(worldMapViewSettings.shapeMaterial);
            var arrow = new GameObject("Arrow");
            arrow.transform.SetParent(transform, false);
            flatMeshes.AddShape(arrow.transform, "Shape", worldMapViewSettings.lightColor,
                worldMapViewSettings.outlineColor, OutlineWidth, 0f, new[]
                {
                    new Vector2(0.22f, 0f), new Vector2(-0.12f, 0.2f), new Vector2(-0.04f, 0f),
                    new Vector2(-0.12f, -0.2f)
                });
            return arrow;
        }

        private void OnDestroy() => flatMeshes?.Dispose();
    }
}
