
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.Sprites;

public class RotatedSprite<T> : AlignedSprite<T> where T : struct, Enum
{
    protected float _rotation;
    public RotatedSprite(T textures, Point position, float ax, float ay, float startingRotation) : base(textures, position, ax, ay)
    {
        _rotation = startingRotation;
    }

    public override void Draw()
    {
        Setup.Batch.Draw(Setup.CL.Textures[_texture], _position.ToVector2(), null, Color, _rotation, new Vector2(Setup.CL.Textures[_texture].Width * _ax, Setup.CL.Textures[_texture].Height * _ay), Scale, SpriteEffects.None, LayerDepth);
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