using System;
using System.Linq;
using Avalonia.Controls;
using Sokoban.Architecture;

namespace Sokoban.UI;

public partial class MainMenu : UserControl
{
    private readonly MainWindow window;

    public MainMenu(MainWindow window)
    {
        InitializeComponent();
        this.window = window;

        // список уровней
        LevelBox.ItemsSource = Enumerable.Range(1, Game.LevelCount).Select(i => $"Level {i}").ToList();
        LevelBox.SelectedIndex = 0;

        StartButton.Click += (_, _) =>
        {
            var name = NameBox.Text ?? "Player";
            var levelIndex = Math.Max(0, LevelBox.SelectedIndex);
            window.StartGame(name, levelIndex);
        };
        
        StatsButton.Click += (_, _) => window.ShowStats();


        ExitButton.Click += (_, _) =>
        {
            window.Close();
        };
    }
}