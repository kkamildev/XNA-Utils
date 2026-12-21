
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace XnaUtils.Components.UI;

/// <summary>
/// Responsible for rendering objects one one texture
/// </summary>
/// <typeparam name="T">Type of drawable objects that implements IDrawable</typeparam>
public class GraphRender<T> : IDisposable where T : IDrawable
{
    private readonly RenderTarget2D _renderTarget;
    private Vector2 _finalSize;
    private T[] _drawableLayers;
    /// <summary>
    /// Constructor of GraphRender class
    /// </summary>
    /// <param name="rawSize">Resolution of final texture</param>
    /// <param name="finalSize">Size that texture will be scaled</param>
    /// <param name="layers">Drawable elements count</param>
    public GraphRender(Vector2 rawSize, Vector2 finalSize, int layers)
    {
        _renderTarget = new RenderTarget2D(Setup.Graph.GraphicsDevice, (int)rawSize.X, (int)rawSize.Y);
        _finalSize = finalSize;
        _drawableLayers = new T[layers];
    }
    /// <summary>
    /// Constructor of GraphRender class
    /// </summary>
    /// <param name="rawSize">Resolution of final texture</param>
    /// <param name="finalSize">Size that texture will be scaled</param>
    public GraphRender(Vector2 rawSize, Vector2 finalSize) : this(rawSize, finalSize, 2)
    {
        
    }

    /// <summary>
    /// Final texture drawing method
    /// </summary>
    public void Draw()
    {
        Setup.Graph.GraphicsDevice.SetRenderTarget(_renderTarget);
        Setup.Graph.GraphicsDevice.Clear(Color.Black);
        foreach (IDrawable item in _drawableLayers)
        {
            item?.Draw();
        }
        Setup.Graph.GraphicsDevice.SetRenderTarget(null);

        Setup.Batch.Begin(samplerState: SamplerState.PointClamp, blendState:BlendState.NonPremultiplied);
        Setup.Batch.Draw(_renderTarget, new Rectangle(0, 0, (int)_finalSize.X, (int)_finalSize.Y), Color.White);
        Setup.Batch.End();
    }

    public void Dispose()
    {
        _renderTarget.Dispose();
        _drawableLayers = default;
    }
    /// <summary>
    /// Final size of texture that will be scaled to it
    /// </summary>
    public Vector2 FinalSize
    {
        get
        {
            return _finalSize;
        }
        set
        {
            _finalSize = value;
        }
    }
    /// <summary>
    /// returns a DrawableLayers in RenderTarget
    /// </summary>
    public T[] DrawableLayers
    {
        get
        {
            return _drawableLayers;
        }
    }

}