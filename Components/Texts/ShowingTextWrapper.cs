

using Microsoft.Xna.Framework;
using XnaUtils.Components.UI;
using XnaUtils.Helpers;
using XnaUtils.States;

namespace XnaUtils.Components.Texts;

public class ShowingTextWrapper<T> : UIBase, IDisposable where T : struct, Enum
{
    private readonly Text<T> _text;
    private readonly ValueState<int> _textState;
    private string _translationKey;
    
    public ShowingTextWrapper(Text<T> text, string translationKey)
    {
        _translationKey = translationKey;
        _textState = new(OnLetterCountChange);
        _text = text;
        _text.StringParams = [""];
    }

    private void OnLetterCountChange(int value)
    {
        _text.ChangeParam(0, Setup.LL.Translations[_translationKey].Truncate(value, ""));
    }

    public override void Draw()
    {
        _text.Draw();
    }

    public void Dispose()
    {
        _text.Dispose();
    }
    
    public override Vector2 MainPosition {
        get => base.MainPosition;
        set
        {
            Vector2 differ = CalculatePositionDiffer(value);

            _text.Position += differ;
        }
    }

    public override Color MainColor {
        get => base.MainColor;
        set
        {
            base.MainColor = value;
            _text.Color = base.MainColor;
        }
    }

    public float Progress
    {
        set
        {
            _textState.CurrentValue = (int)Math.Round(value * Setup.LL.Translations[_translationKey].Length);
        }
    }

    public string TranslationKey
    {
        get
        {
            return _translationKey;
        }
        set
        {
            float prevValue = _textState.CurrentValue / Setup.LL.Translations[_translationKey].Length;
            _translationKey = value;
            Progress = prevValue;
        }
    }

    public Text<T> Text
    {
        get
        {
            return _text;
        }
    }
    
}