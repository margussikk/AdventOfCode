using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.GraphTheory;
using AdventOfCode.Utilities.GridSystem;
using System.Diagnostics;

namespace AdventOfCode.Year2026.Day06;

[Puzzle(2026, 6, "Obscured Airfield")]
public class Day06PuzzleSolver : IPuzzleSolver
{
    private Grid<string> _grid = new(0, 0);

    public void ParseInput(string[] inputLines)
    {
        var graph = new Graph<GridCoordinate?>();

        foreach (var line in inputLines)
        {
            var parts = line.Split(['-', ','], StringSplitOptions.TrimEntries);

            foreach (var neighbor in parts.Skip(1))
            {
                graph.AddBidirectionalConnection(parts[0], neighbor);
            }
        }

        var gridPosition = new GridPosition(GridCoordinate.Zero, GridDirection.Right);

        var currentVertex = graph.Vertices.FirstOrDefault(v => v.Edges.Count() == 2);
        while (currentVertex is not null)
        {
            currentVertex.Object = gridPosition.Coordinate;

            // Set edges ports (actually not need, but fill them for fun)
            foreach (var edge in currentVertex.Edges.Where(e => 
                e.Source.Vertex.Object.HasValue &&
                e.Target.Vertex.Object.HasValue &&
                e.Source.Port == GraphPort.Unspecified))
            {
                var sourceCoordinate = edge.Source.Vertex.Object!.Value;
                var targetCoordinate = edge.Target.Vertex.Object!.Value;

                var directionToTarget = sourceCoordinate.DirectionToward(targetCoordinate);

                edge.Source.Port = MapGridDirectionToGraphPort(directionToTarget);
                edge.Target.Port = MapGridDirectionToGraphPort(directionToTarget.Mirror());
            }

            // Move to next vertex
            var unprocessedVertices = currentVertex.Edges
                .Where(edge => edge.Target.Vertex.Object is null)
                .Select(edge => edge.Target.Vertex)
                .OrderBy(vertex => vertex.Edges.Count())
                .ToList();
            if (unprocessedVertices.Count == 0)
            {
                currentVertex = null;
            }
            else if (unprocessedVertices.Count == 1)
            {
                currentVertex = unprocessedVertices[0];
                gridPosition = gridPosition.TurnRight().Move(1);
            }
            else if (unprocessedVertices.Count == 2)
            {
                if (unprocessedVertices[0].Edges.Count() < 4) // 2 - corner of the grid, 3 - edge of the grid
                {
                    currentVertex = unprocessedVertices[0];
                }
                else // 4 - middle of the grid
                {
                    var alreadyProcessedCoordinate = gridPosition.Move(1).TurnLeft().Move(1).Coordinate;
                    currentVertex = unprocessedVertices.FirstOrDefault(vertex => vertex.Edges.Any(edge => edge.Target.Vertex.Object == alreadyProcessedCoordinate));
                }

                gridPosition = gridPosition.Move(1);
            }
            else
            {
                throw new UnreachableException();
            }
        }

        if (graph.Edges.Any(edge => edge.Source.Port == GraphPort.Unspecified || edge.Target.Port == GraphPort.Unspecified))
        {
            throw new InvalidOperationException("Something went wrong with assigning edge vertice ports");
        }

        var size = Convert.ToInt32(Math.Sqrt(graph.Vertices.Count()));

        _grid = new Grid<string>(size, size);

        foreach (var vertex in graph.Vertices)
        {
            _grid[vertex.Object!.Value] = vertex.Name;
        }
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var middleCoordinate = new GridCoordinate(_grid.Height / 2, _grid.Width / 2);
        var answer = _grid[middleCoordinate];

        return new PuzzleAnswer(answer, "1676");
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var answer = string.Empty;

        var lightCoordinate1 = new GridCoordinate(47, 30);
        var lightCoordinate2 = new GridCoordinate(29, 59);
        var lightCoordinate3 = new GridCoordinate(56, 35);

        for (var orientation = 0; orientation < 8; orientation++)
        {
            var orientedGrid = OrientGrid(_grid, orientation);

            var coordinate1 = orientedGrid.FindCoordinate(value => value == "1")!;

            var rowDiff = lightCoordinate1.Row - coordinate1.Value.Row;
            var columnDiff = lightCoordinate1.Column - coordinate1.Value.Column;

            var coordinate2 = orientedGrid.FindCoordinate(value => value == "2")!;
            var shiftedCoordinate2 = coordinate2.Value
                .Move(GridDirection.Down, rowDiff)
                .Move(GridDirection.Right, columnDiff);

            if (shiftedCoordinate2 != lightCoordinate2)
            {
                continue;
            }

            var coordinate3 = orientedGrid.FindCoordinate(value => value == "3")!;
            var shiftedCoordinate3 = coordinate3.Value
                .Move(GridDirection.Down, rowDiff)
                .Move(GridDirection.Right, columnDiff);

            if (shiftedCoordinate3 != lightCoordinate3)
            {
                continue;
            }

            var coordinate2026 = orientedGrid.FindCoordinate(value => value == "2026")!;
            var shiftedCoordinate2026 = coordinate2026.Value
                .Move(GridDirection.Down, rowDiff)
                .Move(GridDirection.Right, columnDiff);

            answer = $"{shiftedCoordinate2026.Row},{shiftedCoordinate2026.Column}";
            break;
        }

        return new PuzzleAnswer(answer, "38,52");
    }

    private static GraphPort MapGridDirectionToGraphPort(GridDirection direction)
    {
        return direction switch
        {
            GridDirection.Up => GraphPort.Top,
            GridDirection.Right => GraphPort.Right,
            GridDirection.Down => GraphPort.Bottom,
            GridDirection.Left => GraphPort.Left,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), "Direction must be Up, Right, Down, or Left")
        };
    }

    private static Grid<string> OrientGrid(Grid<string> grid, int orientation)
    {
        return orientation switch
        {
            0 => grid,
            1 => grid.RotateClockwise(),
            2 => grid.RotateClockwise().RotateClockwise(),
            3 => grid.RotateCounterClockwise(),
            4 => grid.FlipHorizontally(),
            5 => grid.FlipHorizontally().RotateClockwise(),
            6 => grid.FlipHorizontally().RotateClockwise().RotateClockwise(),
            7 => grid.FlipHorizontally().RotateCounterClockwise(),
            _ => throw new InvalidOperationException("Invalid orientation")
        };
    }
}