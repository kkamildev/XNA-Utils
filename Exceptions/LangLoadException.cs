
namespace XnaUtils.Exceptions;

public class LangLoadException : Exception
{
    public LangLoadException(string additionalMessage) : base($"Language file loading failed. {additionalMessage}")
    {
        
    }
    public LangLoadException(string additionalMessage, Exception innerException) : base($"Language file loading failed. {additionalMessage}", innerException)
    {
        
    }
}