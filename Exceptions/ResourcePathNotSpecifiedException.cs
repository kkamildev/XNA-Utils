
namespace XnaUtils.Exceptions;

public class ResourcePathNotSpecifiedException : Exception
{
    public ResourcePathNotSpecifiedException() : base("Invalid Resource data, Resource Path must be specified")
    {
        
    }
    public ResourcePathNotSpecifiedException(Exception innerException) : base("Invalid Resource data, Resource Path must be specified", innerException)
    {
        
    }
}