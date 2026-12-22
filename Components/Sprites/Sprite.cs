
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.Sprites;

public class Sprite<T> where T : struct
{
    public Color Color{get;set;}
    public float Scale{get;set;}
    public float LayerDepth{get;set;}
    protected int _texture;
    protected Point _position;

    public Sprite(T textures, Point position)
    {
        _texture = (int)(object)textures;
        _position = position;
        Color = Color.White;
        Scale = 1f;
    }

    public virtual void Draw()
    {
        Setup.Batch.Draw(Setup.CL.Textures[_texture], _position.ToVector2(), null, Color, 0f, Vector2.Zero, Scale, SpriteEffects.None, LayerDepth);
    }

    public virtual Point Position
    {
        get
        {
            return _position;
        }
        set
        {
            _position = value;
        }
    }

    public float Alpha
    {
        set
        {
            Color = new Color(Color, value);
        }
    }

    public T Texture
    {
        get
        {
            return (T)(object)_texture;
        }
        set
        {
            _texture = (int)(object)value;
        }
    }


}