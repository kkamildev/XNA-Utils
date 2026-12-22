

using Microsoft.Xna.Framework;

namespace XnaUtils.Components.UI;

/// <summary>
/// Abstraction that extends UI component elements
/// </summary>
public abstract class UIBase : IDrawable
{
    protected Color _mainColor;
    protected Point _mainPosition;
    private UIBase _parent;
    /// <summary>
    /// Constructor of UIBase
    /// </summary>
    public UIBase()
    {
        _mainColor = Color.White;
        _mainPosition = Point.Zero;
    }
    /// <summary>
    /// Constructor of UIBase
    /// </summary>
    /// <param name="parent">Parent UIBase node</param>
    public UIBase(UIBase parent) : this()
    {
        _parent = parent;
    }

    public virtual void Draw()
    {
        
    }
    public virtual void Update()
    {
        
    }


    /// <summary>
    /// Calculates difference between newValue and MainPosition, and updates MainPosition with new value
    /// </summary>
    /// <param name="newValue">New value that changes MainPosition</param>
    /// <param name="changeValue">Is this function changes MainPosition with new value</param>
    /// <returns>Difference between newValue and MainPosition</returns>
    protected Point CalculatePositionDiffer(Point newValue, bool changeValue = true)
    {
        Point differ = newValue - MainPosition;
        if(changeValue) _mainPosition = newValue;
        return differ;
    }

    /// <summary>
    /// Main position of UI component
    /// </summary>
    public virtual Point MainPosition
    {
        get
        {
            return _mainPosition;
        }
        set
        {
            _mainPosition = value;
        }
    }
    /// <summary>
    /// Main color of UI element
    /// </summary>
    public virtual Color MainColor
    {
        get
        {
            return _mainColor;
        }
        set
        {
            _mainColor = value;
        }
    }
    
    public UIBase Parent
    {
        get
        {
            return _parent;
        }
    }
}