// MonoKit - UiScreen.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoKit.App.Input;
using MonoKit.App.Screens;

namespace MonoKit.App.Ui;

/// <summary>
///     Base class for screens with a retained-mode UI tree. Builds a <see cref="UiInput" /> snapshot
///     each frame from MonoGame mouse/keyboard + <see cref="InputHandler.TypedCharacters" />, then
///     updates and draws the <see cref="Root" /> container.
/// </summary>
public abstract class UiScreen(
    GameServiceContainer appServices,
    bool updateBelow = false,
    bool drawBelow = false
) : IScreen
{
    // Immediate mode so per-container scissor rectangles (clipping) apply per draw call.
    private static readonly RasterizerState ScissorRasterizerState = new()
    {
        ScissorTestEnable = true,
    };

    private readonly GraphicsDevice _graphicsDevice = appServices.GetService<GraphicsDevice>();
    private readonly UiInputTracker _inputTracker = new();

    /// <summary>Root of the screen's UI tree. Fill it in <see cref="Initialize" />.</summary>
    protected readonly UiContainer Root = new()
    {
        RelWidth = 1,
        RelHeight = 1,
    };

    public bool UpdateBelow => updateBelow;
    public bool DrawBelow => drawBelow;

    /// <summary>Called once on push; build the UI tree here.</summary>
    public abstract void Initialize();

    public virtual void Update(double elapsedMs, InputHandler inputHandler, float uiScale)
    {
        var input = _inputTracker.Capture(inputHandler);

        Root.Arrange(_graphicsDevice.Viewport.Bounds, uiScale);
        Root.Update(input, elapsedMs);
    }

    public virtual void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        graphicsDevice.ScissorRectangle = graphicsDevice.Viewport.Bounds;
        spriteBatch.Begin(SpriteSortMode.Immediate, rasterizerState: ScissorRasterizerState);
        Root.Draw(spriteBatch, graphicsDevice);
        spriteBatch.End();
    }

    public virtual void OnResolutionChanged(float uiScale)
    {
        Root.Arrange(_graphicsDevice.Viewport.Bounds, uiScale);
    }

    /// <summary>Arranges the root to the current viewport; call after building the tree in <see cref="Initialize" />.</summary>
    protected void Relayout(float uiScale)
    {
        Root.Arrange(_graphicsDevice.Viewport.Bounds, uiScale);
    }

    public virtual void Dispose()
    {
        Root.Dispose();
        GC.SuppressFinalize(this);
    }
}
