namespace Sokoban.Architecture;
using System.Collections.Generic;

public interface IGameRules
{
    bool TryMove(Level level, ref Position player, HashSet<Position> boxes, Direction direction);
    bool IsWin(Level level, HashSet<Position> boxes);
}

public class SokobanRules : IGameRules
{
    public bool TryMove(Level level, ref Position player, HashSet<Position> boxes, Direction direction)
    {
        var delta = direction.Delta();
        var next = player + delta;

        var nextTile = level.GetTile(next);
        if (nextTile is Tile.Wall or Tile.Void) return false;

        if (boxes.Contains(next))
        {
            var beyond = next + delta;
            var beyondTile = level.GetTile(beyond);

            if (beyondTile is Tile.Wall or Tile.Void) return false;
            if (boxes.Contains(beyond)) return false;

            boxes.Remove(next);
            boxes.Add(beyond);
            
            player = next;
            return true;
        }

        player = next;
        return true;
    }

    public bool IsWin(Level level, HashSet<Position> boxes)
    {
        foreach (var b in boxes) 
            if (!level.Targets.Contains(b)) return false;
        return true;
    }
}