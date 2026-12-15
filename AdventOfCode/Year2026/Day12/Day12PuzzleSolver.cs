using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GridSystem;
using AdventOfCode.Utilities.PathFinding;
using Spectre.Console;
using System.Data;

namespace AdventOfCode.Year2026.Day12;

[Puzzle(2026, 12, "Unfathomable Workshop")]
public class Day12PuzzleSolver : IPuzzleSolver
{
    private Dictionary<char, Room> _rooms = [];

    public void ParseInput(string[] inputLines)
    {
        _rooms = inputLines
            .SelectToChunks()
            .Chunk(3)
            .Select(Room.Parse)
            .ToDictionary(x => x.Name[0]);
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        foreach (var room in _rooms.Keys)
        {
            FillLevel0DirectionSteps(room);
        }

        for (var level = 1; level <= 9; level++)
        {
            foreach (var room in _rooms.Keys)
            {
                FillRecursionLevelDirectionSteps(room, level);
            }
        }

        var answer = _rooms['T'].DirectionSteps[^1][GridDirection.LeftAndRight];

        return new PuzzleAnswer(answer, 897762800925882L);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        return new PuzzleAnswer("Merry Christmas", "Merry Christmas");
    }

    private void FillLevel0DirectionSteps(char room)
    {
        _rooms[room].DirectionSteps.Add([]);

        var grid = _rooms[room].MundaneGrid;

        var halfSize = grid.Height / 2;
        var centerCoordinate = new GridCoordinate(halfSize, halfSize);

        foreach (var twoSideDirection in GridConstants.TwoSideDirections)
        {
            var sideDirections = GridConstants.SideDirections.Where(direction => twoSideDirection.HasFlag(direction)).ToList();

            var startCoordinate = centerCoordinate.Move(sideDirections[0], halfSize);
            var endCoordinate = centerCoordinate.Move(sideDirections[1], halfSize);

            var length = new GridPathFinder<bool>(grid)
                .SetCellFilter((_, cell) => !cell.Object)
                .FindShortestPathLength(startCoordinate, endCoordinate);

            if (length != int.MaxValue)
            {
                _rooms[room].DirectionSteps[^1][twoSideDirection] = length;
            }
        }
    }

    private void FillRecursionLevelDirectionSteps(char room, int level)
    {
        _rooms[room].DirectionSteps.Add([]);

        var grid = _rooms[room].RecursiveGrid;

        var halfSize = grid.Height / 2;
        var centerCoordinate = new GridCoordinate(halfSize, halfSize);

        foreach (var twoSideDirection in GridConstants.TwoSideDirections)
        {
            var sideDirections = GridConstants.SideDirections.Where(direction => twoSideDirection.HasFlag(direction)).ToList();

            var startDirection = sideDirections[0];
            var startCoordinate = centerCoordinate.Move(startDirection, halfSize);

            var endDirection = sideDirections[1];
            var endCoordinate = centerCoordinate.Move(endDirection, halfSize);

            var queue = new Queue<State>([new State(startCoordinate, startDirection, 0)]);
            while (queue.TryDequeue(out var state))
            {
                var directionSteps = _rooms[grid[state.Coordinate]].DirectionSteps[level - 1];

                if (state.Coordinate == endCoordinate &&
                    directionSteps.TryGetValue(state.BackDirection | endDirection, out var lastSteps))
                {
                    _rooms[room].DirectionSteps[^1][twoSideDirection] = state.Steps + lastSteps;
                    break;
                }

                var nextDirectionSteps = directionSteps.Where(x => x.Key.HasFlag(state.BackDirection)).ToList();
                foreach (var directionStep in nextDirectionSteps)
                {
                    var nextDirection = directionStep.Key.Clear(state.BackDirection);
                    var nextCoordinate = state.Coordinate.Move(nextDirection);

                    if (grid.InBounds(nextCoordinate))
                    {
                        var nextBackDirection = nextDirection.Mirror();

                        var nextState = new State(nextCoordinate, nextBackDirection, state.Steps + directionStep.Value + 1L);
                        queue.Enqueue(nextState);
                    }
                }
            }
        }
    }

    private sealed record State(GridCoordinate Coordinate, GridDirection BackDirection, long Steps);
}