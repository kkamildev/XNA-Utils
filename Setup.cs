
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using XnaUtils.DataStructures;
using XnaUtils.Input;

namespace XnaUtils;

public class Setup
{
    public static bool Focused{get;set;}
    public static float DeltaTime{get;set;}
    public static GraphicsDeviceManager Graph{get; set;}
    public static SpriteBatch Batch{get;set;}
    public static ModuleSettings Settings{get;set;}
    public static LangLoader LL{get; set;}
    public static ContentLoader CL{get; set;}
}