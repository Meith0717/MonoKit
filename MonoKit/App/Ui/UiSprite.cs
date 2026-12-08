// MonoKit - UiSprite.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoKit.App.Ui;

/// <summary>Image element sized from its texture.</summary>
public class UiSprite : UiElement
{
    public UiSprite(Texture2D? texture, float scale = 1f)
    {
        Texture = texture;
        Scale = scale;
    }

    /// <summary>May be null (e.g. a button that only shows a background color); draws nothing then.</summary>
    public Texture2D? Texture { get; set; }

    public float Scale { get; set; }
    public Color Color { get; set; } = Color.White;

    protected internal override void Measure()
    {
        DesiredSize = Texture is null
            ? new Vector2(1, 1)
            : new Vector2(Texture.Width * Scale, Texture.Height * Scale);
    }

    protected override void OnDraw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        if (Texture is not null)
            spriteBatch.Draw(Texture, Bounds, Color);
    }
}
