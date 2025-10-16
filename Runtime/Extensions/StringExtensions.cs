using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace joymg.UnityUtils
{
    public static class StringExtensions
    {
        /// <summary>Checks if a string is Null or white space.</summary>
        public static bool IsNullOrWhiteSpace(this string str) => string.IsNullOrWhiteSpace(str);
        
        /// <summary>Checks if a string is Null or empty.</summary>
        public static bool IsNullOrEmpty(this string str) => string.IsNullOrEmpty(str);
        
        /// <summary>Checks if a string is Null, empty or white space.</summary>
        public static bool IsBlank(this string str) => str.IsNullOrWhiteSpace() || str.IsNullOrEmpty();
        
        /// <summary>Checks if a string is null and return an empty string if it is. </summary>
        public static string OrEmpty(this string str) => str ?? string.Empty;
        
        // Rich text formatting, for Unity UI elements that support rich text.
        public static string RichColor(this string text, string color) => $"<color={color}>{text}</color>";
        public static string RichSize(this string text, int size) => $"<size={size}>{text}</size>";
        public static string RichBold(this string text) => $"<b>{text}</b>";
        public static string RichItalic(this string text) => $"<i>{text}</i>";
        public static string RichUnderline(this string text) => $"<u>{text}</u>";
        public static string RichStrikethrough(this string text) => $"<s>{text}</s>";
        public static string RichFont(this string text, string font) => $"<font={font}>{text}</font>";
        public static string RichAlign(this string text, string align) => $"<align={align}>{text}</align>";
        public static string RichGradient(this string text, string color1, string color2) => $"<gradient={color1},{color2}>{text}</gradient>";
        public static string RichRotation(this string text, float angle) => $"<rotate={angle}>{text}</rotate>";
        public static string RichSpace(this string text, float space) => $"<space={space}>{text}</space>";
    }
}