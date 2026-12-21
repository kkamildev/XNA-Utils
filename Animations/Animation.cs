

using System;

namespace XnaUtils.Animations;

/// <summary>
/// Represents animation with time and finish action, base for other type of animations
/// </summary>
public class Animation
{
    public bool Loop{get;set;}
    protected readonly float _seconds;
    protected float _elapsedSeconds;
    protected Action _action;

    /// <summary>
    /// Contructor of base Animation object
    /// </summary>
    /// <param name="seconds">Value that animation will progress to end</param>
    /// <param name="onFinish">Action that will invoke when animation will finish</param>
    public Animation(float seconds, Action onFinish)
    {
        Loop = false;
        _seconds = seconds;
        _action = onFinish;
    }
    /// <summary>
    /// Method to progress animation continuously
    /// </summary>
    public void Update()
    {
        if(_elapsedSeconds < _seconds)
        {
            _elapsedSeconds += Setup.DeltaTime;
            if(_seconds < _elapsedSeconds)
            {
                _action?.Invoke();
            }
        } else if(Loop)
        {
            Reset();
        }
    }
    

    public void Reset()
    {
        _elapsedSeconds = 0f;
    }

    public virtual float Progress
    {
        get
        {
            return _elapsedSeconds / _seconds;
        }
    }
    /// <summary>
    /// Progress of base animation without other enhancements
    /// </summary>
    public float BaseProgress
    {
        get
        {
            return _elapsedSeconds / _seconds;
        }
    }
}