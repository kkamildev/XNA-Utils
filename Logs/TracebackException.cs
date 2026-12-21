

using System;
using System.Diagnostics;
using XnaUtils.Helpers;

namespace XnaUtils.Logs;

public class TracebackException : Exception
{
    public TracebackException(string message, bool crash = false) : base()
    {
        if(Setup.Settings.Logging)
        {
            StackTrace trace = new(true);
            MachineLog log;

            if(crash)
            {
                log = new(message, MachineLog.LogType.CRASH);
            } else
            {
                log = new(message, MachineLog.LogType.ERROR);
            }

            log.Lines.Add("----Machine params----");
            log.Lines.Add($"Operating System: {SystemHelper.GetOSName()}");
            log.Lines.Add($"CPU: {SystemHelper.GetCPUName()}");
            log.Lines.Add($"RAM: {Math.Round(SystemHelper.GetTotalRAM() / Math.Pow(1024, 3), 2)}GB");
            log.Lines.Add($"GPU: {SystemHelper.GetGPUName()}");

            log.Lines.Add($"Stack Trace:");
            
            foreach (StackFrame frame in trace.GetFrames())
            {
                log.Lines.Add($"Method: {frame.GetMethod().Name} in {frame.GetFileName()}:{frame.GetFileLineNumber()}");
            }
            
            LogHelper.SaveErrorLog(log.ToString());
        }
    }

    public TracebackException() : this("Unknown Error")
    {
        
    }
}