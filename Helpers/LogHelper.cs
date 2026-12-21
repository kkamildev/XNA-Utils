

namespace XnaUtils.Helpers;

public static class LogHelper
{
    public static void SaveErrorLog(string errorContent)
    {
        Directory.CreateDirectory(Setup.Settings.LogsFolderPath);
        string logPath = Path.Join(Setup.Settings.LogsFolderPath, $"{DateTime.Now:yyyy-MM-dd}.txt");
        if(File.Exists(logPath))
        {
            File.AppendAllText(logPath, errorContent);
        } else
        {
            File.WriteAllText(logPath, errorContent);
        }
    }
}