// MonoKit - UiBox.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using Microsoft.Xna.Framework;

namespace MonoKit.App.Ui;

/// <summary>Axis along which a <see cref="UiBox" /> distributes its children.</summary>
public enum UiOrientation : byte
{
    Horizontal,
    Vertical,
}

/// <summary>
///     Box container: divides its bounds along <see cref="Orientation" /> into cells weighted by
///     each child's <see cref="UiElement.LayoutWeight" /> (minus <see cref="Gap" />) and arranges
///     each child in its cell. Children can override their cell size via Width/Height or shrink
///     via AlignH/AlignV.
/// </summary>
public class UiBox : UiContainer
{
    public UiBox(UiOrientation orientation)
    {
        Orientation = orientation;
    }

    public UiOrientation Orientation { get; }

    /// <summary>Fraction of the box length reserved as gap between cells (0 = no gap).</summary>
    public float Gap { get; set; }

    protected override void LayoutChildren()
    {
        var count = Children.Count;
        if (count == 0)
            return;

        var totalWeight = 0f;
        foreach (var child in Children)
            totalWeight += child.LayoutWeight;
        if (totalWeight <= 0)
            totalWeight = count;

        var horizontal = Orientation == UiOrientation.Horizontal;
        var length = horizontal ? Bounds.Width : Bounds.Height;
        var gapTotal = length * Gap;
        var available = length - gapTotal;
        var start = horizontal ? Bounds.X : Bounds.Y;
        var gapPx = count > 1 ? gapTotal / (count - 1) : 0;

        foreach (var child in Children)
        {
            var cell = (int)(available * child.LayoutWeight / totalWeight);
            var slot = horizontal
                ? new Rectangle(start, Bounds.Y, cell, Bounds.Height)
                : new Rectangle(Bounds.X, start, Bounds.Width, cell);
            child.ArrangeInSlot(slot, UiScale);
            start += cell + (int)gapPx;
        }
    }
}
