

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace XnaUtils.Input;

/// <summary>
/// Class that operate XNA resources
/// </summary>
public class ContentLoader
{

    private readonly Dictionary<int, Texture2D> _textures;
    private readonly Dictionary<int, SpriteFont> _fonts;
    private readonly Dictionary<int, SoundEffect> _sounds;
    private readonly Dictionary<int, Song> _music;
    private readonly ContentManager _content;
    public ContentLoader(ContentManager content)
    {
        _content = content;
        _textures = [];
        _fonts = [];
        _sounds = [];
        _music = [];
    }
    /// <summary>
    /// Injects XNA resource based on name and type
    /// </summary>
    /// <typeparam name="T">Enum of resource names</typeparam>
    /// <param name="resource">Resource object to inject</param>
    public void InjectResource<T>(Resource<T> resource) where T : struct, Enum
    {
        int index = (int)(object)resource.ResourceName;
        switch(resource.TypeOfResource)
        {
            case Resource<T>.Type.TEXTURE:
                _textures.Add(index, _content.Load<Texture2D>(resource.Path));
            break;
            case Resource<T>.Type.FONT:
                _fonts.Add(index, _content.Load<SpriteFont>(resource.Path));
            break;
            case Resource<T>.Type.SOUND:
                _sounds.Add(index, _content.Load<SoundEffect>(resource.Path));
            break;
            case Resource<T>.Type.MUSIC:
                _music.Add(index, _content.Load<Song>(resource.Path));
            break; 
        }
        
    }
    /// <summary>
    /// Injects XNA resource based on name and type
    /// </summary>
    /// <typeparam name="T">Enum of resource names</typeparam>
    /// <param name="resource">Resource object to inject</param>
    /// <param name="data">Raw data of resource, skipping getting resource by path</param>
    public void InjectResource<T>(Resource<T> resource, object data) where T : struct, Enum
    {
        int index = (int)(object)resource.ResourceName;
        switch(resource.TypeOfResource)
        {
            case Resource<T>.Type.TEXTURE:
                _textures.Add(index, data as Texture2D);
            break;
            case Resource<T>.Type.FONT:
                _fonts.Add(index, data as SpriteFont);
            break;
            case Resource<T>.Type.SOUND:
                _sounds.Add(index, data as SoundEffect);
            break;
            case Resource<T>.Type.MUSIC:
                _music.Add(index, data as Song);
            break; 
        }
        
    }
    /// <summary>
    /// Dict of all XNA textures
    /// </summary>
    public Dictionary<int, Texture2D> Textures
    {
        get
        {
            return _textures;
        }
    }
    /// <summary>
    /// Dict of all XNA Fonts
    /// </summary>
    public Dictionary<int, SpriteFont> Fonts
    {
        get
        {
            return _fonts;
        }
    }
    /// <summary>
    /// Dict of all XNA sounds
    /// </summary>
    public Dictionary<int, SoundEffect> Sounds
    {
        get
        {
            return _sounds;
        }
    }
    /// <summary>
    /// Dict of all XNA Songs
    /// </summary>
    public Dictionary<int, Song> Music
    {
        get
        {
            return _music;
        }
    }
}