// MonoKit - UiMenu.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoKit.App.Ui;

/// <summary>
///     Dropdown menu: fixed header label; clicking opens a popup listing action entries.
///     Unlike <see cref="UiDropdown{T}" /> it holds no selection state - every entry click
///     invokes its action.
/// </summary>
public sealed class UiMenu : UiContainer
{
    private readonly UiButton _header;
    private readonly UiBox _popup;
    private readonly SpriteFont _font;
    private readonly List<(string Label, Action OnClick)> _entries = [];

    public UiMenu(Texture2D? headerTexture, SpriteFont font, string label)
    {
        _font = font;
        // ClipChildren stays false (default) so the popup can overflow the menu bounds.

        _header = new UiButton(headerTexture, font, label)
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
    }

    /// <summary>Whether the entry popup is currently visible.</summary>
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

    public Color HeaderIdleColor
    {
        set => _header.TextureIdleColor = value;
    }

    /// <summary>Height of each entry row as a multiple of the font line spacing.</summary>
    public float OptionRowScale { get; set; } = 1.5f;

    public Color OptionBgColor { get; set; } = new(50, 50, 60);
    public Color OptionHoverColor { get; set; } = new(70, 70, 90);

    /// <summary>Adds an action entry; rows render in registration order.</summary>
    public void AddEntry(string label, Action onClick)
    {
        _entries.Add((label, onClick));
        RebuildEntries();
    }

    protected override void LayoutChildren()
    {
        _header.ArrangeInSlot(Bounds, UiScale);
        if (!_popup.Visible)
            return;

        var entryHeight = (int)(_font.LineSpacing * OptionRowScale * UiScale);
        var popupHeight = _entries.Count * entryHeight;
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

    private void RebuildEntries()
    {
        _popup.Clear();
        foreach (var (label, onClick) in _entries)
        {
            var button = new UiButton(null, _font, label)
            {
                BackgroundColor = OptionBgColor,
                AlignH = UiAlign.Stretch, // fill the popup width
                Height = (int)(_font.LineSpacing * OptionRowScale),
            };
            button.Clicked += _ =>
            {
                IsOpen = false;
                onClick();
            };
            _popup.Add(button);
        }
    }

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
}
