using System.Collections.Generic;

namespace Sokoban.Architecture;

public interface IStatsRepository
{
    IReadOnlyList<StatsEntry> LoadAll();
    void Add(StatsEntry entry);
}