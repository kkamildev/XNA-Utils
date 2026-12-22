

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.Sprites;

public class FramedSprite<T> : RotatedSprite<T> where T : struct, Enum
{
    private readonly int _maxFrames;
    public int CurrentFrame{get;set;}
    public FramedSprite(T textures, Point position, float ax, float ay, float startingRotation, int maxFrames) : base(textures, position, ax, ay, startingRotation)
    {
        _maxFrames = maxFrames;
        CurrentFrame = 0;
    }

    public override void Draw()
    {
        Setup.Batch.Draw(Setup.CL.Textures[_texture], _position.ToVector2(), new Rectangle(Setup.CL.Textures[_texture].Width / _maxFrames * CurrentFrame, 0, Setup.CL.Textures[_texture].Width / _maxFrames, Setup.CL.Textures[_texture].Height), Color, _rotation, new Vector2(Setup.CL.Textures[_texture].Width * _ax, Setup.CL.Textures[_texture].Height * _ay), Scale, SpriteEffects.None, LayerDepth);
    }
}