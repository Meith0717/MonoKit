// MonoKit - UiText.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoKit.App.Ui;

/// <summary>Label rendering a single string with a sprite font.</summary>
public sealed class UiText : UiElement
{
    public UiText(SpriteFont font, string? text = null)
    {
        Font = font;
        Text = text;
    }

    public SpriteFont Font { get; }
    public string? Text { get; set; }
    public float Scale { get; set; } = 1f;
    public Color Color { get; set; } = Color.Black;

    /// <summary>Optional live text source, refreshed each frame in <see cref="OnUpdate" />.</summary>
    public Func<string>? TextProvider { get; set; }

    protected internal override void Measure()
    {
        var dim = string.IsNullOrEmpty(Text) ? Vector2.Zero : Font.MeasureString(Text);
        DesiredSize = new Vector2(dim.X * Scale, dim.Y * Scale);
    }

    protected override void OnUpdate(UiInput input, double dt)
    {
        if (TextProvider is not null)
            Text = TextProvider();
    }

    protected override void OnDraw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        if (string.IsNullOrEmpty(Text))
            return;
        spriteBatch.DrawString(
            Font,
            Text,
            Bounds.Location.ToVector2(),
            Color,
            0,
            Vector2.Zero,
            UiScale * Scale,
            SpriteEffects.None,
            1
        );
    }
}
