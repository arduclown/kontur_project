using System.Collections.Generic;

namespace Sokoban.Architecture;

public class GameSession
{
    private readonly ILevelSource source;
    private readonly IGameRules rules;
    
    public GameSession(ILevelSource source, IGameRules rules, int initialLevelIndex = 0)
    {
        this.source = source;
        this.rules = rules;
        LoadLevel(initialLevelIndex);
    }

    public int LevelIndex { get; private set; }
    public Level Level { get; private set; } = null!;
    
    public Position Player { get; private set; }
    public HashSet<Position> Boxes { get; private set; } = new();
    
    public int Moves { get; private set; }
    public bool IsWon { get; private set; }

    public int LevelCount => source.Count;
    public void LoadLevel(int index)
    {
        LevelIndex = index;
        Level = source.Load(index);

        Player = Level.PlayerStart;
        Boxes = new HashSet<Position>(Level.BoxStarts);
        Moves = 0;
        
        IsWon = rules.IsWin(Level, Boxes);
    }
    
    public void Restart() => LoadLevel(LevelIndex);

    public void NextLevel()
    {
        if (LevelIndex + 1 < LevelCount)
            LoadLevel(LevelIndex + 1);
    }

    public void PrevLevel()
    {
        if (LevelIndex - 1 > 0)
            LoadLevel(LevelIndex - 1);
    }

    public void Move(Direction direction)
    {
        if (IsWon) return;
        
        var player = Player;
        var moved = rules.TryMove(Level, ref player, Boxes, direction);
        if (!moved) return;
        
        Player = player;
        Moves++;
        
        IsWon = rules.IsWin(Level, Boxes);
    }
}