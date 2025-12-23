using System.Collections.Generic;

namespace Sokoban.Architecture;

public class Level
{
    public Level(Tile[,] tiles, Position playerStart, HashSet<Position> boxStarts, HashSet<Position> targets)
    {
        Tiles = tiles;
        PlayerStart = playerStart; // начальная позиция игрока
        BoxStarts = boxStarts; // начальны позиции коробок
        Targets = targets; // все клетки цели
    }
    
    public Tile[,] Tiles { get; }
    public int Width => Tiles.GetLength(0);
    public int Height => Tiles.GetLength(1);
    
    public Position PlayerStart { get; }
    public HashSet<Position> BoxStarts { get; }
    public HashSet<Position> Targets { get; }

    public Tile GetTile(Position p)
    {
        if (p.X < 0 || p.Y < 0 || p.X >= Width || p.Y >= Height) return Tile.Void;
        return Tiles[p.X, p.Y];
    }
}