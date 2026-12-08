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
///     invokes its action. Without injected textures the popup and entries render flat;
///     <see cref="PopupTexture" />/<see cref="EntryTexture" /> restyle them (stretched, owner-kept).
///     Menus nest via <see cref="AddMenu" />: a submenu row opens its popup sideways next to
///     this menu's popup.
/// </summary>
public sealed class UiMenu : UiContainer
{
    private const float DetachPx = 8f; // gap between header and popup
    private const float EntryPaddingPx = 10f; // horizontal padding around entry labels
    private const float EntryWidthFraction = .94f;
    private const float EntryHeightFraction = .9f;

    private abstract record Row;

    private sealed record EntryRow(string Label, Action OnClick) : Row;

    private sealed record MenuRow(UiMenu Submenu) : Row;

    private readonly List<Row> _rows = [];
    private readonly List<UiButton> _entryButtons = [];
    private readonly SpriteFont _font;

    private readonly UiButton _header;
    private readonly UiBox _popup;
    private Texture2D? _entryTexture;

    private Color _optionBgColor = new(50, 50, 60);
    private Color _optionHoverColor = new(70, 70, 90);

    private Color _optionIdleColor = Color.Transparent;

    private float _optionLabelScale = 1f;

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
            BackgroundColor = OptionBgColor,
            Visible = false,
            // Unclipped so a nested submenu's popup can overflow to the side.
            ClipChildren = false,
            Gap = 0,
        };
        Add(_popup);
    }

    /// <summary>Whether the entry popup is currently visible. Closing also closes nested submenus.</summary>
    public bool IsOpen
    {
        get => _popup.Visible;
        set
        {
            _popup.Visible = value;
            if (!value)
                foreach (var child in _popup.Children)
                    if (child is UiMenu submenu)
                        submenu.IsOpen = false;
        }
    }

    /// <summary>Header label text.</summary>
    public string? Label
    {
        get => _header.Label;
        set => _header.Label = value;
    }

    /// <summary>Frame texture stretched over the popup bounds; flat fill when unset.</summary>
    public Texture2D? PopupTexture
    {
        get => _popup.BackgroundTexture;
        set
        {
            _popup.BackgroundTexture = value;
            _popup.BackgroundColor = OptionBgColor;
        }
    }

    /// <summary>Pill texture stretched over each entry; flat fill when unset.</summary>
    public Texture2D? EntryTexture
    {
        get => _entryTexture;
        set
        {
            _entryTexture = value;
            RebuildEntries();
        }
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

    public Color HeaderHoverColor
    {
        set => _header.TextureHoverColor = value;
    }

    /// <summary>Text size of entry labels; row height follows it.</summary>
    public float OptionLabelScale
    {
        get => _optionLabelScale;
        set
        {
            _optionLabelScale = value;
            RebuildEntries();
        }
    }

    /// <summary>Height of each entry row as a multiple of the scaled line spacing.</summary>
    public float OptionRowScale { get; set; } = 1.5f;

    /// <summary>Fill of the popup when no texture is injected, tint when one is; re-applies on change.</summary>
    public Color OptionBgColor
    {
        get => _optionBgColor;
        set
        {
            _optionBgColor = value;
            _popup.BackgroundColor = value;
        }
    }

    /// <summary>Tint of an entry pill at rest; transparent when no texture is injected.</summary>
    public Color OptionIdleColor
    {
        get => _optionIdleColor;
        set
        {
            _optionIdleColor = value;
            RebuildEntries();
        }
    }

    /// <summary>Highlight of an entry while hovered.</summary>
    public Color OptionHoverColor
    {
        get => _optionHoverColor;
        set
        {
            _optionHoverColor = value;
            RebuildEntries();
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

    /// <summary>Adds an action entry; rows render in registration order.</summary>
    public void AddEntry(string label, Action onClick)
    {
        _rows.Add(new EntryRow(label, onClick));
        RebuildEntries();
    }

    public void AddMenu(string label, UiMenu submenu)
    {
        submenu.Label = label;
        submenu.LabelScale = OptionLabelScale;
        _rows.Add(new MenuRow(submenu));
        RebuildEntries();
    }

    // Size like the header button so slots treat menus and buttons identically.
    protected internal override void Measure()
    {
        _header.Measure();
        DesiredSize = _header.DesiredSize;
    }

    protected override void LayoutChildren()
    {
        _header.ArrangeInSlot(Bounds, UiScale);
        if (!_popup.Visible)
            return;

        var entryHeight = (int)(_font.LineSpacing * OptionRowScale * OptionLabelScale * UiScale);
        var popupHeight = _rows.Count * entryHeight;
        var detach = (int)(DetachPx * UiScale);
        var padding = (int)(EntryPaddingPx * UiScale);
        var labelWidth = 0;
        foreach (var row in _rows)
        {
            var label = row switch
            {
                EntryRow entry => entry.Label,
                MenuRow menuRow => menuRow.Submenu.Label,
                _ => null,
            };
            if (label is not null)
                labelWidth = Math.Max(
                    labelWidth,
                    (int)(_font.MeasureString(label).X * OptionLabelScale * UiScale)
                );
        }
        var popupWidth = Math.Max(Bounds.Width, labelWidth) + 2 * padding;
        var screen = ScreenBounds;

        Rectangle popupRect;
        if (Parent?.Parent is UiMenu)
        {
            // Nested: open sideways next to the header row, right unless there is no room.
            var fitsRight = Bounds.Right + detach + popupWidth <= screen.Right;
            var x = fitsRight
                ? Bounds.Right + detach
                : Math.Max(screen.X, Bounds.X - detach - popupWidth);
            var y = Math.Clamp(Bounds.Y, screen.Y, Math.Max(screen.Y, screen.Bottom - popupHeight));
            popupRect = new Rectangle(x, y, popupWidth, popupHeight);
        }
        else
        {
            var fitsBelow = Bounds.Bottom + detach + popupHeight <= screen.Bottom;
            var popupY = fitsBelow
                ? Bounds.Bottom + detach
                : Math.Max(screen.Y, Bounds.Y - detach - popupHeight);
            popupRect = new Rectangle(Bounds.X, popupY, popupWidth, popupHeight);
        }
        _popup.ArrangeInSlot(popupRect, UiScale);
    }

    protected override void OnUpdate(UiInput input, double dt)
    {
        base.OnUpdate(input, dt);

        // Flat mode (no entry texture): highlight the hovered row via its background fill.
        // With a texture, the texture tint already provides the hover highlight.
        if (_entryTexture is null)
            foreach (var button in _entryButtons)
                button.BackgroundColor = button.IsHovered ? OptionHoverColor : Color.Transparent;

        // Click outside the header, the popup, and any open submenu popup closes this menu.
        if (
            _popup.Visible
            && input.LeftPressed
            && !Bounds.Contains(input.MousePosition)
            && !_popup.Bounds.Contains(input.MousePosition)
            && !OpenDescendantPopupContains(input.MousePosition)
        )
            IsOpen = false;
    }

    private bool OpenDescendantPopupContains(Point point)
    {
        foreach (var child in _popup.Children)
            if (
                child is UiMenu submenu
                && submenu.IsOpen
                && (
                    submenu._popup.Bounds.Contains(point)
                    || submenu.OpenDescendantPopupContains(point)
                )
            )
                return true;
        return false;
    }

    private void RebuildEntries()
    {
        _popup.Clear();
        _entryButtons.Clear();
        foreach (var row in _rows)
            switch (row)
            {
                case EntryRow entry:
                {
                    var button = new UiButton(_entryTexture, _font, entry.Label)
                    {
                        AlignH = UiAlign.Center,
                        RelWidth = EntryWidthFraction,
                        RelHeight = EntryHeightFraction,
                        LabelScale = OptionLabelScale,
                        LabelColor = Color.WhiteSmoke,
                        LabelHoverColor = Color.White,
                        LabelDisableColor = Color.WhiteSmoke,
                        BackgroundColor = Color.Transparent,
                        TextureIdleColor = OptionIdleColor,
                        TextureHoverColor = OptionHoverColor,
                    };
                    button.Clicked += _ =>
                    {
                        IsOpen = false;
                        entry.OnClick();
                    };
                    _popup.Add(button);
                    _entryButtons.Add(button);
                    break;
                }
                case MenuRow menuRow:
                    menuRow.Submenu.LabelScale = OptionLabelScale;
                    _popup.Add(menuRow.Submenu);
                    break;
            }
    }
}
