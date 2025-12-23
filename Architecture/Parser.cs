using System;
using System.Linq;
using System.Collections.Generic;

namespace Sokoban.Architecture;

public interface ILevelParser
{
    Level Parse(string[] lines);
}

public class TextLevelParser : ILevelParser
{
    public Level Parse(string[] lines)
    {
        if (lines.Length == 0) throw new ArgumentException("Empty level");
        
        var height = lines.Length;
        var width = lines.Max(l => l.Length);
        
        var tiles = new Tile[width, height];
        var boxes = new HashSet<Position>();
        var targets = new HashSet<Position>();

        Position? player = null;

        for (var y = 0; y < height; y++)
        {
            var line = lines[y];
            for (var x = 0; x < width; x++)
            {
                var c = x < line.Length ? line[x] : ' ';
                var p = new Position(x, y);

                switch (c)
                {
                    case '#':
                        tiles[x, y] = Tile.Wall;
                        break;
                    
                    case '.':
                        tiles[x, y] = Tile.Target;
                        targets.Add(p);
                        break;
                    
                    case '$':
                        tiles[x, y] = Tile.Floor;
                        boxes.Add(p);
                        break;
                    
                    case '@':
                        tiles[x, y] = Tile.Floor;
                        player = p;
                        break;
                    
                    case '*': // коробка на цели
                        tiles[x, y] = Tile.Target;
                        targets.Add(p);
                        boxes.Add(p);
                        break;
                    
                    case '+': // игрок на цели
                        tiles[x, y] = Tile.Target;
                        targets.Add(p);
                        player = p;
                        break;
                    
                    case ' ':
                        tiles[x, y] = Tile.Floor;
                        break;
                    
                    default:
                        tiles[x, y] = Tile.Void;
                        break;
                }
            }
        }
        if (player is null) throw new ArgumentException("Player not found");
        
        return new Level(tiles, player.Value, boxes, targets);
    }
    
}