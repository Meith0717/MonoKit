// MonoKit - UiTabView.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace MonoKit.App.Ui;

/// <summary>Orientation of the tab button bar.</summary>
public enum TabAxis : byte
{
    X, // bar on top
    Y, // bar on the left
}

/// <summary>
///     Tabbed view: a button bar (UiBox) on one side and a content area showing the active tab's
///     container. Clicking a tab button switches the visible frame.
/// </summary>
public sealed class UiTabView : UiContainer
{
    private readonly UiBox _buttonBar = new(UiOrientation.Horizontal);
    private readonly UiContainer _contentFrame = new() { ClipChildren = true };
    private readonly List<(UiButton Button, UiContainer Frame)> _tabs = [];
    private int _activeIndex = -1;

    public UiTabView(Color backgroundColor)
    {
        BackgroundColor = backgroundColor;
        Add(_buttonBar);
        Add(_contentFrame);
    }

    /// <summary>Highlight color applied to the active tab's button texture.</summary>
    public Color ActiveTabColor { get; set; } = Color.MonoGameOrange;

    public int ActiveIndex
    {
        get => _activeIndex;
        set
        {
            _activeIndex = value;
            _contentFrame.Clear();
            if (value >= 0 && value < _tabs.Count)
                _contentFrame.Add(_tabs[value].Frame);
        }
    }

    /// <summary>Registers a tab. The button's Clicked event switches to this tab's frame.</summary>
    public void AddTab(UiButton button, UiContainer frame)
    {
        var index = _tabs.Count;
        button.Clicked += _ => ActiveIndex = index;
        _tabs.Add((button, frame));
        _buttonBar.Add(button);

        if (_activeIndex < 0)
            ActiveIndex = 0;
    }

    /// <summary>Positions the button bar and content area. Call once after adding tabs.</summary>
    public void Initialize(TabAxis axis, float barRatio)
    {
        if (axis == TabAxis.X)
        {
            _buttonBar.RelY = 0;
            _buttonBar.RelHeight = barRatio;
            _contentFrame.RelY = barRatio;
            _contentFrame.RelHeight = 1 - barRatio;
        }
        else
        {
            _buttonBar.RelX = 0;
            _buttonBar.RelWidth = barRatio;
            _contentFrame.RelX = barRatio;
            _contentFrame.RelWidth = 1 - barRatio;
        }
    }

    protected override void LayoutChildren()
    {
        // Button bar and content frame use their own RelX/Y/W/H within this container.
        _buttonBar.Arrange(Bounds, UiScale);
        _contentFrame.Arrange(Bounds, UiScale);
    }

    protected override void OnUpdate(UiInput input, double dt)
    {
        base.OnUpdate(input, dt);

        for (var i = 0; i < _tabs.Count; i++)
        {
            var (button, _) = _tabs[i];
            button.TextureIdleColor = i == _activeIndex ? ActiveTabColor : Color.White;
        }
    }
}
