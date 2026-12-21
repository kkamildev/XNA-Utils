
using System;
using System.Threading.Tasks;

namespace XnaUtils.Helpers;

/// <summary>
/// Static class that is connected to network and request operations
/// </summary>
public static class NetworkHelper
{
    /// <summary>
    /// Async function that request task with timeout time
    /// </summary>
    /// <param name="taskFactory">Factory that contains async function that will return string</param>
    /// <returns>Task (awaitable) with string return value</returns>
    public static async Task<string> RunWithTimeout(Func<Task<string>> taskFactory)
    {
        Task<string> task = taskFactory();
        Task delay = Task.Delay(5000);

        Task finished = await Task.WhenAny(task, delay);

        if (finished == delay)
            return "timeout";

        return await task;
    }
    /// <summary>
    /// Async function that request task with timeout time
    /// </summary>
    /// <typeparam name="T">Type of request result</typeparam>
    /// <param name="taskFactory"></param>
    /// <param name="timeoutMs">Timeout value, after this value task will aborted</param>
    /// <param name="timeoutValue">T Value that return when timeout ends before task ends</param>
    /// <returns>Task (awaitable) with T return value</returns>
    public static async Task<T> RunWithTimeout<T>(Func<Task<T>> taskFactory, int timeoutMs, T timeoutValue)
    {
        Task<T> task = taskFactory();
        Task delay = Task.Delay(timeoutMs);

        Task finished = await Task.WhenAny(task, delay);

        if (finished == delay)
            return timeoutValue;

        return await task;
    }
}