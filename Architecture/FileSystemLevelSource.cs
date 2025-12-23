using System;
using System.IO;
using System.Linq;

namespace Sokoban.Architecture;

public class FileSystemLevelSource : ILevelSource
{
    private readonly string[] levelFiles;
    private readonly ILevelParser parser;

    public FileSystemLevelSource(string levelsDirectory, ILevelParser parser)
    {
        this.parser = parser;
        if (!Directory.Exists(levelsDirectory))
            throw new DirectoryNotFoundException($"Directory {levelsDirectory} not found");
        
        levelFiles = Directory.GetFiles(levelsDirectory, "*.txt")
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        
        if (levelFiles.Length == 0)
            throw new FileNotFoundException("No level files (*.txt) found in " + levelsDirectory);
    }
    
    public int Count => levelFiles.Length;

    public Level Load(int index)
    {
        if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
        var lines = File.ReadAllLines(levelFiles[index]);
        return parser.Parse(lines);
    }
}