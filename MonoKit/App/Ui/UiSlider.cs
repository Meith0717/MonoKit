// MonoKit - UiSlider.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoKit.App.Rendering;

namespace MonoKit.App.Ui;

/// <summary>
///     Slider filled proportionally to its 0-to-1 <see cref="Value" />.
///     Horizontal when wider than tall, vertical otherwise. Drag to change when interactive.
/// </summary>
public sealed class UiSlider : UiElement
{
    private float _value;

    public UiSlider(bool interactive = true)
    {
        Interactive = interactive;
    }

    public bool Interactive { get; }

    public float Value
    {
        get => _value;
        set => _value = float.Round(float.Clamp(value, 0, 1), 2);
    }

    public Color BgColor { get; set; } = new(20, 20, 20);
    public Color FillColor { get; set; } = Color.MonoGameOrange;
    public Color HoverColor { get; set; } = Color.Orange;

    protected internal override bool WantsInput => Interactive;

    public event Action<float>? ValueChanged;

    protected override void OnUpdate(UiInput input, double dt)
    {
        if (!Interactive || !Enabled)
            return;

        if (IsHeld)
        {
            var newValue =
                Bounds.Width >= Bounds.Height
                    ? (float)(input.MousePosition.X - Bounds.X) / Bounds.Width
                    : (float)(Bounds.Bottom - input.MousePosition.Y) / Bounds.Height;
            newValue = float.Round(float.Clamp(newValue, 0, 1), 2);
            if (newValue != _value)
            {
                _value = newValue;
                ValueChanged?.Invoke(_value);
            }
        }
    }

    protected override void OnDraw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        spriteBatch.FillRectangle(Bounds, BgColor);

        var fill = Bounds;
        if (Bounds.Width >= Bounds.Height) // horizontal
        {
            fill.Width = (int)(Bounds.Width * _value);
        }
        else // vertical
        {
            fill.Height = (int)(Bounds.Height * _value);
            fill.Y = Bounds.Bottom - fill.Height;
        }

        spriteBatch.FillRectangle(fill, IsHovered || IsHeld ? HoverColor : FillColor);
    }
}
