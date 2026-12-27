


using System;
using Microsoft.Xna.Framework;
using XnaUtils.Components.UI;

namespace XnaUtils.Components.Texts;

public class TextGroup<T> : UIBase, IDisposable where T : struct, Enum
{
    protected readonly Text<T>[] _texts;

    public TextGroup(Text<T>[] texts)
    {
        _texts = texts;
    }

    public override void Draw()
    {
        foreach (Text<T> text in _texts)
        {
            text.Draw();
        }
    }

    public void Dispose()
    {
        foreach (Text<T> text in _texts)
        {
            text.Dispose();
        }
    }

    public override Color MainColor {
        get => base.MainColor;
        set
        {
            base.MainColor = value;
            foreach (Text<T> text in _texts)
            {
                text.Color = value;
            }
        }
    }

    public override Point MainPosition
    {
        get
        {
            return base.MainPosition;
        }
        set
        {
            Point differ = CalculatePositionDiffer(value);
            foreach (Text<T> text in _texts)
            {
                text.Position += differ;
            }
            base.MainPosition = value;
        }
    }

    public Text<T>[] Texts
    {
        get
        {
            return _texts;
        }
    }
}