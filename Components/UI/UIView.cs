
namespace XnaUtils.Components.UI;

/// <summary>
/// Abstraction that extends UI component that is part of views system
/// </summary>
public abstract class UIView : UIBase, IDisposable
{
    protected bool _viewActive;

    public UIView(UIBase parent) : base(parent)
    {
        
    }
    /// <summary>
    /// Determinate that view is focused or not
    /// </summary>
    public virtual bool ViewActive
    {
        get
        {
            return _viewActive;
        }
        set
        {
            _viewActive = value;
        }
    }

    public virtual void Dispose()
    {
        
    }
}