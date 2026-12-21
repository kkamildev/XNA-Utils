
namespace XnaUtils.Components.UI;

/// <summary>
/// Interface that represents scene
/// </summary>
public interface IScene : IDisposable, IDrawable
{
    public void Update();
}