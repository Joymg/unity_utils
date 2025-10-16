using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace joymg.UnityUtils
{
    public static class Vector2Extensions
    {
        /// <summary>
        /// Sets any x, y values of a Vector2.
        /// </summary>
        public static Vector2 With(this Vector2 vector, float? x = null, float? y = null)
        {
            return new Vector3(x ?? vector.x, y ?? vector.y);
        }

        /// <summary>
        /// Adds to any x, y values of a Vector2.
        /// </summary>
        public static Vector2 Add(this Vector2 vector, float x = 0f, float y = 0f)
        {
            return new Vector3(vector.x + x, vector.y + y);
        }

        /// <summary>
        /// Checks if target Vector2 is in a given range from another Vector2.
        /// </summary>
        /// <param name="source">Current Vector2's position.</param>
        /// <param name="target">Vector2's position to compare against.</param>
        /// <param name="maxDistance">True if the current Vector2 is in the given range form the target Vector2, false otherwise</param>
        /// <returns></returns>
        public static bool InRangeOf(this Vector2 source, Vector2 target, float maxDistance)
        {
            return (source - target).sqrMagnitude < maxDistance * maxDistance;
        }

        /// <summary>
        /// Adds a random offset to the components of a <see cref="Vector3"/> within the specified range. 
        /// </summary>
        /// <param name="vector">The original vector to which the random offset will be applied.</param>
        /// <param name="range">The maximum absolute value of random offsets that can be added
        /// or subtracted to/from each component of the vector.</param>
        /// <returns>A new <see cref="Vector2"/> with random offsets applied to its x and y components.
        /// Each offset is in the range [-<paramref name="range"/>, <paramref name="range"/>].</returns>
        public static Vector2 RandomOffset(this Vector2 vector, float range)
        {
            return vector + new Vector2(
                Random.Range(-range, range),
                Random.Range(-range, range)
            );
        }

        /// <summary>
        /// Generates a random point in a ring shape area based on a minimum and
        /// maximum radius values around a central vector2 point (origin).
        /// </summary>
        /// <param name="origin">The center <see cref="Vector2"/> point of the ring.</param>
        /// <param name="minRadius">Minimum radius of the ring.</param>
        /// <param name="maxRadius">Maximum radius of the ring.</param>
        /// <returns>A random <see cref="Vector2"/> point within the specified ring.</returns>
        public static Vector2 RandomPointInRing(this Vector2 origin, float minRadius, float maxRadius)
        {
            float angle = Random.value * Mathf.PI * 2f;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            
            // Squaring and then square-rooting radii to ensure uniform distribution within the annulus
            float minRadiusSquared = minRadius * minRadius;
            float maxRadiusSquared = maxRadius * maxRadius;
            float distance = Mathf.Sqrt(Random.value * (maxRadiusSquared - minRadiusSquared) + minRadiusSquared);
            
            //Converting the 2D direction vector to a 3D position vector
            Vector2 position = direction * distance;
            return origin + position;
        }
    }
}