

namespace XnaUtils.States;

/// <summary>
/// Represents async task that are running on separate thread
/// </summary>
public class AsyncState : IDisposable
{
    private readonly Func<Task> _taskFactory;
    private Action<Exception> _onError;
    private Task _currentTask;
    /// <summary>
    /// Constructor of AsyncState
    /// </summary>
    /// <param name="taskFactory">Async task to do by separate thread</param>
    public AsyncState(Func<Task> taskFactory)
    {
        _taskFactory = taskFactory;
    }
    /// <summary>
    /// Constructor of AsyncState
    /// </summary>
    /// <param name="taskFactory">Async task to do by separate thread</param>
    /// <param name="onError">Action that will be invoked when Exception will be thrown</param>
    public AsyncState(Func<Task> taskFactory, Action<Exception> onError) : this(taskFactory)
    {
        _onError = onError;
    }
    /// <summary>
    /// Method that run async task in separate thread
    /// </summary>
    public async void Run()
    {
        try
        {
            _currentTask = Task.Run(_taskFactory);
            
            await _currentTask;
        }
        catch (Exception ex)
        {
            _onError?.Invoke(ex);
        }
    }

    public void Dispose()
    {
        
    }
    /// <summary>
    /// Returns true if task have done, otherwise false
    /// </summary>
    public bool Completed
    {
        get
        {
            if(_currentTask == null) return false;
            if(_currentTask.IsFaulted) return false;
            return _currentTask.IsCompleted;
        }
    }
    /// <summary>
    /// Returns true if task is running yet, otherwise false
    /// </summary>
    public bool Progressing
    {
        get
        {
            if(_currentTask == null) return false;
            return _currentTask.Status == TaskStatus.Running;
        }
    }
    /// <summary>
    /// Return
    /// </summary>
    public bool Empty
    {
        get
        {
            return _currentTask == null;
        }
    }
    /// <summary>
    /// Action that will be invoked when Exception will be thrown
    /// </summary>
    public Action<Exception> OnError
    {
        get
        {
            return _onError;
        }
        set
        {
            _onError = value;
        }
    }
}