using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace joymg.UnityUtils
{
    public static class TransformExtensions
    {
        /// <summary>
        /// Checks if target transform is within a certain distance and optionally within a certain angle from the target transform.
        /// </summary>
        /// <param name="source">The transform to check from.</param>
        /// <param name="target">The target transform to compare the distance and optional angle with.</param>
        /// <param name="maxDistance">The maximum distance allowed between the two transform</param>
        /// <param name="maxAngle">The maximum allowed angled between the transform's forward vector and the direction to the target (default is 360f)</param>
        /// <returns>True if the target is within range and angle (if provided) of the target, False otherwise</returns>
        public static bool InRange(this Transform source, Transform target, float maxDistance, float maxAngle = 360f)
        {
            Vector3 directionToTarget = (target.position - source.position).With(y: 0f);
            return directionToTarget.magnitude <= maxDistance && Vector3.Angle(source.forward, directionToTarget) <= maxAngle / 2;
        }
        
        /// <summary>
        /// Resets transform's position, rotation and scale.
        /// </summary>
        /// <param name="transform">Transform to be reset.</param>
        public static void Reset(this Transform transform)
        {
            transform.position = Vector3.zero;
            transform.rotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }
    }
}