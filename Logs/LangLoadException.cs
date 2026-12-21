
namespace XnaUtils.Logs;

public class LangLoadException : Exception
{
    public LangLoadException(string message, Exception e) : base(message, e)
    {
        
    }
}