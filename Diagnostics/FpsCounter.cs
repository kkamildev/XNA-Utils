

namespace XnaUtils.Diagnostics;

/// <summary>
/// FPS counter that calculate FPS using DeltaTime
/// </summary>
public sealed class FpsCounter
{
    private int _frameCount = 0;
    private double _elapsedTime = 0;
    public int Fps { get; private set; }
    /// <summary>
    /// Update loop to calculate FPS in real time
    /// </summary>
    public void Update()
    {
        _elapsedTime += Setup.DeltaTime;
        _frameCount++;

        if (_elapsedTime >= 1.0)
        {
            Fps = _frameCount;
            _frameCount = 0;
            _elapsedTime = 0;
        }
    }
}