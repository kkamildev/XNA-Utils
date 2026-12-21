

namespace XnaUtils.States;

/// <summary>
/// Represents value state on detects change of value
/// </summary>
/// <typeparam name="T">State value type</typeparam>
public class ValueState<T>
{
    private T _prevValue;
    private readonly Action<T> _onChange;
    /// <summary>
    /// Contructor of valueState
    /// </summary>
    /// <param name="onChange">Action with new value that invokes when value changes</param>
    public ValueState(Action<T> onChange)
    {
        _onChange = onChange;
    }

    /// <summary>
    /// Contructor of valueState
    /// </summary>
    /// <param name="onChange">Action with new value that invokes when value changes</param>
    /// <param name="startValue">Start value of state</param>
    public ValueState(Action<T> onChange, T startValue) : this(onChange)
    {
        _prevValue = startValue;
    }

    /// <summary>
    /// Current value of state, when changes action will invoke
    /// </summary>
    public T CurrentValue
    {
        get
        {
            return _prevValue;
        }
        set
        {
            if(EqualityComparer<T>.Default.Equals(_prevValue, value))
            {
                return;
            }
            _onChange.Invoke(value);
            _prevValue = value;
        }
    }
}