
using XnaUtils.Components.UI;

namespace XnaUtils.Components.Buttons;

public abstract class ButtonBase : UIBase, IDisposable
{
    protected Action _onclick;
    protected bool _selected;

    public ButtonBase(Action onClick)
    {
        _onclick = onClick;
    }

    public virtual void Dispose()
    {
        
    }

    public virtual bool Selected
    {
        get
        {
            return _selected;
        }
        set
        {
            _selected = value;
        }
    }
    public Action OnClick
    {
        get
        {
            return _onclick;
        }
    }
}