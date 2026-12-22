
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
    private Point _finalSize, _offset;
    private T[] _drawableLayers;
    /// <summary>
    /// Constructor of GraphRender class
    /// </summary>
    /// <param name="rawSize">Resolution of final texture</param>
    /// <param name="finalSize">Size that texture will be scaled</param>
    /// <param name="layers">Drawable elements count</param>
    public GraphRender(Point rawSize, Point finalSize, int layers)
    {
        _renderTarget = new RenderTarget2D(Setup.Graph.GraphicsDevice, rawSize.X, rawSize.Y);
        FinalSize = finalSize;
        _drawableLayers = new T[layers];
    }
    /// <summary>
    /// Constructor of GraphRender class
    /// </summary>
    /// <param name="rawSize">Resolution of final texture</param>
    /// <param name="finalSize">Size that texture will be scaled</param>
    public GraphRender(Point rawSize, Point finalSize) : this(rawSize, finalSize, 2)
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
        Setup.Batch.Draw(_renderTarget, new Rectangle(_offset.X, _offset.Y, _finalSize.X, _finalSize.Y), Color.White);
        Setup.Batch.End();
    }

    public void Dispose()
    {
        _renderTarget.Dispose();
        _drawableLayers = default;
    }

    public static Point CalculateSizeByAspectRadio(Point rawWindowSize, float aspectRatio)
    {
        Point finalPoint;
        finalPoint = new((int)MathF.Round(rawWindowSize.Y * aspectRatio), rawWindowSize.Y);
        if(finalPoint.X > rawWindowSize.X)
        {
            finalPoint = new(rawWindowSize.X, (int)MathF.Round(rawWindowSize.X * (1 / aspectRatio)));
        }
        return finalPoint;
    }
    /// <summary>
    /// Final size of texture that will be scaled to it
    /// </summary>
    public Point FinalSize
    {
        get
        {
            return _finalSize;
        }
        set
        {
            _finalSize = value;
            Point viewportSize = new(Setup.Graph.GraphicsDevice.Viewport.Width, Setup.Graph.GraphicsDevice.Viewport.Height);
            _offset = (viewportSize - _finalSize) / new Point(2);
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