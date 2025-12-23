using System.Linq;
using Avalonia.Controls;
using Sokoban.Architecture;

namespace Sokoban.UI;

public partial class StatsView : UserControl
{
    private readonly MainWindow window;

    private sealed record Row(string Line);

    public StatsView(MainWindow window)
    {
        InitializeComponent();
        this.window = window;

        var rows = Game.Statistics
            .OrderByDescending(s => s.CompletedAtUtc)
            .Select(s => new Row(
                $"{s.PlayerName} | Level {s.LevelIndex + 1} | Moves: {s.Moves} | {s.CompletedAtUtc:yyyy-MM-dd HH:mm} UTC"))
            .ToList();

        List.ItemsSource = rows;

        BackButton.Click += (_, _) => window.ShowMenu();
    }
}