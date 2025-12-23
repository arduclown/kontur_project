namespace Sokoban.Architecture;

public enum Direction
{
    Up, 
    Down, 
    Left, 
    Right
}

public static class DirectionExtensions
{
    public static Position Delta(this Direction d) => d switch
    {
        Direction.Up => new Position(0, -1),
        Direction.Down => new Position(0, 1),
        Direction.Left => new Position(-1, 0),
        Direction.Right => new Position(1, 0),
        _ => new Position(0, 0)
    };

}