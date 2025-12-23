using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Sokoban.Architecture;

public class JsonStatsRepository : IStatsRepository
{
    private readonly string filePath;
    private readonly object sync = new();

    public JsonStatsRepository(string filePath)
    {
        this.filePath = filePath;
    }

    public IReadOnlyList<StatsEntry> LoadAll()
    {
        lock (sync)
        {
            if (!File.Exists(filePath))
                return new List<StatsEntry>();

            var json = File.ReadAllText(filePath);
            var items = JsonSerializer.Deserialize<List<StatsEntry>>(json);

            return items ?? new List<StatsEntry>();
        }
    }

    public void Add(StatsEntry entry)
    {
        lock (sync)
        {
            var list = LoadAll().ToList();
            list.Add(entry);
            
            var dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            
            var json = JsonSerializer.Serialize(list, new JsonSerializerOptions{WriteIndented = true});
            File.WriteAllText(filePath, json);
        }
    }
    
    
}