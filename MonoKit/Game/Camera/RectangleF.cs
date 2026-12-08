// MonoKit - RectangleF.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using Microsoft.Xna.Framework;

namespace MonoKit.Game.Camera;

/// <summary>Float-precision rectangle, e.g. world-space camera bounds. Replaces MonoGame.Extended's RectangleF.</summary>
public struct RectangleF(float x, float y, float width, float height)
{
    public float X = x;
    public float Y = y;
    public float Width = width;
    public float Height = height;

    public readonly Vector2 Location => new(X, Y);
    public readonly float Right => X + Width;
    public readonly float Bottom => Y + Height;

    public readonly bool Contains(Vector2 point)
    {
        return point.X >= X && point.X < Right && point.Y >= Y && point.Y < Bottom;
    }

    public override readonly string ToString()
    {
        return $"{{X:{X} Y:{Y} Width:{Width} Height:{Height}}}";
    }
}
