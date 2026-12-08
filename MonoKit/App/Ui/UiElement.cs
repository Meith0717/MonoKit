// MonoKit - UiElement.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoKit.App.Rendering;

namespace MonoKit.App.Ui;

/// <summary>Horizontal/vertical alignment of an element within its assigned area.</summary>
public enum UiAlign
{
    Start,
    Center,
    End,
    Stretch,
}

/// <summary>
///     Base class for every UI element. Owns bounds, input hit-testing with event dispatch,
///     optional drag-and-drop, and the update/draw lifecycle.
///     <para>
///         Layout is immediate-mode: a parent container assigns a rectangle and the element
///         positions itself within it using <see cref="Align" />, <see cref="Width" />/<see cref="Height" />
///         or its <see cref="DesiredSize" />.
///     </para>
/// </summary>
public abstract class UiElement : IDisposable
{
    /// <summary>
    ///     When true, every element draws its <see cref="Bounds" /> outline during
    ///     <see cref="Draw" />. Toggle at runtime (e.g. F1 key) or leave on in DEBUG builds.
    /// </summary>
    public static bool ShowDebugBounds =
#if DEBUG
        true;
#else
        false;
#endif

    /// <summary>
    ///     Pixel offset applied during <see cref="Arrange" /> (used by scroll areas to shift children).
    ///     Consumed (reset to zero) after each arrange.
    /// </summary>
    internal Point LayoutOffset;

    private bool _dragging;
    private Point _lastMousePos;
    private bool _pressStartedHere;

    // ---- Positioning (relative to parent, 0..1) ----
    public float RelX { get; set; }
    public float RelY { get; set; }

    // ---- Positioning (absolute, unscaled pixels) ----
    public float? X { get; set; }
    public float? Y { get; set; }

    // ---- Sizing ----
    public int? Width { get; set; }
    public int? Height { get; set; }
    public float RelWidth { get; set; } = 1f;
    public float RelHeight { get; set; } = 1f;

    /// <summary>
    ///     Horizontal alignment. Null (default) = Stretch in free positioning, Center in a layout slot.
    ///     Set explicitly to Start/Center/End/Stretch to override the context default.
    /// </summary>
    public UiAlign? AlignH { get; set; }

    /// <summary>Vertical alignment. Null (default) = Stretch in free positioning, Center in a layout slot.</summary>
    public UiAlign? AlignV { get; set; }

    /// <summary>
    ///     Relative weight used by box containers (UiBox) to distribute space.
    ///     Default 1 = equal share. Set 0.3 for a narrow label next to a control with weight 1.
    /// </summary>
    public float LayoutWeight { get; set; } = 1f;

    // ---- State ----
    public bool Visible { get; set; } = true;
    public bool Enabled { get; set; } = true;

    /// <summary>Parent container; set by <see cref="UiContainer.Add" />.</summary>
    public UiContainer? Parent { get; internal set; }

    // ---- Drag and drop ----
    /// <summary>
    ///     When true, pressing inside <see cref="DragHandle" /> (or the whole element) and moving the mouse drags this
    ///     element.
    /// </summary>
    public bool Draggable { get; set; }

    /// <summary>Sub-rectangle of <see cref="Bounds" /> that initiates dragging; null = whole element.</summary>
    public Rectangle? DragHandle { get; set; }

    // ---- Computed ----
    public Rectangle Bounds { get; private set; }

    /// <summary>Content-derived size, set by <see cref="Measure" />. Used when Width/Height are null.</summary>
    public Vector2 DesiredSize { get; protected set; }

    protected float UiScale { get; private set; } = 1f;

    // ---- Input state (per-frame) ----
    public bool IsHovered { get; private set; }
    public bool IsPressed { get; private set; }
    public bool IsHeld { get; private set; }
    public bool IsClicked { get; private set; }

    /// <summary>
    ///     When true, this element competes for press capture (<see cref="UiInput.PressCapturedBy" />).
    ///     Defaults to <see cref="Draggable" /> — a draggable element must capture the press to drag.
    ///     Interactive widgets (buttons, sliders, text entries) override to true.
    /// </summary>
    protected internal virtual bool WantsInput => Draggable;

    // ================================================================
    //  Disposal
    // ================================================================

    public bool IsDisposed { get; private set; }

    public virtual void Dispose()
    {
        IsDisposed = true;
        GC.SuppressFinalize(this);
    }

    // ---- Events ----
    public event Action<UiElement>? Clicked;
    public event Action<UiElement>? Hovered;
    public event Action<UiElement>? Pressed;
    public event Action<UiElement>? Released;

    /// <summary>Fired while dragging; argument is the mouse delta in screen pixels.</summary>
    public event Action<UiElement, Point>? Dragged;

    // ================================================================
    //  Lifecycle
    // ================================================================

    /// <summary>
    ///     Updates children (containers only, reverse z-order so the topmost element under the
    ///     mouse wins press capture), hit-tests and dispatches input events, handles dragging,
    ///     then calls <see cref="OnUpdate" />. Skipped entirely when <see cref="Visible" /> is false.
    /// </summary>
    public virtual void Update(UiInput input, double dt)
    {
        if (!Visible || IsDisposed)
            return;

        UpdateChildren(input, dt);
        ProcessInput(input);
        OnUpdate(input, dt);
    }

    /// <summary>Container hook: update children before own input so a child on top wins press capture.</summary>
    protected virtual void UpdateChildren(UiInput input, double dt) { }

    /// <summary>Draws the element. Skipped when <see cref="Visible" /> is false.</summary>
    public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        if (!Visible || IsDisposed)
            return;
        OnDraw(spriteBatch, graphicsDevice);
        if (ShowDebugBounds)
            spriteBatch.DrawRectangle(Bounds, IsHovered ? Color.Red : Color.MonoGameOrange);
    }

    /// <summary>Override for per-frame logic (animations, live text, value tracking).</summary>
    protected virtual void OnUpdate(UiInput input, double dt) { }

    /// <summary>Override to render the element's content.</summary>
    protected abstract void OnDraw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice);

    /// <summary>Override to compute <see cref="DesiredSize" /> from content (text, texture).</summary>
    protected internal virtual void Measure() { }

    // ================================================================
    //  Layout
    // ================================================================

    /// <summary>
    ///     Public layout entry point for ad-hoc use (e.g. HUD elements outside a UiScreen tree).
    ///     Inside a container tree, the parent calls this automatically.
    /// </summary>
    public void Layout(Rectangle parentBounds, float uiScale)
    {
        Arrange(parentBounds, uiScale);
    }

    /// <summary>
    ///     Computes <see cref="Bounds" /> within the given parent rectangle using this element's
    ///     position/size/alignment settings. Called by the parent container (or root) each frame.
    /// </summary>
    internal void Arrange(Rectangle parentBounds, float uiScale)
    {
        var posX = X.HasValue ? X.Value * uiScale : parentBounds.Width * RelX;
        var posY = Y.HasValue ? Y.Value * uiScale : parentBounds.Height * RelY;
        ArrangeCore(
            parentBounds,
            posX,
            posY,
            parentBounds.Width * RelWidth,
            parentBounds.Height * RelHeight,
            UiAlign.Stretch,
            UiAlign.Stretch,
            true,
            false,
            uiScale
        );
    }

    /// <summary>
    ///     Computes <see cref="Bounds" /> within an explicit slot rectangle assigned by a layout
    ///     container (e.g. a cell in a VBox). Position settings are ignored; only size and alignment apply.
    /// </summary>
    internal void ArrangeInSlot(Rectangle slot, float uiScale)
    {
        ArrangeCore(
            slot,
            0,
            0,
            slot.Width,
            slot.Height,
            UiAlign.Center,
            UiAlign.Center,
            false,
            true,
            uiScale
        );
    }

    /// <summary>
    ///     Shared arrange core. In free positioning, a Stretch axis uses the Rel/absolute
    ///     position and content size still wins over the Rel fallback; in a slot, null alignment
    ///     defaults to Center and explicit Stretch fills the whole cell.
    /// </summary>
    private void ArrangeCore(
        Rectangle area,
        float posX,
        float posY,
        float fallbackW,
        float fallbackH,
        UiAlign defaultH,
        UiAlign defaultV,
        bool freePosition,
        bool stretchFillsArea,
        float uiScale
    )
    {
        UiScale = uiScale;
        Measure();

        var effH = AlignH ?? defaultH;
        var effV = AlignV ?? defaultV;

        var sizeW =
            stretchFillsArea && effH == UiAlign.Stretch && !Width.HasValue
                ? (int)fallbackW
                : ResolveSize(Width, DesiredSize.X, fallbackW, uiScale);
        var sizeH =
            stretchFillsArea && effV == UiAlign.Stretch && !Height.HasValue
                ? (int)fallbackH
                : ResolveSize(Height, DesiredSize.Y, fallbackH, uiScale);

        var x =
            freePosition && effH == UiAlign.Stretch
                ? area.X + (int)posX + LayoutOffset.X
                : area.X + AlignOffset(area.Width, sizeW, effH) + LayoutOffset.X;
        var y =
            freePosition && effV == UiAlign.Stretch
                ? area.Y + (int)posY + LayoutOffset.Y
                : area.Y + AlignOffset(area.Height, sizeH, effV) + LayoutOffset.Y;

        Bounds = new Rectangle(x, y, sizeW, sizeH);
        LayoutOffset = Point.Zero;
        OnArranged();
    }

    /// <summary>Called after <see cref="Bounds" /> is set. Containers override to layout children.</summary>
    protected virtual void OnArranged() { }

    private static int ResolveSize(int? explicitSize, float desired, float fallback, float scale)
    {
        if (explicitSize.HasValue)
            return (int)(explicitSize.Value * scale);
        if (desired > 0)
            return (int)(desired * scale);
        return (int)fallback;
    }

    private static int AlignOffset(int areaSize, int elementSize, UiAlign align)
    {
        return align switch
        {
            UiAlign.Start => 0,
            UiAlign.Center => (areaSize - elementSize) / 2,
            UiAlign.End => areaSize - elementSize,
            UiAlign.Stretch => 0,
            _ => 0,
        };
    }

    // ================================================================
    //  Input
    // ================================================================

    protected internal void ProcessInput(UiInput input)
    {
        var hovered = Enabled && Bounds.Contains(input.MousePosition);
        var wasHovered = IsHovered;
        IsHovered = hovered;

        if (hovered && !wasHovered)
            Hovered?.Invoke(this);

        // Press capture: only the first (topmost in z-order) hovered, input-wanting element wins.
        if (input.LeftPressed)
        {
            _pressStartedHere = hovered && WantsInput && input.PressCapturedBy is null;
            if (_pressStartedHere)
                input.PressCapturedBy = this;
        }

        IsPressed = input.LeftPressed && _pressStartedHere;
        IsHeld = input.LeftButton == ButtonState.Pressed && _pressStartedHere;
        IsClicked = input.LeftReleased && _pressStartedHere && hovered;

        if (IsPressed)
            Pressed?.Invoke(this);
        if (input.LeftReleased && _pressStartedHere)
        {
            Released?.Invoke(this);
            if (IsClicked)
                Clicked?.Invoke(this);
        }

        if (input.LeftReleased)
        {
            _pressStartedHere = false;
            _dragging = false;
        }

        // Drag and drop: latch on press-start inside the handle, release on button-up.
        // The mouse may leave the handle mid-drag — that's fine, the drag continues.
        if (Draggable && input.LeftPressed && _pressStartedHere)
        {
            var handle = DragHandle.HasValue
                ? new Rectangle(
                    Bounds.X + (int)(DragHandle.Value.X * UiScale),
                    Bounds.Y + (int)(DragHandle.Value.Y * UiScale),
                    (int)(DragHandle.Value.Width * UiScale),
                    (int)(DragHandle.Value.Height * UiScale)
                )
                : Bounds;
            if (handle.Contains(input.MousePosition))
                _dragging = true;
        }

        if (_dragging && input.LeftButton == ButtonState.Pressed)
        {
            var delta = input.MousePosition - _lastMousePos;
            if (delta != Point.Zero)
            {
                // Convert to absolute positioning on first drag; Stretch makes Arrange honor X/Y.
                X ??= (Bounds.X - (Parent?.Bounds.X ?? 0)) / UiScale;
                Y ??= (Bounds.Y - (Parent?.Bounds.Y ?? 0)) / UiScale;
                AlignH = UiAlign.Stretch;
                AlignV = UiAlign.Stretch;
                X += delta.X / UiScale;
                Y += delta.Y / UiScale;
                Dragged?.Invoke(this, delta);
            }
        }

        _lastMousePos = input.MousePosition;
    }
}
