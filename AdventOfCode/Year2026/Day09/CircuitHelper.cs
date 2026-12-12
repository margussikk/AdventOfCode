using AdventOfCode.Utilities.GridSystem;
using Spectre.Console;

namespace AdventOfCode.Year2026.Day09;

internal enum CircuitLoopResult
{
    NoLoop,
    PartialLoop,
    FullLoop
}

internal static class CircuitHelper
{
    public static CircuitLoopResult DetermineLoop(Grid<GridDirection> grid, GridCoordinate startCoordinate)
    {
        var currentCoordinate = startCoordinate;
        var direction = GridConstants.SideDirections.First(direction => grid[currentCoordinate].HasFlag(direction));

        var steps = 0;
        do
        {
            if (currentCoordinate == startCoordinate && steps > 0)
            {
                var obstructionsCount = grid.Count(c => c.Object == GridDirection.None);
                if (steps == grid.Width * grid.Height - obstructionsCount)
                {
                    return CircuitLoopResult.FullLoop;
                }
                else
                {
                    return CircuitLoopResult.PartialLoop;
                }
            }

            var nextDirection = grid[currentCoordinate].Clear(direction);
            currentCoordinate = currentCoordinate.Move(nextDirection);

            direction = nextDirection.Mirror();

            steps++;
        }
        while (grid[currentCoordinate] != GridDirection.AllSides);

        return CircuitLoopResult.NoLoop;
    }
}
