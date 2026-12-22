
using Microsoft.Xna.Framework;
using XnaUtils.Animations;
using XnaUtils.Components.Texts;

namespace XnaUtils.Components.Buttons;

public class MovingButton<T> : Button<T> where T : struct, Enum
{
    private EaseOutAnimation _animation;
    private readonly float _seconds;
    public Vector2 MoveVector{get;set;}
    private Point _position;
    public MovingButton(Action onClick, Text<T> text, float seconds = 0.3f) : base(onClick, text)
    {
        _seconds = seconds;
        _position = text.Position;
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
        get {
            return _position;
        }
        set
        {
            _position = value;
            if(_animation != null)
            {
                base.MainPosition = _position + (_animation.Progress * MoveVector).ToPoint();
            } else
            {
               base.MainPosition = _position;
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
                base.MainPosition = _position + (_animation.Progress * MoveVector).ToPoint();
            }
        }
    }
}