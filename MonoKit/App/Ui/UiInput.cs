// MonoKit - UiInput.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoKit.App.Input;

namespace MonoKit.App.Ui;

/// <summary>
///     Per-frame input snapshot built by <see cref="UiScreen" /> from MonoGame's mouse/keyboard
///     and the host's <see cref="Input.InputHandler.TypedCharacters" />. Passed down the UI tree
///     so elements never poll global input state directly.
/// </summary>
public sealed class UiInput
{
    /// <summary>
    ///     The single element that captured this frame's left-button press. Only the topmost
    ///     element under the mouse gets <c>_pressStartedHere</c>; all others are blocked.
    /// </summary>
    internal UiElement? PressCapturedBy;

    /// <summary>Set by the innermost hovered scroll area that consumed this frame's wheel event.</summary>
    internal bool WheelConsumed;

    public Point MousePosition { get; init; }
    public ButtonState LeftButton { get; init; }

    /// <summary>True on the frame the left button transitions from released to pressed.</summary>
    public bool LeftPressed { get; init; }

    /// <summary>True on the frame the left button transitions from pressed to released.</summary>
    public bool LeftReleased { get; init; }

    public int WheelDelta { get; init; }
    public KeyboardState Keyboard { get; init; }
    public IReadOnlyList<char> TypedChars { get; init; } = [];

    public bool IsHovering(Rectangle bounds)
    {
        return bounds.Contains(MousePosition);
    }

    /// <summary>
    ///     Captures a UiInput from current MonoGame mouse/keyboard state plus the host's typed
    ///     characters. Button edges are not tracked (no previous state); sufficient for
    ///     non-interactive HUD elements.
    /// </summary>
    public static UiInput Capture(InputHandler inputHandler)
    {
        var mouse = Mouse.GetState();
        return new UiInput
        {
            MousePosition = mouse.Position,
            LeftButton = mouse.LeftButton,
            WheelDelta = 0,
            Keyboard = Microsoft.Xna.Framework.Input.Keyboard.GetState(),
            TypedChars = inputHandler.TypedCharacters,
        };
    }
}

/// <summary>
///     Stateful capturer used by <see cref="UiScreen" />: remembers the previous frame's button
///     and wheel state to derive the edge events (<see cref="UiInput.LeftPressed" />,
///     <see cref="UiInput.LeftReleased" />, <see cref="UiInput.WheelDelta" />).
/// </summary>
public sealed class UiInputTracker
{
    private ButtonState _prevLeftButton = ButtonState.Released;
    private int _prevWheel;

    public UiInput Capture(InputHandler inputHandler)
    {
        var mouse = Mouse.GetState();
        var input = new UiInput
        {
            MousePosition = mouse.Position,
            LeftButton = mouse.LeftButton,
            LeftPressed =
                mouse.LeftButton == ButtonState.Pressed && _prevLeftButton == ButtonState.Released,
            LeftReleased =
                mouse.LeftButton == ButtonState.Released && _prevLeftButton == ButtonState.Pressed,
            WheelDelta = mouse.ScrollWheelValue - _prevWheel,
            Keyboard = Keyboard.GetState(),
            TypedChars = inputHandler.TypedCharacters,
            PressCapturedBy = null,
            WheelConsumed = false,
        };
        _prevLeftButton = mouse.LeftButton;
        _prevWheel = mouse.ScrollWheelValue;
        return input;
    }
}
