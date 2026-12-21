
using System;
using System.Threading.Tasks;
using XnaUtils.Helpers;
using XnaUtils.States;

namespace XnaUtils.Diagnostics;

/// <summary>
/// Counter that calculate used ram by application
/// </summary>
public class UsedRamCounter : IDisposable
{
    private readonly AsyncState _ramTaskState;
    private readonly ValueState<int> _ramState;

    public UsedRamCounter(Action<int> onRamUsageChange)
    {
        _ramState = new(onRamUsageChange);
        _ramTaskState = new(RamEvent);
        _ramTaskState.Run();
    }

    /// <summary>
    /// Task that by second calculate used ram and save it to state
    /// </summary>
    /// <returns>Async Task (awaitable)</returns>
    private async Task RamEvent()
    {
        while(true)
        {
            _ramState.CurrentValue = (int)(SystemHelper.GetAppRamUsage() / Math.Pow(1024, 2));
            await Task.Delay(1000);
        }
    }



    public void Dispose()
    {
        _ramTaskState.Dispose();
    }
}