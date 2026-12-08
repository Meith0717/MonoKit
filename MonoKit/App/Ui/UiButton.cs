// MonoKit - UiButton.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoKit.App.Ui;

/// <summary>
///     Clickable button backed by a texture with an optional centered text label.
///     Fires <see cref="UiElement.Clicked" /> on release over the button.
/// </summary>
public class UiButton : UiContainer
{
    private readonly UiSprite _background;
    private readonly UiText? _label;

    public UiButton(Texture2D? texture, SpriteFont? font = null, string? label = null)
    {
        _background = new UiSprite(texture) { AlignH = UiAlign.Stretch, AlignV = UiAlign.Stretch };
        Add(_background);

        if (font is not null)
        {
            _label = new UiText(font, label)
            {
                AlignH = UiAlign.Center,
                AlignV = UiAlign.Center,
                Color = LabelColor,
            };
            Add(_label);
        }
    }

    public Color TextureIdleColor { get; set; } = Color.White;
    public Color TextureHoverColor { get; set; } = Color.MonoGameOrange;
    public Color TextureDisableColor { get; set; } = Color.DarkGray;
    public Color LabelColor { get; set; } = Color.Black;
    public Color LabelHoverColor { get; set; } = Color.MonoGameOrange;
    public Color LabelDisableColor { get; set; } = Color.DarkGray;

    public string? Label
    {
        get => _label?.Text;
        set
        {
            if (_label is not null)
                _label.Text = value;
        }
    }

    public float LabelScale
    {
        get => _label?.Scale ?? 1f;
        set
        {
            if (_label is not null)
                _label.Scale = value;
        }
    }

    public Texture2D? Texture
    {
        get => _background.Texture;
        set => _background.Texture = value;
    }

    public float TextureScale
    {
        get => _background.Scale;
        set => _background.Scale = value;
    }

    protected internal override bool WantsInput => true;

    protected internal override void Measure()
    {
        _background.Measure();
        var bg = _background.DesiredSize;
        if (_label is null)
        {
            DesiredSize = bg;
            return;
        }

        _label.Measure();
        DesiredSize = new Vector2(
            Math.Max(bg.X, _label.DesiredSize.X),
            Math.Max(bg.Y, _label.DesiredSize.Y)
        );
    }

    protected override void OnUpdate(UiInput input, double dt)
    {
        base.OnUpdate(input, dt);

        _background.Color =
            !Enabled ? TextureDisableColor
            : IsHovered ? TextureHoverColor
            : TextureIdleColor;

        if (_label is not null)
            _label.Color =
                !Enabled ? LabelDisableColor
                : IsHovered ? LabelHoverColor
                : LabelColor;
    }

    protected override void LayoutChildren()
    {
        // Both background and label fill the button; label centers itself via its Align.
        foreach (var child in Children)
            child.ArrangeInSlot(Bounds, UiScale);
    }
}
