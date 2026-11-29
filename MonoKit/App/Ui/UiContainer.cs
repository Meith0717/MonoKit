// MonoKit - UiContainer.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoKit.App.Rendering;

namespace MonoKit.App.Ui;

/// <summary>
///     Container element: owns a child list, cascades update/draw/arrange/dispose, draws an
///     optional background, and optionally clips children to its bounds.
///     Subclasses define child placement by overriding <see cref="LayoutChildren" />.
/// </summary>
public class UiContainer : UiElement
{
    private readonly List<UiElement> _children = [];
    private Texture2D? _backgroundTexture;

    public IReadOnlyList<UiElement> Children => _children;

    /// <summary>Background fill color; <see cref="Color.Transparent" /> draws no solid background.</summary>
    public Color BackgroundColor { get; set; } = Color.Transparent;

    /// <summary>Background texture stretched to bounds; drawn when set.</summary>
    public Texture2D? BackgroundTexture
    {
        get => _backgroundTexture;
        set => _backgroundTexture = value;
    }

    /// <summary>
    ///     When true, children are clipped to this container's bounds (GPU scissor + CPU cull).
    ///     Default false — enable on containers that need it, e.g. <see cref="UiScrollArea" />.
    /// </summary>
    public bool ClipChildren { get; set; }

    public virtual void Add(UiElement child)
    {
        child.Parent = this;
        _children.Add(child);
    }

    public virtual void Remove(UiElement child)
    {
        if (_children.Remove(child))
            child.Parent = null;
    }

    public virtual void Clear()
    {
        foreach (var child in _children)
            child.Parent = null;
        _children.Clear();
    }

    /// <summary>Assigns each child's slot within <see cref="UiElement.Bounds" />. Default: children fill the container freely.</summary>
    protected virtual void LayoutChildren()
    {
        foreach (var child in _children)
            child.Arrange(Bounds, UiScale);
    }

    protected override void OnArranged() => LayoutChildren();

    /// <summary>
    ///     Updates children in reverse order (topmost first) so the front-most element under the
    ///     mouse captures the press via <see cref="UiInput.PressCapturedBy" />. The base
    ///     <see cref="UiElement.Update" /> then processes this container's own input and logic.
    /// </summary>
    protected override void UpdateChildren(UiInput input, double dt)
    {
        _children.RemoveAll(c => c.IsDisposed);
        for (var i = _children.Count - 1; i >= 0; i--)
            _children[i].Update(input, dt);
    }

    protected override void OnDraw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        if (_backgroundTexture is not null)
            spriteBatch.Draw(_backgroundTexture, Bounds, BackgroundColor);
        else if (BackgroundColor != Color.Transparent)
            spriteBatch.FillRectangle(Bounds, BackgroundColor);

        if (!ClipChildren)
        {
            foreach (var child in _children)
                child.Draw(spriteBatch, graphicsDevice);
            return;
        }

        var prevScissor = graphicsDevice.ScissorRectangle;
        graphicsDevice.ScissorRectangle = Rectangle.Intersect(prevScissor, Bounds);
        foreach (var child in _children)
        {
            if (!child.Bounds.Intersects(Bounds))
                continue; // CPU cull
            child.Draw(spriteBatch, graphicsDevice);
        }
        graphicsDevice.ScissorRectangle = prevScissor;
    }

    public override void Dispose()
    {
        base.Dispose();
        foreach (var child in _children)
            child.Dispose();
    }
}
