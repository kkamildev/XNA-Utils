
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace XnaUtils.Input;

public class PointerManager
{
    private Point _pointerPosition, _primaryPosition;
    private readonly float _padSensitivity = 5f;
    private readonly float _mouseSensitivity = 1f;
    private readonly float _padDeadzone = 0.2f;

    public PointerManager()
    {
        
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
        Position += move.ToPoint();
    }

    public void SetCursorPosition(Point cursorPosition)
    {
        Position = cursorPosition;
    }

    /// <summary>
    /// Calculated position in window resolution (0 to resolution)
    /// </summary>
    public Point Position
    {
        get
        {
            return _pointerPosition;
        }
        private set
        {
            _pointerPosition = value;
            _primaryPosition = value / Setup.Settings.Resolution * Setup.Settings.ScreenSize;
        }
    }
    /// <summary>
    /// Calculated position in window resolution (0 to screen size)
    /// </summary>
    public Point PrimaryPosition
    {
        get
        {
            return _primaryPosition;
        }
        private set
        {
            _primaryPosition = value;
            _pointerPosition = value / Setup.Settings.ScreenSize * Setup.Settings.Resolution;
        }
    }
}