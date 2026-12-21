
using Microsoft.Xna.Framework;
using XnaUtils.Components.Sprites;
using XnaUtils.Components.Texts;

namespace XnaUtils.Components.Buttons;

public class SpriteButton<T1, T2> : Button<T1> where T1 : struct, Enum where T2 : struct, Enum
{
    protected AlignedSprite<T2> _sprite;
    public SpriteButton(Text<T1> text, AlignedSprite<T2> sprite, Action onclick) : base(onclick, text)
    {
        _sprite = sprite;
    }

    public override void Draw()
    {
        _sprite.Draw();
        base.Draw();
    }

    public override Vector2 MainPosition {
        get => base.MainPosition;
        set
        {
            base.MainPosition = value;
            _sprite.Position = value;
        }
    }

    public float SpriteScale
    {
        get
        {
            return _sprite.Scale;
        }
        set
        {
            _sprite.Scale = value;
        }
    }
}