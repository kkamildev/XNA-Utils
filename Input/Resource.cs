
using System;

namespace XnaUtils.Input;


/// <summary>
/// XNA resource that can be loaded by ContentLoader
/// </summary>
/// <typeparam name="T">Enum contains names of resources</typeparam>
public class Resource<T> where T : struct, Enum
{
    /// <summary>
    /// Types definition of resources
    /// </summary>
    public enum Type : byte
    {
        TEXTURE,
        FONT,
        SOUND,
        MUSIC,
        MODEL,
        EFFECT,
        COLOR
    }

    private readonly string _path;
    private readonly T _resourceName;
    private readonly Type _typeOfResource;

    public Resource(T resourceName, Type typeOfResource, string path)
    {
        _resourceName = resourceName;
        _typeOfResource = typeOfResource;
        _path = path;
    }
    public Resource(T resourceName, Type typeOfResource)
    {
        _resourceName = resourceName;
        _typeOfResource = typeOfResource;
    }

    public string Path
    {
        get
        {
            return _path;
        }
    }
    public T ResourceName
    {
        get
        {
            return _resourceName;
        }
    }

    public Type TypeOfResource
    {
        get
        {
            return _typeOfResource;
        }
    }
}