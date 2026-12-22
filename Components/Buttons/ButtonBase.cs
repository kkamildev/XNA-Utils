
using Microsoft.Xna.Framework;
using XnaUtils.Components.UI;

namespace XnaUtils.Components.Buttons;

public abstract class ButtonBase : UIBase, IDisposable
{
    protected Action _onclick;
    protected bool _selected;
    protected Point? _size;

    public ButtonBase(Action onClick, Point size)
    {
        _onclick = onClick;
        _size = size;
    }
    public ButtonBase(Action onClick)
    {
        _onclick = onClick;
    }

    public virtual void Dispose()
    {
        
    }

    public bool Contains(Point point)
    {
        if(_size is null)
        {
            return false;
        }
        return point.X >= _mainPosition.X &&
           point.X < _mainPosition.X + _size.Value.X &&
           point.Y >= _mainPosition.Y &&
           point.Y < _mainPosition.Y + _size.Value.Y;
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