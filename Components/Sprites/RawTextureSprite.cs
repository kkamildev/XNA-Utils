
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.Sprites;

public class RawTextureSprite : Sprite<int>, IDisposable
{
    private Texture2D _rawTexture;
    public RawTextureSprite(Texture2D rawTexture, Point position) : base(-1, position)
    {
        _rawTexture = rawTexture;
    }

    public override void Draw()
    {
        Setup.Batch.Draw(_rawTexture, _position.ToVector2(), null, Color, 0f, Vector2.Zero, Scale, SpriteEffects.None, LayerDepth);
    }
    public void Dispose()
    {
        _rawTexture.Dispose();
    }

    public Texture2D RawTexture
    {
        get
        {
            return _rawTexture;
        }
        set
        {
            _rawTexture = value;
        }
    }
}