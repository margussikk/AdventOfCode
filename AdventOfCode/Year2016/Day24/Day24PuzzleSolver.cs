using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GraphTheory;
using AdventOfCode.Utilities.GridSystem;

namespace AdventOfCode.Year2016.Day24;

[Puzzle(2016, 24, "Air Duct Spelunking")]
public class Day24PuzzleSolver : IPuzzleSolver
{
    private readonly Graph<object> _graph = new();

    public void ParseInput(string[] inputLines)
    {
        var coordinateNumbers = new Dictionary<GridCoordinate, int>();

        var grid = inputLines.SelectToGrid((character, coordinate) =>
        {
            var tile = character switch
            {
                '.' => Tile.OpenSpace,
                '#' => Tile.Wall,
                _ => Tile.Number
            };

            if (tile == Tile.Number)
            {
                coordinateNumbers[coordinate] = character.ParseToDigit();
            }

            return tile;
        });

        BuildGraph(grid, coordinateNumbers);
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var allNumbers = _graph.Vertices.Sum(x => 1 << x.Id);

        var startVertex = _graph.Vertex("0");

        var walker = new VertexWalker(startVertex)
        {
            Numbers = 1 << startVertex.Id,
        };
        var queue = new PriorityQueue<VertexWalker, int>();
        queue.Enqueue(walker, 0);

        var answer = 0;

        while (queue.TryDequeue(out walker, out _))
        {
            if (walker.Numbers == allNumbers)
            {
                answer = walker.Steps;
                break;
            }

            foreach (var edge in walker.CurrentVertex.Edges)
            {
                var numberBitMask = 1 << edge.Target.Vertex.Id;

                if ((walker.Numbers & numberBitMask) == numberBitMask) continue;

                var nextWalker = new VertexWalker(edge.Target.Vertex)
                {
                    Steps = walker.Steps + edge.Weight,
                    Numbers = walker.Numbers | numberBitMask
                };

                queue.Enqueue(nextWalker, nextWalker.Steps);
            }
        }

        return new PuzzleAnswer(answer, 518);
    }

    // This solution assumes that every number is reachable from number 0 and we don't have to pass through other numbers
    public PuzzleAnswer GetPartTwoAnswer()
    {
        var allNumbers = _graph.Vertices.Sum(x => 1 << x.Id);

        var startVertex = _graph.Vertex("0");

        var walker = new VertexWalker(startVertex)
        {
            Numbers = 1 << startVertex.Id
        };

        var queue = new PriorityQueue<VertexWalker, int>();
        queue.Enqueue(walker, 0);

        var answer = int.MaxValue / 2;

        while (queue.TryDequeue(out walker, out _))
        {
            var stepsBackToStart = walker.CurrentVertex.Edges.FirstOrDefault(edge => edge.Target.Vertex.Name == "0")?.Weight ?? 0;

            if (walker.Numbers == allNumbers)
            {
                answer = int.Min(answer, walker.Steps + stepsBackToStart);
                continue;
            }

            if (walker.Steps + stepsBackToStart > answer)
            {
                continue;
            }

            foreach (var edge in walker.CurrentVertex.Edges)
            {
                var numberBitMask = 1 << edge.Target.Vertex.Id;

                if ((walker.Numbers & numberBitMask) == numberBitMask) continue;

                var nextWalker = new VertexWalker(edge.Target.Vertex)
                {
                    Steps = walker.Steps + edge.Weight,
                    Numbers = walker.Numbers | numberBitMask
                };

                queue.Enqueue(nextWalker, nextWalker.Steps);
            }
        }

        return new PuzzleAnswer(answer, 716);
    }

    private void BuildGraph(Grid<Tile> grid, Dictionary<GridCoordinate, int> coordinateNumbers)
    {
        foreach (var startCoordinate in coordinateNumbers.Keys)
        {
            var gridWalker = new GridWalker(startCoordinate, startCoordinate, GridDirection.None, 0);

            var queue = new Queue<GridWalker>();
            queue.Enqueue(gridWalker);

            var visited = new HashSet<GridCoordinate>();

            while (queue.TryDequeue(out gridWalker))
            {
                if (!visited.Add(gridWalker.Coordinate)) continue;

                var tile = grid[gridWalker.Coordinate];

                if (gridWalker.StartCoordinate != gridWalker.Coordinate && tile is Tile.Number)
                {
                    var sourceName = coordinateNumbers[gridWalker.StartCoordinate].ToString();
                    var targetName = coordinateNumbers[gridWalker.Coordinate].ToString();

                    _graph.AddBidirectionalConnection(sourceName, targetName, gridWalker.Steps);
                }
                else
                {
                    var neighbors = grid.SideNeighbors(gridWalker.Coordinate)
                                        .Where(cell => cell.Object != Tile.Wall);

                    foreach (var neighbor in neighbors)
                    {
                        var newGridWalker = gridWalker.Clone();

                        var direction = gridWalker.Coordinate.DirectionToward(neighbor.Coordinate);
                        newGridWalker.Move(direction);

                        queue.Enqueue(newGridWalker);
                    }
                }
            }
        }
    }
}