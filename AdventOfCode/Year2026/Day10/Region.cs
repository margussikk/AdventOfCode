using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GridSystem;

namespace AdventOfCode.Year2026.Day10;

internal class Region
{
    public List<GridCoordinate> RobotCoordinates { get; private set; } = [];

    public Grid<Tile> Grid { get; private set; } = new Grid<Tile>(0, 0);

    public static Region Parse(string[] lines)
    {
        var robotCoordinates = new List<GridCoordinate>();

        var grid = lines.SelectToGrid((character, coordinate) =>
        {
            switch (character)
            {
                case '.':
                    return Tile.Path;
                case '#':
                    return Tile.Crystal;
                case '@':
                    robotCoordinates.Add(coordinate);
                    return Tile.Path; // Robot moves and isn't a part of the grid
                case 'S':
                    return Tile.Shelter;
                default:
                    throw new InvalidOperationException($"Invalid character: {character}");
            }
        });

        return new Region
        {
            RobotCoordinates = robotCoordinates,
            Grid = grid
        };
    }
}
