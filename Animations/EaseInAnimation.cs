using System;
using Microsoft.Xna.Framework;

namespace XnaUtils.Animations;

public class EaseInAnimation : LinearAnimation
{
    public EaseInAnimation(float seconds, Action onFinish, float from, float to) : base(seconds, onFinish, from, to)
    {
    }
    public override float Progress
    {
        get
        {
            return MathHelper.Lerp(_from, _to, base.Progress * base.Progress);
        }   
    }
}