
namespace XnaUtils.Animations;
/// <summary>
/// Groups and stores animations in queue and executes it one by one
/// </summary>
public class AnimationGroup
{

    private readonly LinearAnimation[] _animations;
    private int _index;
    public bool Loop{get;set;}
    /// <summary>
    /// Contructor of AnimationGroup
    /// </summary>
    /// <param name="records">Animations in queue</param>
    public AnimationGroup(LinearAnimation[] records)
    {
        _index = 0;
        _animations = records;
    }
    /// <summary>
    /// Method to progress animations in queue one by one continuously
    /// </summary>
    public void Update()
    {
        if(_index + 1 > _animations.Length)
        {
            if(Loop)
            {
                Reset();
            }
        } else
        {
            _animations[_index].Update();
            if(_animations[_index].BaseProgress >= 1f)
            {
                if(_index + 1 < _animations.Length) _index++;
            }
        }
    }
    /// <summary>
    /// Resets all animations to start values and preparing for new start
    /// </summary>
    public void Reset()
    {
        _index = 0;
        foreach (LinearAnimation animation in _animations)
        {
            animation.Reset();
        }
    }

    /// <summary>
    /// Actual executing animation
    /// </summary>
    public LinearAnimation CurrentAnimation
    {
        get
        {
            return _animations[_index];
        }
    }
    /// <summary>
    /// All animations
    /// </summary>
    public LinearAnimation[] Animations
    {
        get
        {
            return _animations;
        }
    }
    /// <summary>
    /// Index of actual executing animation
    /// </summary>
    public int Index
    {
        get
        {
            return _index;
        }
    }
}