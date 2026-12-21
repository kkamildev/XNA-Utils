
using System;

namespace XnaUtils.Helpers;

/// <summary>
/// Static class that is connected to strings
/// </summary>
public static class StringHelper
{
    /// <summary>
    /// Extension to the string that alows truncate 
    /// </summary>
    /// <param name="value">string value that method extends</param>
    /// <param name="maxLength">Max length of returned value, suffix not included</param>
    /// <param name="suffix">End string that ends truncated value if value is longer that maxLength</param>
    /// <returns>Truncated string</returns>
    public static string Truncate(this string value, int maxLength, string suffix = "...")
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value;

        if (maxLength <= suffix.Length)
            return suffix[..maxLength];

        return string.Concat(value.AsSpan(0, maxLength - suffix.Length), suffix);
    }
    /// <summary>
    /// Extension to the string that allows trucate from start
    /// </summary>
    /// <param name="input">string value that method extends</param>
    /// <param name="maxLength">Max length of returned value, prefix not included</param>
    /// <returns>Truncated string</returns>
    public static string TruncateStart(this string input, int maxLength)
    {
        if (string.IsNullOrEmpty(input) || input.Length <= maxLength)
            return input;

        int startIndex = input.Length - maxLength;
        return input[startIndex..];
    }
}