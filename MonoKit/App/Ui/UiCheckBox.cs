// MonoKit - UiCheckBox.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using Microsoft.Xna.Framework.Graphics;

namespace MonoKit.App.Ui;

/// <summary>Toggle button that swaps its texture based on <see cref="State" />.</summary>
public sealed class UiCheckBox : UiButton
{
    private readonly Texture2D _falseTexture;
    private readonly Texture2D _trueTexture;
    private bool _state;

    public UiCheckBox(Texture2D trueTexture, Texture2D falseTexture)
        : base(trueTexture)
    {
        _trueTexture = trueTexture;
        _falseTexture = falseTexture;
        Clicked += _ => State = !State;
    }

    public bool State
    {
        get => _state;
        set
        {
            _state = value;
            Texture = value ? _trueTexture : _falseTexture;
        }
    }
}
