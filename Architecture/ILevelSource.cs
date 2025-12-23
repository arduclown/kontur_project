namespace Sokoban.Architecture;

public interface ILevelSource
{
    int Count { get; }
    Level Load(int index);
}