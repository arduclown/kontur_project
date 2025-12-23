using System;
using System.IO;
using System.Collections.Generic;
using Avalonia.Input;

namespace Sokoban.Architecture;

public static class Game
{
    public static event Action? StateChanged;

    public static string PlayerName { get; private set; } = "Player";

    public static int MapWidth { get; private set; }
    public static int MapHeight { get; private set; }
    public static int Scores => Session.Moves;

    private static ILevelSource? levelSource;
    private static IGameRules? rules;
    private static GameSession? session;
    
    private static IStatsRepository? stats;
    private static IReadOnlyList<StatsEntry> statsCache = Array.Empty<StatsEntry>();

    public static IReadOnlyList<StatsEntry> Statistics => statsCache;


    public static GameSession Session =>
        session ?? throw new InvalidOperationException("Session not started. Call StartNewSession().");

    public static int LevelCount =>
        levelSource?.Count ?? 0;

    public static void Initialize()
    {
        if (levelSource is not null && rules is not null) return;

        var levelsDir = Path.Combine(AppContext.BaseDirectory, "Levels");
        var parser = new TextLevelParser();

        levelSource = new FileSystemLevelSource(levelsDir, parser);
        rules = new SokobanRules();
        
        var statsPath = Path.Combine(AppContext.BaseDirectory, "stats.json");
        stats = new JsonStatsRepository(statsPath);
        statsCache = stats.LoadAll();
    }

    public static void StartNewSession(string playerName, int levelIndex)
    {
        Initialize();

        PlayerName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim();
        session = new GameSession(levelSource!, rules!, levelIndex);

        UpdateMapSize();
        StateChanged?.Invoke();
    }

    public static void HandleKey(Key key)
    {
        if (session is null) return;
        
        var wasWon = session.IsWon;

        switch (key)
        {
            case Key.Up: session.Move(Direction.Up); break;
            case Key.Down: session.Move(Direction.Down); break;
            case Key.Left: session.Move(Direction.Left); break;
            case Key.Right: session.Move(Direction.Right); break;

            case Key.R: session.Restart(); break;
            case Key.N: session.NextLevel(); break;
            case Key.P: session.PrevLevel(); break;

            default: return;
        }

        UpdateMapSize();
        
        if (!wasWon && session.IsWon)
        {
            var entry = new StatsEntry(PlayerName, session.LevelIndex, session.Moves, DateTime.UtcNow);
            stats!.Add(entry);
            statsCache = stats.LoadAll();
        }
        
        StateChanged?.Invoke();
    }

    private static void UpdateMapSize()
    {
        MapWidth = session!.Level.Width;
        MapHeight = session!.Level.Height;
    }
}
