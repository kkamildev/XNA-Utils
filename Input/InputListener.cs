

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using XnaUtils.Helpers;
namespace XnaUtils.Input;

/// <summary>
/// Class responsible for mapping XNA input from mouse, keyboard and pad
/// </summary>
/// <typeparam name="Control">Enum of control names</typeparam>
public class InputListener<Control> where Control : struct, Enum
{
    /// <summary>
    /// Enum of mouse keys
    /// </summary>
    public enum MouseButtons
    {
        LEFT,
        RIGHT,
        MIDDLE
    }
    /// <summary>
    /// Class that represent map between Control and Keyboard, mouse, pad keys
    /// </summary>
    public class ControlMap
    {
        public Control Control{get;set;}
        public Keys? KeyboardKey{get;set;}
        public Buttons? PadKey{get;set;}
        public MouseButtons? MouseButton{get;set;}

        public override bool Equals(object obj)
        {
            if (obj is ControlMap other)
                return EqualityComparer<Control>.Default.Equals(other.Control, Control);
            return false;

        }
        public override int GetHashCode()
        {
            return Control.GetHashCode();
        }
    }

    public event Action<string> OnPressedAnyKeyboardKey;
    private readonly Dictionary<ControlMap, Action<bool>> _actions;
    private event Action _anyKeyPressedAction;
    private KeyboardState _keyboardState;
    private MouseState _mouseState;
    private GamePadState _gamePadState;
    private readonly HashSet<Control> _pressedControls;
    private readonly HashSet<ControlMap> _controls;
    private readonly List<Action> _actionsToExec;
    private readonly Lock _lockObject = new();
    
    public InputListener()
    {
        _pressedControls = [];
        _actions = [];
        _controls = [];
        _actionsToExec = [];
    }
    /// <summary>
    /// Injects controlsMaps to hashset
    /// </summary>
    /// <param name="controls">ControlMap array</param>
    public void InjectControls(ControlMap[] controls)
    {
        _controls.UnionWith(controls);
    }
    /// <summary>
    /// Removes selected controls due to Control value
    /// </summary>
    /// <param name="controls">ControlMaps that will be removed</param>
    public void UnInjectControls(ControlMap[] controls)
    {
        _controls.RemoveWhere((control) => controls.Any((obj) => EqualityComparer<Control>.Default.Equals(control.Control, obj.Control)));
    }

    /// <summary>
    /// Subscribes action to given Control value
    /// </summary>
    /// <param name="control">Control value from enum</param>
    /// <param name="action">Click action with bool value. Returns true where control is hold, when controll is only single click false</param>
    public void SubscribeAction(Control control, Action<bool> action)
    {
        lock (_lockObject)
        {
            ControlMap controlMap = _controls.FirstOrDefault((controlMap) => EqualityComparer<Control>.Default.Equals(controlMap.Control, control));
            if(controlMap != null)
            {
                if(!_actions.ContainsKey(controlMap)) _actions[controlMap] = null;
                _actions[controlMap] += action;
            }
        }
    }
    /// <summary>
    /// Subscribes action to any pressed control
    /// </summary>
    /// <param name="anyKeyPressedAction">Click action that will invoke after any key click/hold</param>
    public void SubcribeAnyKeyPressedAction(Action anyKeyPressedAction)
    {
        _anyKeyPressedAction += anyKeyPressedAction;
    }
    /// <summary>
    /// Unsubscribes action to given Control value
    /// </summary>
    /// <param name="control">Control value from enum</param>
    /// <param name="action">Click action with bool value. Returns true where control is hold, when controll is only single click false</param>
    public void UnSubscribeAction(Control control, Action<bool> action)
    {
        lock (_lockObject)
        {
            ControlMap controlMap = _controls.FirstOrDefault((controlMap) => EqualityComparer<Control>.Default.Equals(controlMap.Control, control));
            if(controlMap != null)
            {
                if(!_actions.ContainsKey(controlMap)) _actions[controlMap] = null;
                _actions[controlMap] -= action;
            }
        }
    }
    /// <summary>
    /// Unsubscribes action to any pressed control
    /// </summary>
    /// <param name="anyKeyPressedAction">Click action that will invoke after any key click/hold</param>
    public void UnsubcribeAnyKeyPressedAction(Action anyKeyPressedAction)
    {
        _anyKeyPressedAction -= anyKeyPressedAction;
    }

    /// <summary>
    /// Checks if mapped ControlMap match with current user input
    /// </summary>
    /// <param name="controlMap">ControlMap with mapped keys</param>
    /// <returns>Returns true if controlMap match current user input, otherwise false</returns>
    private bool CheckInput(ControlMap controlMap)
    {
        if(controlMap.PadKey != null && _gamePadState.IsConnected)
        {
            if(_gamePadState.IsButtonDown((Buttons)controlMap.PadKey))
            {
                return true;
            }
        }
        if(controlMap.KeyboardKey != null)
        {
            if(_keyboardState.IsKeyDown((Keys)controlMap.KeyboardKey))
            {
                return true;
            }
            return false;
        }
        if(controlMap.MouseButton != null)
        {
            if(controlMap.MouseButton == MouseButtons.LEFT &&_mouseState.LeftButton == ButtonState.Pressed)
            {
                return true;
            }
            if(controlMap.MouseButton == MouseButtons.RIGHT &&_mouseState.RightButton == ButtonState.Pressed)
            {
                return true;
            }
            if(controlMap.MouseButton == MouseButtons.MIDDLE &&_mouseState.MiddleButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;
        }

        return false;
    }  
    /// <summary>
    /// Update method to listening on user input continuously
    /// </summary>
    public void Update()
    {
        _keyboardState = Keyboard.GetState();
        _mouseState = Mouse.GetState();
        _gamePadState = GamePad.GetState(PlayerIndex.One);

        if(_keyboardState.GetPressedKeyCount() >= 1 || InputHelper.IsAnyMouseButtonPressed(_mouseState) || InputHelper.IsAnyPadButtonPressed(_gamePadState))
        {
            _anyKeyPressedAction?.Invoke();
        }
        // checking actions 
        lock (_lockObject)
        {
            foreach (ControlMap controlMap in _actions.Keys)
            {
                if(CheckInput(controlMap))
                {
                    _actionsToExec.Add(() => _actions[controlMap]?.Invoke(!_pressedControls.Add(controlMap.Control)));
                } else
                {
                    _pressedControls.Remove(controlMap.Control);
                }
            }
        }
        // executing actions
        foreach (Action action in _actionsToExec)
        {
            action?.Invoke();
        }
        _actionsToExec.Clear();
    }
    /// <summary>
    /// Calculates mouse position in window resolution
    /// </summary>
    /// <returns>XNA Vector2 position that represents mouse position in screen resolution</returns>
    public Vector2 GetMousePos()
    {
        Vector2 primaryPos = _mouseState.Position.ToVector2();
        return primaryPos / Setup.Settings.ScreenSize * Setup.Settings.Resolution;
    }
}