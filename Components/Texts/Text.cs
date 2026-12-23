
using Microsoft.Xna.Framework;
using XnaUtils.Input;
using Microsoft.Xna.Framework.Graphics;
using System;
using XnaUtils.Helpers;

namespace XnaUtils.Components.Texts;

public class Text<Font> : IDisposable where Font : struct, Enum
{
    protected int _font;
    protected string _cache;
    protected string _translationKey;
    protected Point _position;
    private object[] _stringParams;
    private int _maxLength = int.MaxValue;
    public Color Color{get;set;}
    public float LayerDepth{get;set;}
    public float Scale{get;set;}

    public Text(Font font, string translationKey, Point position)
    {
        _font = (int)(object)font;
        _stringParams = [];
        TranslationKey = translationKey;
        Position = position;
        LayerDepth = 1f;
        Scale = 1f;
        Color = Color.White;
        Setup.LL.OnChangeLanguage+=UpdateText;
    }

    private void UpdateText()
    {
        if(Setup.LL.Translations.TryGetValue(_translationKey, out string value))
        {
            if(_stringParams.Length == 0)
            {
                _cache = value.Truncate(_maxLength, "");
            } else
            {
                _cache = string.Format(value, StringParams).Truncate(_maxLength, "");
            }
        } else
        {
            if(_stringParams.Length == 0)
            {
                _cache = _translationKey.Truncate(_maxLength, "");
            } else
            {
                _cache = string.Format(_translationKey, StringParams).Truncate(_maxLength, "");
            }
        }
    }

    public virtual void Draw()
    {
        Setup.Batch.DrawString(Setup.CL.Fonts[_font], Content, Position.ToVector2(), Color, 0f, Vector2.Zero, Scale, SpriteEffects.None, LayerDepth);
    }

    public void Dispose()
    {
        Setup.LL.OnChangeLanguage-=UpdateText;
    }

    public virtual void ChangeParam(int index, object obj)
    {
        _stringParams[index] = obj;
        UpdateText();
    } 

    public virtual object[] StringParams
    {
        get
        {
            return _stringParams;
        }
        set
        {
            _stringParams = value;
            UpdateText();
        }
    }

    public string Content
    {
        get
        {
            return _cache;
        }
    }
    public virtual string TranslationKey
    {
        get
        {
            return _translationKey;
        }
        set
        {
            _translationKey = value;
            UpdateText();
        }
    }

    public virtual int MaxLength
    {
        get
        {
            return _maxLength;
        }
        set
        {
            _maxLength = value;
            UpdateText();
        }
    }

    public virtual float Alpha
    {
        set
        {
            Color = new Color(Color, value);
        }
    }

    public Point Position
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
}