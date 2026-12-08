// MonoKit - SpriteBatchPrimitives.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoKit.App.Rendering;

/// <summary>
///     Primitive shape drawing for <see cref="SpriteBatch" /> (filled/outlined rectangles, lines),
///     implemented on a cached 1x1 white texture so MonoKit does not depend on MonoGame.Extended.
/// </summary>
public static class SpriteBatchPrimitives
{
    private static readonly ConditionalWeakTable<GraphicsDevice, Texture2D> WhiteTextures = new();

    private static Texture2D WhiteTexture(GraphicsDevice device)
    {
        return WhiteTextures.GetValue(
            device,
            static d =>
            {
                var texture = new Texture2D(d, 1, 1);
                texture.SetData([Color.White]);
                return texture;
            }
        );
    }

    /// <summary>Fills a rectangle with a solid color.</summary>
    public static void FillRectangle(this SpriteBatch spriteBatch, Rectangle rectangle, Color color)
    {
        spriteBatch.Draw(WhiteTexture(spriteBatch.GraphicsDevice), rectangle, color);
    }

    /// <summary>Draws a rectangle outline with the given border thickness in pixels.</summary>
    public static void DrawRectangle(
        this SpriteBatch spriteBatch,
        Rectangle rectangle,
        Color color,
        int thickness = 1
    )
    {
        var white = WhiteTexture(spriteBatch.GraphicsDevice);
        spriteBatch.Draw(
            white,
            new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, thickness),
            color
        );
        spriteBatch.Draw(
            white,
            new Rectangle(rectangle.X, rectangle.Bottom - thickness, rectangle.Width, thickness),
            color
        );
        spriteBatch.Draw(
            white,
            new Rectangle(rectangle.X, rectangle.Y, thickness, rectangle.Height),
            color
        );
        spriteBatch.Draw(
            white,
            new Rectangle(rectangle.Right - thickness, rectangle.Y, thickness, rectangle.Height),
            color
        );
    }

    /// <summary>Draws a line between two points with the given thickness in pixels.</summary>
    public static void DrawLine(
        this SpriteBatch spriteBatch,
        Vector2 start,
        Vector2 end,
        Color color,
        float thickness = 1f
    )
    {
        var delta = end - start;
        if (delta == Vector2.Zero)
            return;
        var angle = (float)Math.Atan2(delta.Y, delta.X);
        spriteBatch.Draw(
            WhiteTexture(spriteBatch.GraphicsDevice),
            start,
            null,
            color,
            angle,
            Vector2.Zero,
            new Vector2(delta.Length(), thickness),
            SpriteEffects.None,
            0f
        );
    }
}
