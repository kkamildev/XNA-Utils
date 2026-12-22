
using Microsoft.Xna.Framework;

namespace XnaUtils.DataStructures;

/// <summary>
/// Describe settings that XNnaUtils use globally
/// </summary>
public class ModuleSettings
{
    private readonly string _appDirectory = AppContext.BaseDirectory;
    private readonly string _appPath;
    private readonly string _langsFolderPath;
    private readonly Point _resolution;
    private Point _windowSize;
    public ModuleSettings(string appPath, Point resolution, Point windowSize, string langsFolder)
    {
        _appPath = appPath;
        _resolution = resolution;
        _langsFolderPath = langsFolder;
        _windowSize = windowSize;
        CreateDirectories();
    }
    public ModuleSettings(string folderName, Point windowSize)
    {
        _appPath = Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), folderName);
        _resolution = new Point(1920, 1080);
        _langsFolderPath = Path.Join("Content", "lang");
        _windowSize = windowSize;
        CreateDirectories();
    }

    private void CreateDirectories()
    {
        Directory.CreateDirectory(_appPath);
    }

    public string AppPath
    {
        get
        {
            return _appPath;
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

    public Point WindowSize
    {
        get
        {
            return _windowSize;
        }
        set
        {
            _windowSize = value;
        }
    }

    public Point Resolution
    {
        get
        {
            return _resolution;
        }
    }
}