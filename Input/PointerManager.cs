
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace XnaUtils.Input;

public class PointerManager
{
    private Point _pointerPosition, _primaryPointerPosition, _primaryPosition;
    private readonly float _padSensitivity = 5f;
    private readonly float _mouseSensitivity = 1f;
    private readonly float _padDeadzone = 0.2f;

    public PointerManager()
    {
        PrimaryPosition = Setup.Settings.ScreenSize / new Point(2);
    }
    /// <summary>
    /// Update mouse logic
    /// </summary>
    /// <param name="state">XNA MouseState</param>
    public void Update(MouseState state)
    {
        Mouse.SetPosition(Setup.Settings.ScreenSize.X, Setup.Settings.ScreenSize.Y);
        Vector2 differ = (state.Position - Setup.Settings.ScreenSize / new Point(2)).ToVector2() * _mouseSensitivity;

        if(differ != Vector2.Zero)
        {
            PrimaryPosition += differ.ToPoint();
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

        Vector2 move = new Vector2(leftStick.X, -leftStick.Y) * _padSensitivity;;
        PrimaryPosition += move.ToPoint();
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
            _primaryPointerPosition = new Point(Math.Clamp(value.X, 0, Setup.Settings.ScreenSize.X), Math.Clamp(value.Y, 0, Setup.Settings.ScreenSize.Y));
            _pointerPosition = _primaryPointerPosition / Setup.Settings.ScreenSize * Setup.Settings.Resolution;
        }
    }

    
}