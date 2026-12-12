using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Graph;
using AdventOfCode.Utilities.GridSystem;
using System.Diagnostics;

namespace AdventOfCode.Year2026.Day06;

[Puzzle(2026, 6, "Obscured Airfield")]
public class Day06PuzzleSolver : IPuzzleSolver
{
    private Grid<string> _grid = new(0, 0);

    public void ParseInput(string[] inputLines)
    {
        var graphBuilder = new GraphBuilder();

        foreach (var line in inputLines)
        {
            var parts = line.Split(['-', ','], StringSplitOptions.TrimEntries);

            foreach (var neighbor in parts.Skip(1))
            {
                graphBuilder.AddConnection(parts[0], GraphVertexPort.Any, neighbor, GraphVertexPort.Any, 0);
                graphBuilder.AddConnection(neighbor, GraphVertexPort.Any, parts[0], GraphVertexPort.Any, 0);
            }
        }

        var gridPosition = new GridPosition(GridCoordinate.Zero, GridDirection.Right);

        var currentVertex = graphBuilder.Vertices.Values.FirstOrDefault(v => v.Edges.Count(e => e.SourceVertex == v) == 2);
        while (currentVertex is not null)
        {
            currentVertex.Object = gridPosition.Coordinate;

            // Adjust edges ports
            foreach (var edge in currentVertex.Edges.Where(e =>
                (e.SourceVertex == currentVertex && e.SourceVertexPort == GraphVertexPort.Any) ||
                (e.DestinationVertex == currentVertex && e.DestinationVertexPort == GraphVertexPort.Any)))
            {
                if (edge.SourceVertex.Object is not GridCoordinate sourceCoordinate ||
                    edge.DestinationVertex.Object is not GridCoordinate destinationCoordinate)
                {
                    continue;
                }

                var directionToDestination = sourceCoordinate.DirectionToward(destinationCoordinate);

                edge.SourceVertexPort = MapGridDirectionToGraphVertexPort(directionToDestination);
                edge.DestinationVertexPort = MapGridDirectionToGraphVertexPort(directionToDestination.Mirror());
            }

            // Move to next vertex
            var unprocessedVertices = currentVertex.Edges.Where(e => e.SourceVertex == currentVertex && e.DestinationVertex.Object is null).Select(e => e.DestinationVertex).ToList();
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
                currentVertex = unprocessedVertices.FirstOrDefault(vertex => vertex.Edges.Count(e => e.SourceVertex == vertex) == 2); // Corner or the grid
                currentVertex ??= unprocessedVertices.FirstOrDefault(vertex => vertex.Edges.Count(e => e.SourceVertex == vertex) == 3); // Edge of the grid

                if (currentVertex == null) // Middle of the grid
                {
                    var alreadyProcessedCoordinate = gridPosition.Move(1).TurnLeft().Move(1).Coordinate;
                    currentVertex = unprocessedVertices.FirstOrDefault(vertex => vertex.Edges.Any(e => e.DestinationVertex.Object is GridCoordinate coordinate && coordinate == alreadyProcessedCoordinate));
                }

                gridPosition = gridPosition.Move(1);
            }
            else
            {
                throw new UnreachableException();
            }
        }

        if (graphBuilder.GetEdges().Any(e => e.SourceVertexPort == GraphVertexPort.Any || e.DestinationVertexPort == GraphVertexPort.Any))
        {
            throw new InvalidOperationException("Something went wrong with assigning edge vertice ports");
        }

        var size = Convert.ToInt32(Math.Sqrt(graphBuilder.Vertices.Count));

        _grid = new Grid<string>(size, size);

        foreach (var vertex in graphBuilder.Vertices.Values)
        {
            _grid[(GridCoordinate)vertex.Object!] = vertex.Name;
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

    private static GraphVertexPort MapGridDirectionToGraphVertexPort(GridDirection direction)
    {
        return direction switch
        {
            GridDirection.Up => GraphVertexPort.Top,
            GridDirection.Right => GraphVertexPort.Right,
            GridDirection.Down => GraphVertexPort.Bottom,
            GridDirection.Left => GraphVertexPort.Left,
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