using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace joymg.UnityUtils
{
    public static class GameObjectExtensions
    {
        /// <summary>
        /// Resets the GameObject's transform's position, rotation and scale to their default values.
        /// </summary>
        /// <param name="gameObject">GameObject whose transformation is to be reset.</param>
        public static void ResetTransform(this GameObject gameObject)
        {
            gameObject.transform.Reset();
        }
        
        /// <summary>
        /// Activates the GameObject associated with the MonoBehaviour and returns the instance.
        /// </summary>
        /// <typeparam name="T">The type of the MonoBehaviour.</typeparam>
        /// <param name="obj">The MonoBehaviour whose GameObject will be activated.</param>
        /// <returns>The instance of the MonoBehaviour.</returns>
        public static T SetActive<T>(this T obj) where T : MonoBehaviour
        {
            obj.gameObject.SetActive(true);
            return obj;
        }
        
        /// <summary>
        /// Deactivates the GameObject associated with the MonoBehaviour and returns the instance.
        /// </summary>
        /// <typeparam name="T">The type of the MonoBehaviour.</typeparam>
        /// <param name="obj">The MonoBehaviour whose GameObject will be deactivated.</param>
        /// <returns>The instance of the MonoBehaviour.</returns>
        public static T SetInactive<T>(this T obj) where T : MonoBehaviour
        {
            obj.gameObject.SetActive(false);
            return obj;
        }
        
    }
}
