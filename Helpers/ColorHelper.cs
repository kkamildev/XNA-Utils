

using System.Globalization;
using Microsoft.Xna.Framework;

namespace XnaUtils.Helpers;

/// <summary>
/// Static class that contain methods related to Color object
/// </summary>
public static class ColorHelper
{
    /// <summary>
    /// Converts XNA Color to Hex string value
    /// </summary>
    /// <param name="color">XNA color object that will be converted to Hex</param>
    /// <param name="includeAlpha">if true, changes format that include alpha, default false</param>
    /// <returns>String that is Hex Color value</returns>
    public static string ToHex(Color color, bool includeAlpha = false)
    {
        if (includeAlpha)
        {
            return $"#{color.R:X2}{color.G:X2}{color.B:X2}{color.A:X2}";
        }
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
    /// <summary>
    /// Parser method that converts hex string to XNA Color object
    /// </summary>
    /// <param name="hex">Hex string</param>
    /// <returns>XNA Color object</returns>
    /// <exception cref="ArgumentException"></exception>
    /// <remarks>
    /// ArgumentException is thrown if hex string format is invalid
    /// </remarks>
    public static Color FromHex(string hex)
    {
        if (hex.StartsWith('#')) hex = hex[1..];
        
        if (hex.Length == 3 || hex.Length == 4)
        {
            string r = hex[0].ToString() + hex[0];
            string g = hex[1].ToString() + hex[1];
            string b = hex[2].ToString() + hex[2];
            string a = hex.Length == 4 ? hex[3].ToString() + hex[3] : "FF";
            hex = r + g + b + a;
        }

        if (hex.Length == 6) hex += "FF";
        
        if (hex.Length != 8) 
            throw new ArgumentException("Invalid hex format. Use #RGB, #RGBA, #RRGGBB, or #RRGGBBAA");

        byte rByte = byte.Parse(hex[..2], NumberStyles.HexNumber);
        byte gByte = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
        byte bByte = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
        byte aByte = byte.Parse(hex.Substring(6, 2), NumberStyles.HexNumber);

        return new Color(rByte, gByte, bByte, aByte);
    }
}