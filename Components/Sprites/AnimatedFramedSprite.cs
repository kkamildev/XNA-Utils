

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using XnaUtils.Animations;

namespace XnaUtils.Components.Sprites;

public class FramedAnimatedSprite<T> : RotatedSprite<T> where T : struct, Enum
{
    private readonly FrameAnimation _animation;
    public FramedAnimatedSprite(T textures, Point position, float ax, float ay, float startingRotation, FrameAnimation animation) : base(textures, position, ax, ay, startingRotation)
    {
        _animation = animation;
    }

    public override void Draw()
    {
        Setup.Batch.Draw(Setup.CL.Textures[_texture], _position.ToVector2(), new Rectangle(Setup.CL.Textures[_texture].Width / _animation.Frames * (int)_animation.Progress, 0, Setup.CL.Textures[_texture].Width / _animation.Frames, Setup.CL.Textures[_texture].Height), Color, _rotation, new Vector2(Setup.CL.Textures[_texture].Width * _ax, Setup.CL.Textures[_texture].Height * _ay), Scale, SpriteEffects.None, LayerDepth);
    }

    public void Update()
    {
        _animation.Update();
    }
    
}