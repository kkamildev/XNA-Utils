

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Helpers;

/// <summary>
/// Static class that is related XNA Texture2d
/// </summary>
public static class TextureHelper
{
    /// <summary>
    /// Generates one color XNA Texture2d
    /// </summary>
    /// <param name="width">Width of texture</param>
    /// <param name="height">Height of texture</param>
    /// <param name="color">One color of texture</param>
    /// <returns>XNA Texture2d</returns>
    public static Texture2D GeneratePlainTexture(int width, int height, Color color)
    {
        Texture2D texture = new(Setup.Graph.GraphicsDevice, width, height);
        Color[] colorData = new Color[width * height];
        for (int i = 0; i < colorData.Length; i++)
        {
            colorData[i] = color;
        }
        texture.SetData(colorData);
        return texture;
    }

    /// <summary>
    /// Create full clone of Texture2d
    /// </summary>
    /// <param name="source">Texture2d that data will be cloned</param>
    /// <returns>Cloned Xna Texture2d</returns>
    public static Texture2D CloneColorTexture(this Texture2D source)
    {
        Texture2D clone = new(Setup.Graph.GraphicsDevice, source.Width, source.Height);
        Color[] pixels = new Color[source.Width * source.Height];

        source.GetData(pixels);
        clone.SetData(pixels);

        return clone;
    }

    public static Texture2D ToGrayscale(this Texture2D source, bool createNewTexture = false)
    {
        Color[] pixels = new Color[source.Width * source.Height];
        source.GetData(pixels);

        for (int i = 0; i < pixels.Length; i++)
        {
            Color c = pixels[i];
            byte gray = (byte)(0.299f * c.R + 0.587f * c.G + 0.114f * c.B);
            pixels[i] = new Color(gray, gray, gray, c.A);
        }
        source.SetData(pixels);
        if(createNewTexture)
        {
            Texture2D newTexture = new(Setup.Graph.GraphicsDevice, source.Width, source.Height);
            newTexture.SetData(pixels);
            return newTexture;
        }

        return source;
    }
}