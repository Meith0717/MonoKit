// MainMenuScreen.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoKit.App;
using MonoKit.App.Screens;
using MonoKit.App.Ui;

namespace MonoKit.Demo.Screens;

/// <summary>Main menu: logo, buttons to all demo screens, menu music, FPS corner overlay.</summary>
public class MainMenuScreen(AppHost appHost, GameServiceContainer services) : UiScreen(services)
{
    public override void Initialize()
    {
        var font = appHost.ContentProvider.Get<SpriteFont>("default");
        var bg = appHost.ContentProvider.Get<Texture2D>("space_bg");
        var buttonTex = appHost.ContentProvider.Get<Texture2D>("ui_button");

        Root.BackgroundTexture = bg;

        Root.Add(
            new UiText(font, "MonoKit Demo")
            {
                RelX = 0.02f,
                RelY = 0.03f,
                AlignH = UiAlign.Start,
                AlignV = UiAlign.Start,
                Scale = 2,
                Color = Color.White,
            }
        );

        var menu = new UiVBox
        {
            RelX = 0.05f,
            RelY = 0.5f,
            RelWidth = 0.3f,
            RelHeight = 0.45f,
            AlignV = UiAlign.Center,
            Gap = 0.15f,
        };
        Root.Add(menu);

        menu.Add(MakeButton(appHost, font, buttonTex, "Play", OpenGameplay));
        menu.Add(MakeButton(appHost, font, buttonTex, "UI Playground", OpenPlayground));
        menu.Add(
            MakeButton(
                appHost,
                font,
                buttonTex,
                "Settings",
                () => appHost.ScreenManager.AddScreen(new SettingsScreen(appHost, services))
            )
        );
        menu.Add(MakeButton(appHost, font, buttonTex, "Quit", () => appHost.ScreenManager.Exit()));

        Root.Add(
            new UiText(font)
            {
                TextProvider = () => $"{appHost.FrameCounter.CurrentFramesPerSecond:F0} fps",
                RelX = 0.01f,
                RelY = 0.01f,
                AlignH = UiAlign.Start,
                AlignV = UiAlign.Start,
                Color = Color.LightGray,
            }
        );

        DemoAudio.PlaySong(appHost, "Sci-Fi 1");
    }

    private void OpenGameplay()
    {
        appHost.AudioService.Music.Stop();
        appHost.ScreenManager.AddScreen(new GameplayScreen(appHost, services));
    }

    private void OpenPlayground()
    {
        appHost.ScreenManager.AddScreen(new UiPlaygroundScreen(appHost, services));
    }

    /// <summary>Texture button with a centered label and click/hover sounds.</summary>
    internal static UiButton MakeButton(
        AppHost appHost,
        SpriteFont font,
        Texture2D texture,
        string label,
        Action onClick
    )
    {
        var button = new UiButton(texture, font, label)
        {
            LabelColor = Color.Black,
        };
        button.Clicked += _ =>
        {
            DemoAudio.PlayUi(appHost, "click");
            onClick();
        };
        button.Hovered += _ => DemoAudio.PlayUi(appHost, "hover");
        return button;
    }
}
