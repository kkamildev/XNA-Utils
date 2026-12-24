
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace XnaUtils.Input;

public class PointerManager
{
    private Point _pointerPosition, _primaryPointerPosition, _primaryPosition;
    private readonly float _padDeadzone = 0.2f;

    public float PadSensitivity{get;set;} = 1f;
    public float MouseSensitivity{get;set;} = 1f;

    public PointerManager()
    {
        PrimaryPosition = Setup.Settings.WindowSize / new Point(2);
    }
    /// <summary>
    /// Update mouse logic
    /// </summary>
    /// <param name="state">XNA MouseState</param>
    public void Update(MouseState state)
    {
        Mouse.SetPosition(Setup.Settings.WindowSize.X / 2, Setup.Settings.WindowSize.Y / 2);
        Vector2 differ = (state.Position - Setup.Settings.WindowSize / new Point(2)).ToVector2() * MouseSensitivity;

        if(differ != Vector2.Zero)
        {
            PrimaryPosition += differ.ToPoint();
            PrimaryCursorPosition += differ.ToPoint();
        }
    }
    /// <summary>
    /// Update gamepad leftThumbstick logic
    /// </summary>
    /// <param name="state">XNA GamePadState</param>
    public void Update(GamePadState state)
    {
        Vector2 leftStick = state.ThumbSticks.Left;

        if (leftStick.Length() < _padDeadzone) leftStick = Vector2.Zero;

        Vector2 move = new Vector2(leftStick.X, -leftStick.Y) * PadSensitivity;
        PrimaryPosition += move.ToPoint();
        PrimaryCursorPosition += move.ToPoint();
    }

    /// <summary>
    /// Calculated position in window resolution (0 to resolution) displayed on game screen
    /// </summary>
    public Point Position
    {
        get
        {
            return _pointerPosition;
        }
    }
    /// <summary>
    /// Calculated position in window bounds (0 to screen size)
    /// </summary>
    public Point PrimaryCursorPosition
    {
        get
        {
            return _primaryPointerPosition;
        }
        private set
        {
            _primaryPointerPosition = new Point(Math.Clamp(value.X, 0, Setup.Settings.WindowSize.X), Math.Clamp(value.Y, 0, Setup.Settings.WindowSize.Y));
            _pointerPosition = (_primaryPointerPosition.ToVector2() / Setup.Settings.WindowSize.ToVector2() * Setup.Settings.Resolution.ToVector2()).ToPoint();
        }
    }
    /// <summary>
    /// Full calculated position without any boundaries 
    /// </summary>
    public Point PrimaryPosition
    {
        get
        {
            return _primaryPosition;
        }
        set
        {
            _primaryPosition = value;
        }
    }

    
}