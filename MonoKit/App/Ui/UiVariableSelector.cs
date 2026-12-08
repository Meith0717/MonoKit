// MonoKit - UiVariableSelector.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoKit.App.Ui;

/// <summary>
///     Value picker: left/right arrow buttons with a centered label showing the current value.
///     Clicking an arrow cycles through <see cref="Items" /> with wrap-around.
/// </summary>
public sealed class UiVariableSelector<T> : UiItemSelector<T>
{
    private readonly UiButton _arrowLeft;
    private readonly UiButton _arrowRight;
    private readonly UiText _label;

    public UiVariableSelector(Texture2D leftArrow, Texture2D rightArrow, SpriteFont font, T[] items)
        : base(items)
    {
        _arrowLeft = new UiButton(leftArrow) { AlignH = UiAlign.Start };
        _arrowLeft.Clicked += _ => Step(-1);

        _arrowRight = new UiButton(rightArrow) { AlignH = UiAlign.End };
        _arrowRight.Clicked += _ => Step(1);

        _label = new UiText(font) { AlignH = UiAlign.Center, AlignV = UiAlign.Center };
        RefreshLabel();

        Add(_arrowLeft);
        Add(_label);
        Add(_arrowRight);
    }

    public float ArrowScale
    {
        set => _arrowLeft.TextureScale = _arrowRight.TextureScale = value;
    }

    public float LabelScale
    {
        set => _label.Scale = value;
    }

    public Color LabelColor
    {
        set => _label.Color = value;
    }

    public bool Disabled
    {
        set => _arrowLeft.Enabled = _arrowRight.Enabled = !value;
    }

    protected internal override void Measure()
    {
        var arrowH = Math.Max(
            (_arrowLeft.Texture?.Height ?? 0) * _arrowLeft.TextureScale,
            (_arrowRight.Texture?.Height ?? 0) * _arrowRight.TextureScale
        );
        _label.Measure();
        DesiredSize = new Vector2(0, Math.Max(_label.DesiredSize.Y, arrowH));
    }

    protected override void LayoutChildren()
    {
        var arrowW = (int)
            Math.Max(
                (_arrowLeft.Texture?.Width ?? 0) * _arrowLeft.TextureScale * UiScale,
                (_arrowRight.Texture?.Width ?? 0) * _arrowRight.TextureScale * UiScale
            );
        _arrowLeft.ArrangeInSlot(new Rectangle(Bounds.X, Bounds.Y, arrowW, Bounds.Height), UiScale);
        _arrowRight.ArrangeInSlot(
            new Rectangle(Bounds.Right - arrowW, Bounds.Y, arrowW, Bounds.Height),
            UiScale
        );
        _label.ArrangeInSlot(
            new Rectangle(Bounds.X + arrowW, Bounds.Y, Bounds.Width - arrowW * 2, Bounds.Height),
            UiScale
        );
    }

    private void Step(int delta)
    {
        if (Options.Count == 0)
            return;
        Select((SelectedIndex + delta + Options.Count) % Options.Count);
    }

    protected override void RefreshLabel()
    {
        _label.Text = Options.Count == 0 ? string.Empty : Options[SelectedIndex]?.ToString();
    }
}
