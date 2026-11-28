// MonoKit - UiHBox.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

namespace MonoKit.App.Ui;

/// <summary>
///     Horizontal box: divides its bounds into cells weighted by each child's
///     <see cref="UiElement.LayoutWeight" /> (minus <see cref="UiBox.Gap" />) and arranges each
///     child in its cell.
/// </summary>
public class UiHBox() : UiBox(UiOrientation.Horizontal);
