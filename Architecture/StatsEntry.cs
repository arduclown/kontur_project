using System;

namespace Sokoban.Architecture;

public record StatsEntry(
    string PlayerName,
    int LevelIndex,
    int Moves,
    DateTime CompletedAtUtc
    );