
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.Sprites;

public class RectSprite<T> : RotatedSprite<T> where T : struct, Enum
{
    private Rectangle _rectangle;
    public RectSprite(T textures, Rectangle rectangle, float ax, float ay, float startingRotation) : base(textures, new Vector2(rectangle.X, rectangle.Y), ax, ay, startingRotation)
    {
        _rectangle = rectangle;
    }

    public override void Draw()
    {
        Setup.Batch.Draw(Setup.CL.Textures[_texture], new Rectangle((int)_position.X, (int)_position.Y, _rectangle.Width, _rectangle.Height), null, Color, _rotation, new Vector2(Setup.CL.Textures[_texture].Width * _ax, Setup.CL.Textures[_texture].Height * _ay), SpriteEffects.None, LayerDepth);
    }

    public override Vector2 Position {
        get
        {
            return _position;
        }
        set
        {
            _position = value;
            _rectangle.X = (int)value.X;
            _rectangle.Y = (int)value.Y;
        }
    }
}