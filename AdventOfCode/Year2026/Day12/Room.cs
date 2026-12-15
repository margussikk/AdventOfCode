using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GridSystem;

namespace AdventOfCode.Year2026.Day12;

internal class Room
{
    public string Name { get; private set; } = string.Empty;
    public Grid<char> RecursiveGrid { get; private set; } = new(0, 0);
    public Grid<bool> MundaneGrid { get; private set; } = new(0, 0);
    public List<Dictionary<GridDirection, long>> DirectionSteps { get; set; } = [];

    public static Room Parse(string[][] chunks)
    {
        var roomName = chunks[0][0]
            .Replace("Room", string.Empty)
            .Replace("\"", string.Empty)
            .Replace(":", string.Empty)
            .Trim();

        return new Room
        {
            Name = roomName,
            RecursiveGrid = chunks[1].SelectToGrid(c => c),
            MundaneGrid = chunks[2].SelectToGrid(c => c == '#')
        };
    }
}
