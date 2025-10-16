using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace joymg.UnityUtils
{
    public static class Vector3Extensions
    {
        /// <summary>
        /// Sets any x, y, z values of a Vector3.
        /// </summary>
        public static Vector3 With(this Vector3 vector, float? x = null, float? y = null, float? z = null)
        {
            return new Vector3(x ?? vector.x, y ?? vector.y, z ?? vector.z);
        }

        /// <summary>
        /// Adds to any x, y, z values of a Vector3.
        /// </summary>
        public static Vector3 Add(this Vector3 vector, float x = 0f, float y = 0f, float z = 0f)
        {
            return new Vector3(vector.x + x, vector.y + y, vector.z + z);
        }

        /// <summary>
        /// Checks if target Vector3 is in a given range from another Vector3.
        /// </summary>
        /// <param name="source">Current Vector3's position.</param>
        /// <param name="target">Vector3's position to compare against.</param>
        /// <param name="maxDistance">True if the current Vector3 is in the given range form the target Vector3, false otherwise</param>
        /// <returns></returns>
        public static bool InRangeOf(this Vector3 source, Vector3 target, float maxDistance)
        {
            return (source - target).sqrMagnitude < maxDistance * maxDistance;
        }
        
        /// <summary>
        /// Converts a Vector2 to a Vector3 with a y value of 0.
        /// </summary>
        /// <param name="v2">The Vector2 to convert.</param>
        /// <returns>A Vector3 with the x and z values of the Vector2 and a y value of 0.</returns>
        public static Vector3 ToVector3(this Vector2 v2) {
            return new Vector3(v2.x, 0, v2.y);
        }

        /// <summary>
        /// Adds a random offset to the components of a <see cref="Vector3"/> within the specified range. 
        /// </summary>
        /// <param name="vector">The original vector to which the random offset will be applied.</param>
        /// <param name="range">The maximum absolute value of random offsets that can be added
        /// or subtracted to/from each component of the vector</param>
        /// <returns>A new <see cref="Vector3"/> with random offsets applied to its x, y and z components.
        /// Each offset is in the range [-<paramref name="range"/>, <paramref name="range"/>].</returns>
        public static Vector3 RandomOffset(this Vector3 vector, float range)
        {
            return vector + new Vector3(
                Random.Range(-range, range),
                Random.Range(-range, range),
                Random.Range(-range, range)
            );
        }

        /// <summary>
        /// Generates a random point in a ring shape area based on a minimum and
        /// maximum radius values around a central vector3 point (origin).
        /// </summary>
        /// <param name="origin">The center <see cref="Vector3"/> point of the ring.</param>
        /// <param name="minRadius">Minimum radius of the ring.</param>
        /// <param name="maxRadius">Maximum radius of the ring.</param>
        /// <returns>A random <see cref="Vector3"/> point within the specified ring.</returns>
        public static Vector3 RandomPointInRing(this Vector3 origin, float minRadius, float maxRadius)
        {
            float angle = Random.value * Mathf.PI * 2f;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            
            // Squaring and then square-rooting radii to ensure uniform distribution within the annulus
            float minRadiusSquared = minRadius * minRadius;
            float maxRadiusSquared = maxRadius * maxRadius;
            float distance = Mathf.Sqrt(Random.value * (maxRadiusSquared - minRadiusSquared) + minRadiusSquared);
            
            //Converting the 2D direction vector to a 3D position vector
            Vector3 position = new Vector3(direction.x, 0, direction.y) * distance;
            return origin + position;
        }
    }
}