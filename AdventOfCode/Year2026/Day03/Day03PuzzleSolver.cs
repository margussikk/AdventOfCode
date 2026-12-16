using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GridSystem;

namespace AdventOfCode.Year2026.Day03;

[Puzzle(2026, 3, "Foggy Forest")]
public class Day03PuzzleSolver : IPuzzleSolver
{
    private Grid<bool> _grid = new(0, 0);
    private IEnumerable<GridCoordinate> _treeCoordinates = [];

    public void ParseInput(string[] inputLines)
    {
        _grid = inputLines
            .SelectToGrid(c => c == '#');

        _treeCoordinates = [.. _grid
            .Where(cell => cell.Object)
            .Select(cell => cell.Coordinate)];
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var answer = GetAnswer(true);
        return new PuzzleAnswer(answer, 292);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var answer = GetAnswer(false);
        return new PuzzleAnswer(answer, 1021);
    }

    private int GetAnswer(bool onlyGridAligned)
    {
        var states = new HashSet<State>();

        foreach (var pair in _treeCoordinates.Pairs())
        {
            var vector = pair.Second - pair.First;

            if (onlyGridAligned &&  vector.DRow != 0 && vector.DColumn != 0)
            {
                continue;
            }

            var thirdCoordinate = new GridCoordinate(pair.First.Row + vector.DColumn, pair.First.Column - vector.DRow);
            if (!_grid.InBounds(thirdCoordinate) || !_grid[thirdCoordinate])
            {
                continue;
            }

            var fourthCoordinate = new GridCoordinate(pair.Second.Row + vector.DColumn, pair.Second.Column - vector.DRow);
            if (!_grid.InBounds(fourthCoordinate) || !_grid[fourthCoordinate])
            {
                continue;
            }

            states.Add(BuildState(pair.First, pair.Second, thirdCoordinate, fourthCoordinate));
        }

        return states.Count;
    }

    private static State BuildState(GridCoordinate first, GridCoordinate second, GridCoordinate third, GridCoordinate fourth)
    {
        var coordinates = new GridCoordinate[] { first, second, third, fourth }
            .OrderBy(c => c.Row)
            .ThenBy(c => c.Column)
            .ToArray();

        return new State(coordinates[0], coordinates[1], coordinates[2], coordinates[3]);
    }

    private record struct State(GridCoordinate First, GridCoordinate Second, GridCoordinate Third, GridCoordinate Fourth);
}