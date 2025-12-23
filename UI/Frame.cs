using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using Sokoban.Architecture;

namespace Sokoban.UI;

public class Frame : UserControl
{
    private readonly Dictionary<string, Bitmap> bitmaps = new();

    public Frame()
    {
        // Загружаем картинки из папки рядом с exe
        var imagesDir = Path.Combine(AppContext.BaseDirectory, "Images");
        var imagesDirectory = new DirectoryInfo(imagesDir);

        if (imagesDirectory.Exists)
        {
            foreach (var e in imagesDirectory.GetFiles("*.png"))
                bitmaps[e.Name] = new Bitmap(e.FullName);
        }

        // Перерисовываться после каждого изменения состояния игры
        Game.StateChanged += OnStateChanged;
    }

    private void OnStateChanged()
    {
        Dispatcher.UIThread.Post(InvalidateVisual);
    }

    public override void Render(DrawingContext e)
    {
        base.Render(e);

        // Если сессия ещё не стартовала (мы в меню), просто рисуем фон/подсказку
        if (!TryGetSession(out var session))
        {
            e.FillRectangle(Brushes.Black, new Rect(0, 0, Bounds.Width, Bounds.Height));
            DrawHud(e, "Меню: выберите имя и уровень, нажмите Играть");
            return;
        }

        var level = session.Level;
        var shift = new Vector(0, GameState.ElementSize);
        
        e.FillRectangle(
            Brushes.Black,
            new Rect(0, 0,
                GameState.ElementSize * Game.MapWidth,
                GameState.ElementSize * (Game.MapHeight + 1)));

        // Поле
        for (int y = 0; y < level.Height; y++)
        for (int x = 0; x < level.Width; x++)
        {
            var pos = new Position(x, y);
            var tile = level.GetTile(pos);
            var topLeft = new Point(x * GameState.ElementSize, y * GameState.ElementSize) + shift;

            DrawTile(e, tile, topLeft);

            var isTarget = tile == Tile.Target;

            // Ящик
            if (session.Boxes.Contains(pos))
                DrawImage(e, isTarget ? "box_target.png" : "box.png", topLeft);

            // Игрок
            if (session.Player.Equals(pos))
                DrawImage(e, isTarget ? "player_target.png" : "player.png", topLeft);
        }

        // HUD
        var hud = $"{Game.PlayerName} | Level: {session.LevelIndex + 1}/{session.LevelCount}  Moves: {session.Moves}" +
                  (session.IsWon ? "  ✅ WIN (N-next, R-restart, Esc-menu)" : "  (R-restart, N-next, P-prev, Esc-menu)");
        DrawHud(e, hud);
    }

    private static bool TryGetSession(out GameSession session)
    {
        try
        {
            session = Game.Session;
            return true;
        }
        catch
        {
            session = null!;
            return false;
        }
    }

    private void DrawTile(DrawingContext e, Tile tile, Point topLeft)
    {
        switch (tile)
        {
            case Tile.Void:
                return;

            case Tile.Wall:
                DrawImage(e, "wall.png", topLeft);
                return;

            case Tile.Target:
                if (bitmaps.ContainsKey("floor.png"))
                    DrawImage(e, "floor.png", topLeft);
                DrawImage(e, "target.png", topLeft);
                return;

            case Tile.Floor:
            default:
                if (bitmaps.ContainsKey("floor.png"))
                    DrawImage(e, "floor.png", topLeft);
                else
                    e.FillRectangle(
                        Brushes.DimGray,
                        new Rect(topLeft, new Size(GameState.ElementSize, GameState.ElementSize)));
                return;
        }
    }

    private void DrawImage(DrawingContext e, string fileName, Point topLeft)
    {
        if (!bitmaps.TryGetValue(fileName, out var bmp))
            return;

        e.DrawImage(bmp, new Rect(topLeft, new Size(GameState.ElementSize, GameState.ElementSize)));
    }

    private void DrawHud(DrawingContext e, string text)
    {
        var maxWidth = Math.Max(0, Bounds.Width - 12); 

        var textLayout = new TextLayout(
            text,
            typeface: Typeface.Default,
            fontSize: 18,
            foreground: Brushes.Lime,
            textAlignment: TextAlignment.Left,
            textWrapping: TextWrapping.Wrap,   
            maxWidth: maxWidth                 
        );

        textLayout.Draw(e, new Point(6, 6));
    }


    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Game.StateChanged -= OnStateChanged; 
    }
}
