

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.Texts;

public class AlignedText<T> : Text<T> where T : struct, Enum
{
    protected float _ax, _ay;
    protected Vector2 _textSize;

    public AlignedText(T font, string content, Point position, float ax, float ay) : base(font, content, position)
    {
        _ax = ax;
        _ay = ay;
    }

    public override void Draw()
    {
        Setup.Batch.DrawString(Setup.CL.Fonts[_font], Content, Position.ToVector2(), Color, 0f, new Vector2(_textSize.X * _ax, _textSize.Y * _ay), Scale, SpriteEffects.None, LayerDepth);
    }

    public override void ChangeParam(int index, object obj)
    {
        base.ChangeParam(index, obj);
        _textSize = Setup.CL.Fonts[_font].MeasureString(_cache);
    }

    public override string TranslationKey {
        get => base.TranslationKey;
        set
        {
            base.TranslationKey = value;
            _textSize = Setup.CL.Fonts[_font].MeasureString(_cache);
        }
    }
    public override object[] StringParams {
        get => base.StringParams;
        set
        {
            base.StringParams = value;
            _textSize = Setup.CL.Fonts[_font].MeasureString(_cache);
        }
    }

    public override int MaxLength {
        get => base.MaxLength;
        set
        {
            base.MaxLength = value;
            _textSize = Setup.CL.Fonts[_font].MeasureString(_cache);
        }
    }

    public Vector2 TextSize
    {
        get
        {
            return _textSize;
        }
    }

}