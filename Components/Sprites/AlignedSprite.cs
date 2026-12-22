

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.Sprites;

public class AlignedSprite<T> : Sprite<T> where T : struct, Enum
{
    protected float _ax, _ay;
    public AlignedSprite(T textures, Point position, float ax, float ay) : base(textures, position)
    {
        _ax = ax;
        _ay = ay;
    }

    public override void Draw()
    {
        Setup.Batch.Draw(Setup.CL.Textures[_texture], _position.ToVector2(), null, Color, 0f, new Vector2(Setup.CL.Textures[_texture].Width * _ax, Setup.CL.Textures[_texture].Height * _ay), Scale, SpriteEffects.None, LayerDepth);
    }
}