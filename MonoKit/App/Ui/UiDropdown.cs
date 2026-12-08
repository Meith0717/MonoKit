// MonoKit - UiDropdown.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoKit.App.Ui;

/// <summary>
///     Dropdown selector: a header showing the current value with a toggle arrow. Clicking the
///     header opens a popup list below (or above if no room) with all options. Clicking an option
///     selects it and closes the popup. Clicking outside also closes it.
///     <para>
///         The popup overflows the dropdown's bounds, so <see cref="UiContainer.ClipChildren" /> is
///         false on this element. Note: an ancestor with clipping enabled (e.g. a scroll area) will
///         still clip the popup.
///     </para>
/// </summary>
public sealed class UiDropdown<T> : UiItemSelector<T>
{
    private readonly SpriteFont _font;
    private readonly UiButton _header;
    private readonly UiBox _popup;

    public UiDropdown(Texture2D? arrow, SpriteFont font, T[] items)
        : base(items)
    {
        _font = font;
        // ClipChildren stays false (default) so the popup can overflow the dropdown bounds.

        _header = new UiButton(arrow, font, string.Empty)
        {
            AlignH = UiAlign.Stretch,
            AlignV = UiAlign.Stretch,
        };
        _header.Clicked += _ => IsOpen = !IsOpen;
        Add(_header);

        _popup = new UiBox(UiOrientation.Vertical)
        {
            BackgroundColor = new Color(30, 30, 40),
            ClipChildren = true,
            Visible = false,
            Gap = 0,
        };
        Add(_popup);

        RebuildOptions();
        RefreshLabel();
    }

    /// <summary>Whether the option popup is currently visible.</summary>
    public bool IsOpen
    {
        get => _popup.Visible;
        set => _popup.Visible = value;
    }

    public float ArrowScale
    {
        set => _header.TextureScale = value;
    }

    public float LabelScale
    {
        set => _header.LabelScale = value;
    }

    public Color LabelColor
    {
        set => _header.LabelColor = value;
    }

    /// <summary>Height of each option row as a multiple of the font line spacing.</summary>
    public float OptionRowScale { get; set; } = 1.5f;

    public Color OptionBgColor { get; set; } = new(50, 50, 60);
    public Color OptionHoverColor { get; set; } = new(70, 70, 90);

    private Rectangle ScreenBounds
    {
        get
        {
            var p = Parent;
            while (p?.Parent is not null)
                p = p.Parent;
            return p?.Bounds ?? Bounds;
        }
    }

    protected override void LayoutChildren()
    {
        // Header fills the dropdown (explicit Stretch) so the whole area is clickable.
        _header.ArrangeInSlot(Bounds, UiScale);
        if (!_popup.Visible)
            return;

        var optionHeight = (int)(_font.LineSpacing * OptionRowScale * UiScale);
        var popupHeight = Options.Count * optionHeight;
        var screen = ScreenBounds;
        var fitsBelow = Bounds.Bottom + popupHeight <= screen.Bottom;
        var popupY = fitsBelow ? Bounds.Bottom : Math.Max(screen.Y, Bounds.Y - popupHeight);

        _popup.ArrangeInSlot(new Rectangle(Bounds.X, popupY, Bounds.Width, popupHeight), UiScale);
    }

    protected override void OnUpdate(UiInput input, double dt)
    {
        base.OnUpdate(input, dt);

        // Click outside both the header and the popup closes it.
        if (
            _popup.Visible
            && input.LeftPressed
            && !Bounds.Contains(input.MousePosition)
            && !_popup.Bounds.Contains(input.MousePosition)
        )
            IsOpen = false;
    }

    protected override void OnItemsChanged()
    {
        RebuildOptions();
    }

    private void RebuildOptions()
    {
        _popup.Clear();
        for (var i = 0; i < Options.Count; i++)
        {
            var index = i;
            var btn = new UiButton(null, _font, Options[i]?.ToString())
            {
                BackgroundColor = OptionBgColor,
                AlignH = UiAlign.Stretch, // fill the popup width
                Height = (int)(_font.LineSpacing * OptionRowScale),
            };
            btn.Clicked += _ =>
            {
                Select(index);
                IsOpen = false;
            };
            _popup.Add(btn);
        }
    }

    protected override void RefreshLabel()
    {
        _header.Label = Options.Count == 0 ? string.Empty : Options[SelectedIndex]?.ToString();
    }
}
