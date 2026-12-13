using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Collections;
using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GridSystem;
using Spectre.Console;

namespace AdventOfCode.Year2026.Day10;

[Puzzle(2026, 10, "Icy Expanse")]
public class Day10PuzzleSolver : IPuzzleSolver
{
    private IEnumerable<Region> _regions = [];

    public void ParseInput(string[] inputLines)
    {
        var chunks = inputLines.SelectToChunks();
        _regions = [.. chunks.Select(Region.Parse)];
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var answer = 1L;

        foreach (var region in _regions)
        {
            var distancesGrid = BuildDistancesGrid(region.Grid);

            answer *= region.RobotCoordinates.Sum(robotCoordinate => distancesGrid[robotCoordinate]);
        }

        return new PuzzleAnswer(answer, 32286965760L);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var answer = 1L;

        foreach (var region in _regions)
        {
            var lowestStepsDictionary = new Dictionary<ListKey<GridCoordinate>, int>();
            var distancesGrid = BuildDistancesGrid(region.Grid);

            var startState = new State(0, [.. region.RobotCoordinates]);
            var priority = region.RobotCoordinates.Max(robotCoordinate => distancesGrid[robotCoordinate]);

            var queue = new PriorityQueue<State, long>([(startState, priority)]);
            while (queue.TryDequeue(out var state, out _))
            {
                var key = new ListKey<GridCoordinate>(state.RobotCoordinates);
                if (lowestStepsDictionary.TryGetValue(key, out var lowestSteps) && lowestSteps <= state.Steps)
                {
                    continue;
                }

                lowestStepsDictionary[key] = state.Steps;

                if (state.RobotCoordinates.All(coordinate => region.Grid[coordinate] == Tile.Shelter))
                {
                    answer *= state.Steps;
                    break;
                }

                foreach (var direction in GridConstants.SideDirections)
                {
                    var nextRobotCoordinates = state.RobotCoordinates
                        .Select(robotCoordinate =>
                        {
                            var nextRobotCoordinate = robotCoordinate.Move(direction);
                            return region.Grid[nextRobotCoordinate] != Tile.Crystal
                                ? nextRobotCoordinate
                                : robotCoordinate;
                        })
                        .ToList();

                    var nextState = new State(state.Steps + 1, nextRobotCoordinates);
                    priority = nextState.RobotCoordinates.Max(robotCoordinate => distancesGrid[robotCoordinate]) + nextState.Steps;

                    queue.Enqueue(nextState, priority);
                }
            }
        }

        return new PuzzleAnswer(answer, 669222000L);
    }

    private static Grid<int> BuildDistancesGrid(Grid<Tile> tilesGrid)
    {
        var distancesGrid = new Grid<int>(tilesGrid.Height, tilesGrid.Width);

        var visited = new HashSet<GridCoordinate>();

        var startWalkers = tilesGrid
            .Where(cell => cell.Object == Tile.Shelter)
            .Select(cell => new GridWalker(cell.Coordinate, cell.Coordinate, GridDirection.None, 0))
            .ToList();

        var queue = new Queue<GridWalker>(startWalkers);
        while (queue.TryDequeue(out var walker))
        {
            if (!visited.Add(walker.Coordinate))
            {
                continue;
            }

            distancesGrid[walker.Coordinate] = walker.Steps;

            foreach (var direction in GridConstants.SideDirections)
            {
                var newWalker = walker.Clone();
                newWalker.Move(direction);

                if (tilesGrid[newWalker.Coordinate] != Tile.Crystal)
                {
                    queue.Enqueue(newWalker);
                }
            }
        }

        return distancesGrid;
    }

    private sealed record State(int Steps, List<GridCoordinate> RobotCoordinates);
}