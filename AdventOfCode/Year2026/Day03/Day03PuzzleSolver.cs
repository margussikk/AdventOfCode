using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GridSystem;

namespace AdventOfCode.Year2026.Day03;

[Puzzle(2026, 3, "Foggy Forest")]
public class Day03PuzzleSolver : IPuzzleSolver
{
    private HashSet<GridCoordinate> _treeCoordinates = [];

    public void ParseInput(string[] inputLines)
    {
        _treeCoordinates = [.. inputLines
            .SelectToGrid(c => c == '#')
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
            var rowDiff = pair.Second.Row - pair.First.Row;
            var columnDiff = pair.Second.Column - pair.First.Column;

            if (onlyGridAligned && rowDiff != 0 && columnDiff != 0)
            {
                continue;
            }

            var thirdCoordinate = new GridCoordinate(pair.First.Row + columnDiff, pair.First.Column - rowDiff);
            if (!_treeCoordinates.Contains(thirdCoordinate))
            {
                continue;
            }

            var fourthCoordinate = new GridCoordinate(pair.Second.Row + columnDiff, pair.Second.Column - rowDiff);
            if (!_treeCoordinates.Contains(fourthCoordinate))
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