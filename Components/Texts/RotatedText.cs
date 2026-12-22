
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.Texts;

public class RotatedText<T> : AlignedText<T> where T : struct, Enum
{
    protected float _rotation;
    public RotatedText(T font, string content, Point position, float ax, float ay, float startingRotation) : base(font, content, position, ax, ay)
    {
        _rotation = startingRotation;
    }

    public override void Draw()
    {
        Setup.Batch.DrawString(Setup.CL.Fonts[_font], Content, Position.ToVector2(), Color, _rotation, new Vector2(_textSize.X * _ax, _textSize.Y * _ay), Scale, SpriteEffects.None, LayerDepth);
    }

    public float RadRotation
    {
        get
        {
            return _rotation;
        }
        set
        {
            _rotation = value;
        }
    }

    public float DegRotation
    {
        get
        {
            return MathHelper.ToDegrees(_rotation);
        }
        set
        {
            _rotation = MathHelper.ToRadians(value);
        }
    }
}