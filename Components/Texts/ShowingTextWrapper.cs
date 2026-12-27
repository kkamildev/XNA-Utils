

using Microsoft.Xna.Framework;
using XnaUtils.Components.UI;
using XnaUtils.States;

namespace XnaUtils.Components.Texts;

public class ShowingTextWrapper<T> : UIBase, IDisposable where T : struct, Enum
{
    private readonly Text<T> _text;
    private readonly ValueState<int> _textState;
    private int _maxLength;
    public event Action OnNewLetter;
    
    public ShowingTextWrapper(Text<T> text)
    {
        _text = text;
        UpdateTextData();
        _textState = new(OnLetterCountChange, int.MaxValue);
    }

    public void UpdateTextData()
    {
        int prevMaxLength = _text.MaxLength;
        _text.MaxLength = int.MaxValue;
        _maxLength = _text.Content.Length;
        _text.MaxLength = prevMaxLength;
    }

    private void OnLetterCountChange(int value)
    {
        OnNewLetter?.Invoke();
        _text.MaxLength = value;
    }

    public override void Draw()
    {
        _text.Draw();
    }

    public void Dispose()
    {
        _text.Dispose();
    }
    
    public override Point MainPosition {
        get => base.MainPosition;
        set
        {
            Point differ = CalculatePositionDiffer(value);
            _text.Position += differ;
            base.MainPosition = value;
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
            _textState.CurrentValue = (int)Math.Round(value * _maxLength);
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