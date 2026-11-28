// MonoKit - UiScrollArea.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;

namespace MonoKit.App.Ui;

/// <summary>
///     Scrollable container: children are arranged in their normal slots but shifted up by
///     <see cref="ScrollOffset" /> pixels. Mouse wheel while hovered scrolls the content.
///     Nested scroll areas consume the wheel innermost-first via <see cref="UiInput.WheelConsumed" />.
/// </summary>
public class UiScrollArea : UiContainer
{
    public UiScrollArea()
    {
        ClipChildren = true; // scrolling requires clipping content to the viewport
    }

    /// <summary>Pixels scrolled per mouse-wheel unit (wheel delta is ±120 per notch).</summary>
    public float ScrollSpeed { get; set; } = 0.1f;

    /// <summary>Current scroll offset in screen pixels; content moves up by this amount.</summary>
    public float ScrollOffset { get; private set; }

    protected override void LayoutChildren()
    {
        foreach (var child in Children)
        {
            child.LayoutOffset = new Point(0, -(int)ScrollOffset);
            child.Arrange(Bounds, UiScale);
        }
    }

    protected override void OnUpdate(UiInput input, double dt)
    {
        // Update children first so nested scroll areas get a chance to consume the wheel.
        base.OnUpdate(input, dt);

        if (input.WheelDelta == 0 || input.WheelConsumed || !Bounds.Contains(input.MousePosition))
            return;

        var maxOffset = MaxScrollOffset();
        if (maxOffset <= 0)
            return;

        ScrollOffset = Math.Clamp(ScrollOffset - input.WheelDelta * ScrollSpeed, 0, maxOffset);
        input.WheelConsumed = true;
    }

    private float MaxScrollOffset()
    {
        if (Bounds.Height <= 0)
            return 0;
        var maxBottom = 0f;
        foreach (var child in Children)
            // Child bounds include the current scroll shift; add it back for the unscrolled content extent.
            maxBottom = Math.Max(maxBottom, child.Bounds.Bottom - Bounds.Y + ScrollOffset);
        return Math.Max(0, maxBottom - Bounds.Height);
    }
}
