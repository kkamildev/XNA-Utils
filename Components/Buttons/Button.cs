
using System;
using Microsoft.Xna.Framework;
using XnaUtils.Components.Texts;
using XnaUtils.Components.UI;

namespace XnaUtils.Components.Buttons;

public class Button<T> : ButtonBase where T : struct, Enum
{
    protected Text<T> _text;
    private Color _mainTextColor;
    public Color ChangeColor{get;set;}

    public Button(Action onClick, Text<T> text) : base(onClick)
    {
        _text = text;
        _mainTextColor = _text.Color;
        ChangeColor = Color.Yellow;
    }

    public override void Draw()
    {
        _text.Draw();
    }

    public override void Dispose()
    {
        _text.Dispose();
    }

    public override Vector2 MainPosition
    {
        get
        {
            return _text.Position;
        }
        set
        {
            _text.Position = value;
        }
    }

    public override bool Selected
    {
        get
        {
            return base.Selected;
        }
        set
        {
            base.Selected = value;
            if(base.Selected)
            {
                _text.Color = ChangeColor;
            } else
            {
                _text.Color = _mainTextColor;
            }
        }
    }
}