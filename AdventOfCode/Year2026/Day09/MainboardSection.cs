using AdventOfCode.Utilities.GridSystem;

namespace AdventOfCode.Year2026.Day09;

internal class MainboardSection
{
    public IEnumerable<GridCoordinate> Coordinates { get; private set; } = [];
    public List<Grid<GridDirection>> Layouts { get; private set; } = [];

    private Grid<GridDirection> _grid = new(0, 0);
    private GridVector _coordinateVector;

    public MainboardSection(Grid<GridDirection> mainboard, GridCoordinate startCoordinate)
    {
        FillCoordinates(mainboard, startCoordinate, out var exitPositions);
        FillGrid();
        FillLayouts(mainboard, exitPositions);
    }

    public void ApplyLayout(Grid<GridDirection> mainboard, int layoutIndex)
    {
        foreach (var possibilityCell in Layouts[layoutIndex].Where(c => c.Object != GridDirection.None))
        {
            mainboard[possibilityCell.Coordinate + _coordinateVector] = possibilityCell.Object;
        }
    }

    private void FillCoordinates(Grid<GridDirection> mainboard, GridCoordinate startCoordinate, out List<GridPosition> exitPositions)
    {
        var visited = new HashSet<GridCoordinate>();

        exitPositions = new List<GridPosition>();
        var sectionCoordinates = new List<GridCoordinate>();
        var queue = new Queue<GridCoordinate>([startCoordinate]);

        while (queue.TryDequeue(out var currentCoordinate))
        {
            if (!visited.Add(currentCoordinate))
            {
                continue;
            }

            sectionCoordinates.Add(currentCoordinate);

            foreach (var neighbor in mainboard.SideNeighbors(currentCoordinate).Where(cell => cell.Object != GridDirection.None))
            {
                if (GridConstants.TwoSideDirections.Contains(neighbor.Object))
                {
                    var incomingDirection = neighbor.Coordinate.DirectionToward(currentCoordinate);
                    if (neighbor.Object.HasFlag(incomingDirection))
                    {
                        exitPositions.Add(new GridPosition(currentCoordinate, incomingDirection.Mirror()));
                    }
                }
                else
                {
                    queue.Enqueue(neighbor.Coordinate);
                }
            }
        }

        Coordinates = sectionCoordinates;
    }

    private void FillGrid()
    {
        var gridRegion = new GridRegion(Coordinates);

        _coordinateVector = gridRegion.TopLeftCoordinate - GridCoordinate.Zero;

        _grid = new Grid<GridDirection>(gridRegion.Height, gridRegion.Width);
        foreach (var cell in _grid)
        {
            if (Coordinates.Contains(cell.Coordinate + _coordinateVector))
            {
                _grid[cell.Coordinate] = GridDirection.AllSides;
            }
            else
            {
                _grid[cell.Coordinate] = GridDirection.None;
            }
        }
    }

    private void FillLayouts(Grid<GridDirection> mainboard, List<GridPosition> exitPositions)
    {
        var sectionExitPositions = exitPositions
            .Select(position => new GridPosition(position.Coordinate - _coordinateVector, position.Direction))
            .OrderBy(position => position.Coordinate.ManhattanDistanceTo(GridCoordinate.Zero))            
            .ToList();

        var layouts = new List<Grid<GridDirection>>();

        var queue = new Queue<State>(BuildNewConnectionStartStates(_grid, sectionExitPositions, [.. Enumerable.Range(0, sectionExitPositions.Count)]));

        while (queue.TryDequeue(out var state))
        {
            if (state.Current == state.End)
            {
                var incomingDirection = state.Current.DirectionToward(state.Previous);
                var exitDirection = sectionExitPositions.First(position => position.Coordinate == state.Current).Direction;

                state.Grid[state.Current] = incomingDirection | exitDirection;

                if (state.OtherIndexes.Length == 0)
                {
                    if (state.Grid.Any(cell => cell.Object == GridDirection.AllSides))
                    {
                        // There are holes
                    }
                    else
                    {
                        var repairedMainboard = mainboard.Clone();
                        foreach (var possibilityCell in state.Grid.Where(c => c.Object != GridDirection.None))
                        {
                            var coordinate = possibilityCell.Coordinate + _coordinateVector;
                            repairedMainboard[coordinate] = possibilityCell.Object;
                        }

                        var startCoordinate = state.Start + _coordinateVector;
                        if (CircuitHelper.DetermineLoop(repairedMainboard, startCoordinate) != CircuitLoopResult.PartialLoop)
                        {
                            layouts.Add(state.Grid);
                        }
                    }
                }
                else
                {
                    var repairedMainboard = mainboard.Clone();
                    foreach (var possibilityCell in state.Grid.Where(c => c.Object != GridDirection.None))
                    {
                        var coordinate = possibilityCell.Coordinate + _coordinateVector;
                        repairedMainboard[coordinate] = possibilityCell.Object;
                    }

                    var startCoordinate = state.Start + _coordinateVector;
                    if (CircuitHelper.DetermineLoop(repairedMainboard, startCoordinate) != CircuitLoopResult.PartialLoop)
                    {
                        foreach (var newState in BuildNewConnectionStartStates(state.Grid, sectionExitPositions, state.OtherIndexes))
                        {
                            queue.Enqueue(newState);
                        }
                    }
                }
            }
            else
            {
                var incomingDirection = state.Current == state.Start
                    ? sectionExitPositions.First(position => position.Coordinate == state.Current).Direction
                    : state.Current.DirectionToward(state.Previous);

                foreach (var trace in GridConstants.TwoSideDirections.Where(direction => direction.HasFlag(incomingDirection)))
                {
                    var nextCoordinate = state.Current.Move(trace.Clear(incomingDirection));

                    if (!state.Grid.InBounds(nextCoordinate) ||
                        state.Grid[nextCoordinate] != GridDirection.AllSides ||
                        (nextCoordinate != state.End && sectionExitPositions.Any(position => position.Coordinate == nextCoordinate))) // Don't block other exits
                    {
                        continue;
                    }

                    var newGrid = state.Grid.Clone();
                    newGrid[state.Current] = trace;

                    var newState = state with
                    {
                        Grid = newGrid,
                        Current = nextCoordinate,
                        Previous = state.Current
                    };

                    queue.Enqueue(newState);
                }
            }
        }

        Layouts = layouts;
    }

    private static List<State> BuildNewConnectionStartStates(Grid<GridDirection> grid, List<GridPosition> exitPositions, int[] indexes)
    {
        var states = new List<State>();

        var startIndex = indexes[0];
        var startCoordinate = exitPositions[startIndex].Coordinate;

        for (var i = 1; i < indexes.Length; i++)
        {
            var endIndex = indexes[i];
            var endCoordinate = exitPositions[endIndex].Coordinate;

            var otherIndexes = indexes.Where(index => index != startIndex && index != endIndex).ToArray();

            states.Add(new State(grid, startCoordinate, endCoordinate, startCoordinate, GridCoordinate.Zero, otherIndexes));
        }

        return states;
    }

    private sealed record State(Grid<GridDirection> Grid, GridCoordinate Start, GridCoordinate End, GridCoordinate Current, GridCoordinate Previous, int[] OtherIndexes);
}
