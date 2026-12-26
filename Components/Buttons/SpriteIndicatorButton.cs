
using Microsoft.Xna.Framework;
using XnaUtils.Components.Sprites;
using XnaUtils.Components.Texts;

namespace XnaUtils.Components.Buttons;

public class SpriteIndicatorButton<T1, T2> : Button<T1> where T1 : struct, Enum where T2 : struct, Enum
{
    protected AlignedSprite<T2> _sprite;
    public SpriteIndicatorButton(Action onclick, Text<T1> text, AlignedSprite<T2> sprite) : base(onclick, text)
    {
        _sprite = sprite;
        _sprite.Alpha = 0f;
    }
    public SpriteIndicatorButton(Action onclick, Point size, Text<T1> text, AlignedSprite<T2> sprite) : base(onclick, size, text)
    {
        _sprite = sprite;
        _sprite.Alpha = 0f;
    }

    public override void Draw()
    {
        _sprite?.Draw();
        base.Draw();
    }

    public override Point MainPosition {
        get => base.MainPosition;
        set
        {
            base.MainPosition = value;
            Point differ = CalculatePositionDiffer(value, false);

            if(_sprite != null) _sprite.Position += differ;
        }
    }

    public override bool Selected {
        get => base.Selected;
        set
        {
            base.Selected = value;
            if(Selected)
            {
                _sprite.Alpha = 1f;
            } else
            {
                _sprite.Alpha = 0f;
            }
        }
    }

    public AlignedSprite<T2> Sprite
    {
        get
        {
            return _sprite;
        }
        set
        {
            _sprite = value;
        }
    }
}