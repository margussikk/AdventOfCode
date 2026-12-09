using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GridSystem;

namespace AdventOfCode.Year2026.Day09;

[Puzzle(2026, 9, "Peaceful Parlor")]
public class Day09PuzzleSolver : IPuzzleSolver
{
    private Grid<GridDirection> _grid = new(0, 0);
    private static readonly HashSet<GridDirection> _connectionTiles = [
        GridDirection.UpAndDown,
        GridDirection.LeftAndRight,
        GridDirection.DownAndRight,
        GridDirection.DownAndLeft,
        GridDirection.UpAndRight,
        GridDirection.UpAndLeft,
    ];

    public void ParseInput(string[] inputLines)
    {
        _grid = inputLines.SelectToGrid(character => character switch
        {
            '#' => GridDirection.None,
            '.' => GridDirection.AllSides,
            '|' => GridDirection.UpAndDown,
            '-' => GridDirection.LeftAndRight,
            'F' => GridDirection.DownAndRight,
            '7' => GridDirection.DownAndLeft,
            'L' => GridDirection.UpAndRight,
            'J' => GridDirection.UpAndLeft,
            _ => throw new InvalidOperationException($"Invalid character: {character}")
        });
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var grid = _grid.Clone();

        bool found;

        do
        {
            found = false;

            foreach (var cell in grid)
            {
                if (cell.Object != GridDirection.AllSides)
                {
                    continue;
                }

                for (var round = 0; round < 2; round++)
                {
                    Func<GridCell<GridDirection>, bool> predicate = round == 0
                        ? OnlyConnectionTiles
                        : AllPossibleTiles;

                    var possibility = GridDirection.None;

                    foreach (var neighbor in grid.SideNeighbors(cell.Coordinate).Where(predicate))
                    {
                        var directionTowardCurrent = neighbor.Coordinate.DirectionToward(cell.Coordinate);
                        if (neighbor.Object.HasFlag(directionTowardCurrent))
                        {
                            possibility |= directionTowardCurrent.Flip();
                        }
                    }

                    if (_connectionTiles.Contains(possibility))
                    {
                        grid[cell.Coordinate] = possibility;
                        found = true;
                        break;
                    }
                }
            }
        } while (found);

        var answer = CalculateMicroseconds(grid);

        return new PuzzleAnswer(answer, 7947347634L);

        static bool OnlyConnectionTiles(GridCell<GridDirection> cell) => _connectionTiles.Contains(cell.Object);
        static bool AllPossibleTiles(GridCell<GridDirection> cell) => cell.Object != GridDirection.None;
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        return new PuzzleAnswer("TODO", "TODO");
    }

    private static long CalculateMicroseconds(Grid<GridDirection> grid)
    {
        var microseconds = 0L;

        foreach (var cell in grid.Where(cell => _connectionTiles.Contains(cell.Object)))
        {
            var printTime = cell.Object switch
            {
                GridDirection.UpAndDown => 2L,
                GridDirection.LeftAndRight => 3L,
                GridDirection.DownAndRight => 5L,
                GridDirection.DownAndLeft => 7L,
                GridDirection.UpAndRight => 11L,
                GridDirection.UpAndLeft => 13L,
                _ => throw new InvalidOperationException($"Invalid direction: {cell.Object}")
            };

            var positionFactor = 1L;
            positionFactor += cell.Coordinate.Row;
            positionFactor += cell.Coordinate.Column * 1000;

            microseconds += printTime * positionFactor;
        }

        return microseconds;
    }

    private static void Print(Grid<GridDirection> grid)
    {
        grid.Print(direction => direction switch
        {
            GridDirection.None => '#',
            GridDirection.AllSides => '.',
            GridDirection.UpAndDown => '|',
            GridDirection.LeftAndRight => '-',
            GridDirection.DownAndRight => 'F',
            GridDirection.DownAndLeft => '7',
            GridDirection.UpAndRight => 'L',
            GridDirection.UpAndLeft => 'J',
            _ => throw new InvalidOperationException($"Invalid grid direction: {direction}")
        });
    }
}