
using XnaUtils.Animations;
using XnaUtils.Components.Sprites;

namespace XnaUtils.Components.UI;
/// <summary>
/// Represents transition screen 
/// </summary>
/// <typeparam name="T">Enum of textures</typeparam>
public class TransitionScreen<T> where T : struct, Enum
{
    protected LinearAnimation _animation;
    protected Sprite<T> _background;
    /// <summary>
    /// Constructor of TransitionScreen
    /// </summary>
    /// <param name="animation">Animation of transition</param>
    /// <param name="background">Transition background Sprite</param>
    public TransitionScreen(LinearAnimation animation, Sprite<T> background)
    {
        _animation = animation;
        _background = background;
    }

    public virtual void Draw()
    {
        _background.Draw();
    }

    public virtual void Update()
    {
        if(_animation.BaseProgress < 1f)
        {
            _animation.Update();
            _background.Alpha = _animation.Progress;
        } 
    }

}