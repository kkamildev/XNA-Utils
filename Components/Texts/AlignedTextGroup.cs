

using System;
using Microsoft.Xna.Framework;

namespace XnaUtils.Components.Texts;

public class AlignedTextGroup<T> : TextGroup<T> where T : struct, Enum
{
    public enum Alignment
    {
        VERTICAL,
        HORIZONTAL
    }

    private Alignment _aligment;
    private Point _margin;

    public AlignedTextGroup(Text<T>[] texts, Point margin, Alignment aligment = Alignment.VERTICAL) : base(texts)
    {
        _aligment = aligment;
        _margin = margin;
        MainPosition = Point.Zero;
    }

    public override Point MainPosition {
        get
        {
            return base.MainPosition;
        }
        set
        {
            _mainPosition = value;
            if(_aligment == Alignment.VERTICAL)
            {
                for(int i = 0;i<_texts.Length;i++)
                {
                    _texts[i].Position = new Point(_mainPosition.X, _mainPosition.Y + i * _margin.Y);
                }
            }
            if(_aligment == Alignment.HORIZONTAL)
            {
                for(int i = 0; i < _texts.Length; i++)
                {
                    _texts[i].Position = new Point(_mainPosition.X + i * _margin.X, _mainPosition.Y);
                }
            }
        }
    }
}