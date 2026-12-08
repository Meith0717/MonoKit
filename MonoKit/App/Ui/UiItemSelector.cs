// MonoKit - UiItemSelector.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using System.Collections.Generic;

namespace MonoKit.App.Ui;

/// <summary>
///     Base for controls that pick one value out of a list of items (dropdown, variable
///     selector). Owns the item list, the selected index, <see cref="Value" />/<see cref="Items" />
///     and the <see cref="ValueChanged" /> event. Subclasses render the current value by
///     implementing <see cref="RefreshLabel" />.
/// </summary>
public abstract class UiItemSelector<T> : UiContainer
{
    private List<T> _items;

    protected UiItemSelector(T[] items)
    {
        _items = [.. items];
    }

    public T Value
    {
        get
        {
            if (_items.Count == 0)
                throw new InvalidOperationException("Item list is empty.");
            return _items[SelectedIndex];
        }
        set
        {
            var i = _items.IndexOf(value);
            if (i < 0)
                throw new KeyNotFoundException($"{value} was not found.");
            SelectedIndex = i;
            RefreshLabel();
        }
    }

    public T[] Items
    {
        set
        {
            _items = [.. value];
            SelectedIndex = _items.Count == 0 ? 0 : Math.Clamp(SelectedIndex, 0, _items.Count - 1);
            OnItemsChanged();
            RefreshLabel();
        }
    }

    protected int SelectedIndex { get; private set; }

    protected IReadOnlyList<T> Options => _items;

    /// <summary>Fired when the user picks an item; not fired when <see cref="Value" /> is set programmatically.</summary>
    public event Action<T>? ValueChanged;

    /// <summary>Selects an item as if the user picked it: refreshes the label and fires <see cref="ValueChanged" />.</summary>
    protected void Select(int index)
    {
        SelectedIndex = index;
        RefreshLabel();
        ValueChanged?.Invoke(_items[SelectedIndex]);
    }

    /// <summary>Called when <see cref="Items" /> is replaced; override to rebuild item widgets.</summary>
    protected virtual void OnItemsChanged() { }

    /// <summary>Pushes the current value's text into the subclass's label/header widget.</summary>
    protected abstract void RefreshLabel();
}
