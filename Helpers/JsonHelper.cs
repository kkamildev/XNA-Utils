

using System.Text.Json;
using System.Text.Json.Serialization;

namespace XnaUtils.Helpers;

/// <summary>
/// Static class that is connected to JSON Operations
/// </summary>
public static class JsonHelper
{
    /// <summary>
    /// JSON Serializer Options that formats JSON text correctly
    /// </summary>
    public static JsonSerializerOptions Options{get;set;} = new(){WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull};

    public static JsonSerializerOptions OptionsForErrorThrowing{get;set;} = new(){WriteIndented = true, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull};
}