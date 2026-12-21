
namespace XnaUtils.Exceptions;

public class UnsupportedResourceException : Exception
{
    public UnsupportedResourceException(byte typeOfResource) : base($"Resource Type not supported. Type {typeOfResource}")
    {
        
    }
    public UnsupportedResourceException(byte typeOfResource, Exception innerException) : base($"Resource Type not supported. Type {typeOfResource}", innerException)
    {
        
    }
}