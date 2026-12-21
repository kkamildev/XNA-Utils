
using XnaUtils.Animations;

namespace XnaUtils.Components.UI;

public sealed class SceneManager : IDisposable
{
    private IScene _scene;

    private LazyLoadingBase _lazySceneLoader;

    private readonly GraphRender<IDrawable> _sceneGraphRenderer;
    /// <summary>
    /// Constructor of SceneManager
    /// </summary>
    /// <param name="sceneGraphRenderer">Graph Renderer that manage scenes</param>
    public SceneManager(GraphRender<IDrawable> sceneGraphRenderer)
    {
        _sceneGraphRenderer = sceneGraphRenderer;
    }
    /// <summary>
    /// Changes current scene
    /// </summary>
    /// <param name="newScene">Scene object</param>
    public void ChangeScene(IScene newScene)
    {
        _scene?.Dispose();
        _scene = newScene;
        _sceneGraphRenderer.DrawableLayers[0] = _scene;
    }
    /// <summary>
    /// Changes current scene async with lazy loader
    /// </summary>
    /// <param name="sceneFactory">Async task that return scene object</param>
    /// <param name="lazyLoadingBase">Drawable lazyLoader that represents transition between old and new scene</param>
    public void ChangeScene(Func<Task<IScene>> sceneFactory, LazyLoadingBase lazyLoadingBase)
    {
        async Task factory()
        {
            _scene?.Dispose();
            _scene = await sceneFactory.Invoke();
            _sceneGraphRenderer.DrawableLayers[0] = _scene;
        }
        _lazySceneLoader?.Dispose();
        _lazySceneLoader = lazyLoadingBase;
        _sceneGraphRenderer.DrawableLayers[1] = _lazySceneLoader;
        _lazySceneLoader.State = new States.AsyncState(factory){OnError = (e) => throw e};
    }

    public void Update()
    {
        _scene?.Update();
        _lazySceneLoader?.Update();
    }
    public void Dispose()
    {
        _scene?.Dispose();
        _lazySceneLoader?.Dispose();
    }

    public IScene Scene
    {
        get
        {
            return _scene;
        }
    }

}