using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace FrorgWork.Graphics;

/// <summary>
/// Stores multiple textures in the form of a spritesheet and allows easy retrieval via named regions.
/// </summary>
public class TextureAtlas : IDisposable
{
    private readonly Texture2D _spritesheet;
    private readonly Dictionary<string, TextureRegion> _regions = new();
    private readonly Dictionary<string, Animation> _animations = new();

    private TextureAtlas(Texture2D spritesheet)
    {
        _spritesheet = spritesheet;
    }

    /// <summary>
    /// Adds a new region to this atlas with the specified name, coordinates, and dimensions.
    /// </summary>
    /// <param name="regionName">Name of the region to add.</param>
    /// <param name="x">X coordinate of the region.</param>
    /// <param name="y">Y coordinate of the region.</param>
    /// <param name="width">Width of the region, in pixels.</param>
    /// <param name="height">Height of the region, in pixels.</param>
    /// <exception cref="ArgumentException"><paramref name="regionName"/> already exists in this atlas.</exception>
    public void AddRegion(string regionName, int x, int y, int width, int height)
    {
        AddRegion(regionName, new Rectangle(x, y, width, height));
    }

    /// <summary>
    /// Adds a new region to this atlas with the specified name and bounds.
    /// </summary>
    /// <param name="regionName">Name of the region to add.</param>
    /// <param name="bounds">Bounds of the region.</param>
    /// <exception cref="ArgumentException"><paramref name="regionName"/> already exists in this atlas.</exception>
    public void AddRegion(string regionName, Rectangle bounds)
    {
        if (string.IsNullOrWhiteSpace(regionName))
        {
            throw new ArgumentNullException(nameof(regionName), "Region name cannot be null or empty.");
        }

        try
        {
            _regions.Add(regionName, new TextureRegion(_spritesheet, bounds));
        }
        catch (ArgumentException exception)
        {
            throw new ArgumentException($"Region \"{regionName}\" already exists in the atlas.", exception);
        }
    }

    /// <summary>
    /// Adds a new animation to this atlas with the specified name, delay, and frames.
    /// </summary>
    /// <param name="name">Name of the region.</param>
    /// <param name="delay">Delay between each frame switch.</param>
    /// <param name="frames">Every frame of this animation.</param>
    public void AddAnimation(string name, TimeSpan delay, IEnumerable<TextureRegion> frames)
    {
        _animations.Add(name, new Animation(delay, frames));
    }

    /// <summary>
    /// Gets the region with the specified name inside this <see cref="TextureAtlas"/>.
    /// </summary>
    /// <param name="name">Name of the region to get.</param>
    /// <returns>A <see cref="TextureRegion"/>.</returns>
    /// <exception cref="KeyNotFoundException">The specified region does not exist in this atlas.</exception>
    public TextureRegion GetRegion(string name)
    {
        try
        {
            return _regions[name];
        }
        catch (KeyNotFoundException e)
        {
            throw new KeyNotFoundException($"Region \"{name}\" was not found in the atlas.", e);
        }
    }

    /// <summary>
    /// Gets the animation with the specified name inside this <see cref="TextureAtlas"/>.
    /// </summary>
    /// <param name="name">Name of the animation to get.</param>
    /// <returns>An <see cref="Animation"/>.</returns>
    /// <exception cref="KeyNotFoundException">The specified animation does not exist in this atlas.</exception>
    public Animation GetAnimation(string name)
    {
        try
        {
            return _animations[name];
        }
        catch (KeyNotFoundException e)
        {
            throw new KeyNotFoundException($"Animation \"{name}\" was not found in the atlas.", e);
        }
    }

    /// <summary>
    /// Creates a sprite from the specified region.
    /// </summary>
    /// <param name="regionName">Name of the region to create the sprite from.</param>
    /// <returns>A new <see cref="Sprite"/> instance.</returns>
    public Sprite CreateSprite(string regionName)
    {
        return GetRegion(regionName).ToSprite();
    }

    /// <summary>
    /// Creates an animated sprite from the specified animation.
    /// </summary>
    /// <param name="animationName">Name of the animation to create the sprite from.</param>
    /// <returns>A new <see cref="AnimatedSprite"/> instance.</returns>
    public AnimatedSprite CreateAnimatedSprite(string animationName)
    {
        return GetAnimation(animationName).ToAnimatedSprite();
    }

    /// <summary>
    /// Creates a new spritesheet from the specified XML file.
    /// </summary>
    /// <param name="contentManager">The content manager to use for loading this texture.</param>
    /// <param name="path">Path to the file to load, relative to the root content directory.</param>
    /// <returns>A new <see cref="TextureAtlas"/> instance loaded from the specified file.</returns>
    [Pure]
    public static TextureAtlas FromFile(ContentManager contentManager, string path)
    {
        var filePath = Path.Combine(contentManager.RootDirectory, path);
        using var stream = File.OpenRead(filePath);
        using var reader = XmlReader.Create(stream);
        var doc = XDocument.Load(reader);

        var root = doc.Root;
        if (root is null || !root.HasElements)
        {
            throw new XmlException("XML file cannot be empty.");
        }

        var texturePath = root.Element("Texture")?.Value;
        if (texturePath is null)
        {
            throw new XmlException("XML file must contain Texture element.");
        }

        var texture = contentManager.Load<Texture2D>(texturePath);
        var spritesheet = new TextureAtlas(texture);

        // Regions syntax:
        // <Regions>
        //      <Region name="spriteOne" x="0" y="0" width="32" height="32" />
        //      <Region name="spriteTwo" x="32" y="0" width="32" height="32" />
        // </Regions>
        var regions = root.Element("Regions")?.Elements("Region");
        if (regions is not null)
        {
            foreach (var region in regions)
            {
                var name = region.Attribute("name")?.Value;
                var x = int.Parse(region.Attribute("x")?.Value ?? "0");
                var y = int.Parse(region.Attribute("y")?.Value ?? "0");
                var width = int.Parse(region.Attribute("width")?.Value ?? "0");
                var height = int.Parse(region.Attribute("height")?.Value ?? "0");

                if (width == 0 || height == 0)
                {
                    throw new XmlException("Region area must be greater than zero.");
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new XmlException("Region name cannot be null or empty.");
                }

                spritesheet.AddRegion(name, x, y, width, height);
            }
        }

        // Animations syntax:
        // <Animations>
        //      <Animation name="animation" delay="100">
        //          <Frame region="spriteOne" />
        //          <Frame region="spriteTwo" />
        //      </Animation>
        // </Animations>
        var animations = root.Element("Animations")?.Elements("Animation");
        if (animations is not null)
        {
            foreach (var animation in animations)
            {
                var name = animation.Attribute("name")?.Value;
                var delay = int.Parse(animation.Attribute("delay")?.Value ?? "100");
                var frames = animation.Elements("Frame");

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new XmlException("Region name cannot be null or empty.");
                }

                var frameList = new List<TextureRegion>();
                foreach (var frame in frames)
                {
                    var frameName = frame.Attribute("region")?.Value;

                    if (!string.IsNullOrWhiteSpace(frameName))
                    {
                        // We ignore invalid frames for now.
                        frameList.Add(spritesheet.GetRegion(frameName));
                    }
                }

                spritesheet.AddAnimation(name, TimeSpan.FromMilliseconds(delay), frameList);
            }
        }

        return spritesheet;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _spritesheet?.Dispose();
    }
}