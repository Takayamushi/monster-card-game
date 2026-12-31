using System.Collections.Generic;
using UnityEngine;

namespace Game.WorldMap
{
    /// <summary>Turns the points of a curve into a line of short straight steps.</summary>
    public static class WorldMapCurve
    {
        /// <summary>
        /// The points of a chain of cubic curves from start to end. The curve points are those between the two, three
        /// for each curve but the last, which has two.
        /// </summary>
        public static List<Vector2> Sample(Vector2 start, IReadOnlyList<Vector2> curvePoints, Vector2 end,
            int stepsPerCurve)
        {
            var controlPoints = new List<Vector2> { start };
            controlPoints.AddRange(curvePoints);
            controlPoints.Add(end);

            var points = new List<Vector2> { start };
            for (var first = 0; first + 3 < controlPoints.Count; first += 3)
                for (var step = 1; step <= stepsPerCurve; step++)
                {
                    var share = step / (float)stepsPerCurve;
                    var rest = 1f - share;
                    points.Add(rest * rest * rest * controlPoints[first]
                               + 3f * rest * rest * share * controlPoints[first + 1]
                               + 3f * rest * share * share * controlPoints[first + 2]
                               + share * share * share * controlPoints[first + 3]);
                }

            return points;
        }

        /// <summary>The point a share of the whole length along a line.</summary>
        public static Vector2 PointAt(IReadOnlyList<Vector2> points, float lengthShare)
        {
            var length = 0f;
            for (var index = 1; index < points.Count; index++)
                length += Vector2.Distance(points[index - 1], points[index]);

            var remaining = length * Mathf.Clamp01(lengthShare);
            for (var index = 1; index < points.Count; index++)
            {
                var stepLength = Vector2.Distance(points[index - 1], points[index]);
                if (remaining <= stepLength && stepLength > 0f)
                    return Vector2.Lerp(points[index - 1], points[index], remaining / stepLength);
                remaining -= stepLength;
            }

            return points[points.Count - 1];
        }
    }
}
