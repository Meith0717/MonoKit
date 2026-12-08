// MonoKit - UiTextEntry.cs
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

/// <summary>
///     Single-line text entry: click to focus, cursor navigation, password masking.
///     Characters arrive from <see cref="UiInput.TypedChars" /> (OS text-input event).
/// </summary>
public sealed class UiTextEntry : UiElement
{
    private readonly SpriteFont _font;
    private int _cursorPosition;
    private KeyboardState _prevKeyboard;
    private string _text = string.Empty;

    public UiTextEntry(SpriteFont font)
    {
        _font = font;
    }

    public string Text
    {
        get => _text;
        set
        {
            _text = value ?? string.Empty;
            _cursorPosition = MathHelper.Clamp(_cursorPosition, 0, _text.Length);
        }
    }

    public string Placeholder { get; set; } = string.Empty;
    public float Scale { get; set; } = 1f;
    public Color TextColor { get; set; } = Color.White;
    public Color PlaceholderColor { get; set; } = Color.DimGray;
    public Color BgColor { get; set; } = new(40, 40, 40, 200);
    public Color FocusedBgColor { get; set; } = new(60, 60, 60, 220);
    public Color CursorColor { get; set; } = Color.White;
    public int Padding { get; set; } = 5;

    /// <summary>Padding in screen pixels, scaled by the current UI scale.</summary>
    private int ScaledPadding => (int)(Padding * UiScale);

    public bool IsPassword { get; set; }
    public char PasswordChar { get; set; } = '*';

    public bool IsFocused { get; private set; }

    protected internal override bool WantsInput => true;

    public event Action<string>? TextChanged;

    protected internal override void Measure()
    {
        var display = PasswordAware(_text.Length > 0 ? _text : Placeholder);
        var dim = _font.MeasureString(display);
        DesiredSize = new Vector2(
            dim.X * Scale + ScaledPadding * 2,
            MathHelper.Max(dim.Y, _font.LineSpacing) * Scale + ScaledPadding * 2
        );
    }

    protected override void OnUpdate(UiInput input, double dt)
    {
        // Click to focus/unfocus; clicking inside moves the cursor.
        if (input.LeftPressed)
        {
            IsFocused = Bounds.Contains(input.MousePosition);
            if (IsFocused)
                _cursorPosition = CursorIndexFromX(
                    input.MousePosition.X - Bounds.X - ScaledPadding
                );
        }

        if (IsFocused)
            HandleKeys(input);

        _prevKeyboard = input.Keyboard;
    }

    private void HandleKeys(UiInput input)
    {
        bool Edge(Keys key)
        {
            return input.Keyboard.IsKeyDown(key) && !_prevKeyboard.IsKeyDown(key);
        }

        if (Edge(Keys.Enter) || Edge(Keys.Escape))
        {
            IsFocused = false;
            return;
        }

        if (Edge(Keys.Back) && _cursorPosition > 0)
        {
            _text = _text.Remove(_cursorPosition - 1, 1);
            _cursorPosition--;
            TextChanged?.Invoke(_text);
        }

        if (Edge(Keys.Delete) && _cursorPosition < _text.Length)
        {
            _text = _text.Remove(_cursorPosition, 1);
            TextChanged?.Invoke(_text);
        }

        if (Edge(Keys.Left))
            _cursorPosition = Math.Max(0, _cursorPosition - 1);
        if (Edge(Keys.Right))
            _cursorPosition = Math.Min(_text.Length, _cursorPosition + 1);
        if (Edge(Keys.Home))
            _cursorPosition = 0;
        if (Edge(Keys.End))
            _cursorPosition = _text.Length;

        foreach (var c in input.TypedChars)
        {
            if (char.IsControl(c))
                continue; // OS text-input also fires for backspace ('\b'), tab, etc.
            _text = _text.Insert(_cursorPosition, c.ToString());
            _cursorPosition++;
            TextChanged?.Invoke(_text);
        }
    }

    protected override void OnDraw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        spriteBatch.FillRectangle(Bounds, IsFocused ? FocusedBgColor : BgColor);

        var hasText = _text.Length > 0;
        var display = hasText ? PasswordAware(_text) : Placeholder;
        var pos = Bounds.Location.ToVector2() + new Vector2(ScaledPadding, ScaledPadding);

        if (!string.IsNullOrEmpty(display))
            spriteBatch.DrawString(
                _font,
                display,
                pos,
                hasText ? TextColor : PlaceholderColor,
                0,
                Vector2.Zero,
                UiScale * Scale,
                SpriteEffects.None,
                1
            );

        if (!IsFocused)
            return;

        var cursorX = pos.X + MeasureText(display.Substring(0, _cursorPosition)).X;
        var cursorH = MeasureText("A").Y;
        spriteBatch.DrawLine(
            new Vector2(cursorX, pos.Y),
            new Vector2(cursorX, pos.Y + cursorH),
            CursorColor,
            2f
        );
    }

    private string PasswordAware(string text)
    {
        return IsPassword ? new string(PasswordChar, text.Length) : text;
    }

    /// <summary>Text size in screen pixels, including UI and entry scale.</summary>
    private Vector2 MeasureText(string text)
    {
        return _font.MeasureString(text) * (UiScale * Scale);
    }

    private int CursorIndexFromX(float x)
    {
        if (_text.Length == 0)
            return 0;
        var display = PasswordAware(_text);
        for (var i = 0; i <= display.Length; i++)
        {
            var w = MeasureText(display.Substring(0, i)).X;
            if (w > x)
                return MathHelper.Clamp(i - 1, 0, _text.Length);
        }

        return _text.Length;
    }
}
