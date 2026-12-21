
using Microsoft.Xna.Framework;

namespace XnaUtils.DataStructures;

/// <summary>
/// Describe settings that XNnaUtils use globally
/// </summary>
public class ModuleSettings
{
    private readonly string _appDirectory = AppContext.BaseDirectory;
    private readonly bool _logging;
    private readonly string _appPath;
    private readonly string _logsFolderPath;
    private readonly string _langsFolderPath;
    private readonly Vector2 _resolution;
    private readonly Vector2 _screenSize;
    public ModuleSettings(bool logging, string appPath, string logsFolder, Vector2 resolution, Vector2 screenSize, string langsFolder)
    {
        _logging = logging;
        _appPath = appPath;
        _logsFolderPath = Path.Join(_appPath, logsFolder);
        _resolution = resolution;
        _langsFolderPath = langsFolder;
        _screenSize = screenSize;
        CreateDirectories();
    }
    public ModuleSettings(string folderName, Vector2 screenSize)
    {
        _logging = true;
        _appPath = Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), folderName);
        _logsFolderPath = Path.Join(_appPath, "logs");
        _resolution = new Vector2(1920, 1080);
        _langsFolderPath = Path.Join("Content", "lang");
        _screenSize = screenSize;
        CreateDirectories();
    }

    private void CreateDirectories()
    {
        Directory.CreateDirectory(_appPath);
        Directory.CreateDirectory(_logsFolderPath);
    }


    public bool Logging
    {
        get
        {
            return _logging;
        }
    }

    public string AppPath
    {
        get
        {
            return _appPath;
        }
    }

    public string LogsFolderPath
    {
        get
        {
            return _logsFolderPath;
        }
    }

    public string LangsFolderPath
    {
        get
        {
            return _langsFolderPath;
        }
    }

    public string AppDirectory
    {
        get
        {
            return _appDirectory;
        }
    }

    public Vector2 ScreenSize
    {
        get
        {
            return _screenSize;
        }
    }

    public Vector2 Resolution
    {
        get
        {
            return _resolution;
        }
    }
}