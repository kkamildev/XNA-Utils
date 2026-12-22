
using Microsoft.Xna.Framework;
using XnaUtils.Animations;
using XnaUtils.Components.Sprites;
using XnaUtils.Components.Texts;

namespace XnaUtils.Components.Buttons;

public class MovingButton<T1, T2> : SpriteButton<T1, T2> where T1 : struct, Enum where T2 : struct, Enum
{
    private EaseOutAnimation _animation;
    private readonly float _seconds;
    public Vector2 MoveVector{get;set;}
    private Point _movedFromPosition;
    public MovingButton(Action onClick, Text<T1> text, AlignedSprite<T2> sprite, float seconds = 0.3f) : base(onClick, text, sprite)
    {
        _seconds = seconds;
    }
    public MovingButton(Action onClick, Point size, Text<T1> text, AlignedSprite<T2> sprite, float seconds = 0.3f) : base(onClick, size, text, sprite)
    {
        _seconds = seconds;
    }

    public override bool Selected {
        get => base.Selected;
        set
        {
            base.Selected = value;
            if(value)
            {
                _animation = new(_seconds, null, _animation == null ? 0f : _animation.Progress, 1f);
            } else
            {
                _animation = new(_seconds, null, _animation == null ? 1f : _animation.Progress, 0f);
            }
        }
    }

    public override Point MainPosition {
        get => _movedFromPosition;
        set
        {
            _movedFromPosition = value;
            if(_animation != null)
            {
                base.MainPosition = _movedFromPosition + (_animation.Progress * MoveVector).ToPoint();
            } else
            {
               base.MainPosition = _movedFromPosition;
            }
        }
    }

    public override void Update()
    {
        base.Update();
        if(_animation != null)
        {
            _animation.Update();
            if(_animation.BaseProgress < 1f)
            {
                base.MainPosition = _movedFromPosition + (_animation.Progress * MoveVector).ToPoint();
            }
        }
    }
}