using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GridSystem;

namespace AdventOfCode.Year2026.Day09;

[Puzzle(2026, 9, "Peaceful Parlor")]
public class Day09PuzzleSolver : IPuzzleSolver
{
    private Grid<GridDirection> _mainboard = new(0, 0);

    public void ParseInput(string[] inputLines)
    {
        _mainboard = inputLines.SelectToGrid(character => character switch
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
        var mainboard = GetPartiallyRepairedMainboard();

        var answer = CalculateMicroseconds(mainboard);

        return new PuzzleAnswer(answer, 7947347634L);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var mainboard = GetPartiallyRepairedMainboard();

        var mainboardSections = new List<MainboardSection>();

        var visitedCoordinates = new HashSet<GridCoordinate>();

        foreach (var mainGridCell in mainboard)
        {
            if (mainGridCell.Object != GridDirection.AllSides || visitedCoordinates.Contains(mainGridCell.Coordinate))
            {
                continue;
            }

            var mainboardSection = new MainboardSection(mainboard, mainGridCell.Coordinate);
            mainboardSections.Add(mainboardSection);

            foreach (var coordinate in mainboardSection.Coordinates)
            {
                visitedCoordinates.Add(coordinate);
            }
        }

        while (mainboardSections.Count != 0)
        {
            var newMainboardSections = new List<MainboardSection>();

            foreach (var mainboardSection in mainboardSections.OrderBy(x => x.ExitPositions.Count))
            {
                mainboardSection.FillLayouts(mainboard);
                if (mainboardSection.Layouts.Count == 0)
                {
                    throw new InvalidOperationException("No layouts.");
                }
                else if (mainboardSection.Layouts.Count == 1)
                {
                    // Fill the mainboard grid
                    mainboardSection.ApplyLayout(mainboard, 0);
                }
                else
                {
                    newMainboardSections.Add(mainboardSection);
                }
            }

            mainboardSections = newMainboardSections;
        }

        var answer = CalculateMicroseconds(mainboard);

        return new PuzzleAnswer(answer, 8712366790L);

    }

    private Grid<GridDirection> GetPartiallyRepairedMainboard()
    {
        var mainboard = _mainboard.Clone();

        bool found;

        do
        {
            found = false;

            foreach (var cell in mainboard.Where(c => c.Object == GridDirection.AllSides))
            {
                for (var round = 0; round < 2; round++)
                {
                    Func<GridCell<GridDirection>, bool> predicate = round == 0
                        ? OnlyConnectionTiles
                        : AllPossibleTiles;

                    var possibility = GridDirection.None;

                    foreach (var neighbor in mainboard.SideNeighbors(cell.Coordinate).Where(predicate))
                    {
                        var directionTowardCurrent = neighbor.Coordinate.DirectionToward(cell.Coordinate);
                        if (neighbor.Object.HasFlag(directionTowardCurrent))
                        {
                            possibility |= directionTowardCurrent.Mirror();
                        }
                    }

                    if (GridConstants.TwoSideDirections.Contains(possibility))
                    {
                        mainboard[cell.Coordinate] = possibility;
                        found = true;
                        break;
                    }
                }
            }
        } while (found);

        return mainboard;

        static bool OnlyConnectionTiles(GridCell<GridDirection> cell) => GridConstants.TwoSideDirections.Contains(cell.Object);
        static bool AllPossibleTiles(GridCell<GridDirection> cell) => cell.Object != GridDirection.None;
    }

    private static long CalculateMicroseconds(Grid<GridDirection> grid)
    {
        var microseconds = 0L;

        foreach (var cell in grid.Where(cell => GridConstants.TwoSideDirections.Contains(cell.Object)))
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
