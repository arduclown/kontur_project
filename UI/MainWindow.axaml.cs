using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Sokoban.Architecture;

namespace Sokoban.UI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        ShowMenu();

        Opened += (_, _) => Focus();

        KeyDown += (_, e) =>
        {
            // если мы в игре — Esc возвращает в меню
            if (Root.Content is Frame)
            {
                if (e.Key == Key.Escape)
                {
                    ShowMenu();
                    e.Handled = true;
                    return;
                }

                Game.HandleKey(e.Key);
                e.Handled = true;
            }
        };

        Game.StateChanged += UpdateGameWindowSize;
    }

    public void StartGame(string playerName, int levelIndex)
    {
        Game.StartNewSession(playerName, levelIndex);

        Root.Content = new Frame();
        UpdateGameWindowSize();
        Focus();
    }

    public void ShowMenu()
    {
        Root.Content = new MainMenu(this);
        ClientSize = new Size(520, 320);
    }

    private void UpdateGameWindowSize()
    {
        if (Root.Content is not Frame) return;

        ClientSize = new Size(
            Game.MapWidth * GameState.ElementSize,
            (Game.MapHeight + 1) * GameState.ElementSize);
    }
    
    public void ShowStats()
    {
        Root.Content = new StatsView(this);
        ClientSize = new Size(720, 420);
    }

}