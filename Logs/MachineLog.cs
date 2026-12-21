
using System;
using System.Collections.Generic;

namespace XnaUtils.Logs;

public class MachineLog
{
    public enum LogType : byte
    {
        INFO,
        WARN,
        ERROR,
        CRASH
    }


    private string _header, _footer;
    private readonly List<string> _lines;
    public bool OnlyTime{get;set;} = true;
    public string Separator{get;set;} = "\n";
    public MachineLog(string title)
    {
        SetHeader(title);
        _lines = [];
    }
    public MachineLog(string title, LogType type)
    {
        SetHeader(title, type);
        _lines = [];
    }

    
    public void SetHeader(string title)
    {
        _header = $"{DateTime.Now.ToString(OnlyTime ? "HH:mm:ss" : "YYYY.MM.dd HH:mm:ss")} {title}";
    }
    public void SetHeader(string title, LogType type)
    {
        string logType = type switch
        {
            LogType.INFO => "INFO",
            LogType.WARN => "WARN",
            LogType.ERROR => "ERROR",
            LogType.CRASH => "CRASH",
            _ => "Info",
        };
        _header = $"[{DateTime.Now.ToString(OnlyTime ? "HH:mm:ss" : "YYYY.MM.dd HH:mm:ss")}] ({logType}) {title}";
    }

    public void SetFooter(string footer)
    {
        _footer = footer;
    }


    public override string ToString()
    {
        return _header + Separator + string.Join(Separator, _lines) + Separator + _footer;
    }

    public List<string> Lines
    {
        get
        {
            return _lines;
        }
    }
}