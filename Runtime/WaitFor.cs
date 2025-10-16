using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Comparers;

namespace joymg.UnityUtils
{
    public static class WaitFor
    {
       private static readonly WaitForFixedUpdate fixedUpdate = new WaitForFixedUpdate();
       public static WaitForFixedUpdate FixedUpdate => fixedUpdate;
       
       private static readonly WaitForEndOfFrame endOfFrame = new WaitForEndOfFrame();
       public static WaitForEndOfFrame EndOfFrame => endOfFrame;

       private static readonly Dictionary<float, WaitForSeconds> waitForSecondsDict = new(100, new FloatComparer());

       public static WaitForSeconds Seconds(float seconds)
       {
           if (seconds < 1f / Application.targetFrameRate) return null;
           if (!waitForSecondsDict.TryGetValue(seconds, out var forSeconds))
           {
               forSeconds = new WaitForSeconds(seconds);
               waitForSecondsDict[seconds] = forSeconds;
           }
           return forSeconds;
       }
       
       private class FloatComparer : IEqualityComparer<float> {
           public bool Equals(float x, float y) => Mathf.Abs(x - y) <= Mathf.Epsilon;
           public int GetHashCode(float obj) => obj.GetHashCode();
       }
    }
}
