
using System;
using System.Threading.Tasks;
using XnaUtils.Animations;
using XnaUtils.States;

namespace XnaUtils.Components.UI;

/// <summary>
/// Abstraction that represents async loader
/// </summary>
public abstract class LazyLoadingBase : IDisposable, IDrawable
{
    protected Animation _inAnimation, _outAnimation;
    protected AsyncState _asyncState;
    /// <summary>
    /// Constructor for LazyLoadingBase
    /// </summary>
    /// <param name="inAnimation">Animation that happen before task execution</param>
    /// <param name="outAnimation">Animation that happen after task execution</param>
    /// <param name="taskFactory">Async task to do</param>
    public LazyLoadingBase(Animation inAnimation, Animation outAnimation, Func<Task> taskFactory)
    {
        _inAnimation = inAnimation;
        _outAnimation = outAnimation;
        _asyncState = new(taskFactory);
    }


    public virtual void Draw()
    {
        
    }

    public virtual void Update()
    {
        if(!Finished)
        {
            if(_inAnimation.BaseProgress >= 1)
            {
                if(_asyncState.Empty) _asyncState.Run();
                if(_asyncState.Completed)
                {
                    _outAnimation.Update();
                }
            }
            _inAnimation.Update();
        }
    }
    /// <summary>
    /// returns true when task and all animations are complete
    /// </summary>
    public bool Finished {
        get
        {
            return _outAnimation.BaseProgress >= 1;
        }
    }
    /// <summary>
    /// Async state of the async loading
    /// </summary>
    public AsyncState State
    {
        get
        {
            return _asyncState;
        }
        set
        {
            _asyncState = value;
        }
    }

    public virtual void Dispose()
    {
        _asyncState.Dispose();
    }
}