

using System.Text.Json;
using System.Text.Json.Serialization;
using XnaUtils.Logs;

namespace XnaUtils.Input;

/// <summary>
/// Class that operates Lang resources and provide translations
/// </summary>
public class LangLoader
{
    /// <summary>
    /// Represents JSON lang file structure
    /// </summary>
    public class LangModel
    {
        [JsonRequired]
        public string Author{get;set;}
        [JsonRequired]
        public string DisplayName{get;set;}
        [JsonRequired]
        public Dictionary<string, string> Translations{get;set;}
    }
    private LangModel _langModel;
    public event Action OnChangeLanguage;

    /// <summary>
    /// Constructor that default language on startup
    /// </summary>
    /// <param name="langName">Name of file to load</param>
    /// <exception cref="Exception">throw, when something is wrong with language file</exception>
    /// <remarks>
    /// throw Exception, when something is wrong with language file
    /// </remarks>
    public LangLoader(string langName)
    {
        LoadLang(langName);
    }
    /// <summary>
    /// Loads language model and changes all translations
    /// </summary>
    /// <param name="name">Name of JSON language file without extension</param>
    /// <exception cref="LangLoadException">throw when something went wrong with loading language file</exception>
    /// <remarks>
    /// throw LangLoadException, when something is wrong with language load
    /// </remarks>
    public void LoadLang(string name)
    {
        try{
            string filePath = Path.Join(Setup.Settings.AppDirectory, Setup.Settings.LangsFolderPath, $"{name}.json");
            if(!File.Exists(filePath))
            {
                throw new Exception("Language file not found -> " + filePath);
            }
            string fileContent = File.ReadAllText(filePath);
            _langModel = JsonSerializer.Deserialize<LangModel>(fileContent);
            OnChangeLanguage?.Invoke();
        }catch(Exception e)
        {
            throw new LangLoadException(e.Message, e);
        }
    }
    /// <summary>
    /// Dict of Translation based on translation key
    /// </summary>
    public Dictionary<string, string> Translations
    {
        get
        {
            return _langModel.Translations;
        }
    }
}