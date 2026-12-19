using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2025.Day11;

[Puzzle(2025, 11, "Reactor")]
public class Day11PuzzleSolver : IPuzzleSolver
{
    private readonly Graph<object> _graph = new();

    public void ParseInput(string[] inputLines)
    {
        foreach (var line in inputLines)
        {
            var parts = line.Split(':');
            var sourceName = parts[0];
            var destinationNames = parts[1].Split(" ");

            foreach (var destinationName in destinationNames)
            {
                _graph.AddUnidirectionalConnection(sourceName, destinationName);
            }
        }
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var answer = Traverse([], _graph.Vertex("you"), "out");

        return new PuzzleAnswer(answer, 494);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var dacVertex = _graph.Vertex("dac");
        var fftVertex = _graph.Vertex("fft");

        // Determine dac and fft order
        var checkpoint1Vertex = dacVertex;
        var checkpoint2Vertex = fftVertex;

        var answer = Traverse([], checkpoint1Vertex, checkpoint2Vertex.Name);
        if (answer == 0)
        {
            checkpoint1Vertex = fftVertex;
            checkpoint2Vertex = dacVertex;

            answer = Traverse([], checkpoint1Vertex, checkpoint2Vertex.Name);
            if (answer == 0)
            {
                throw new InvalidOperationException("No connection between dac and fft");
            }
        }

        answer *= Traverse([], _graph.Vertex("svr"), checkpoint1Vertex.Name);
        answer *= Traverse([], checkpoint2Vertex, "out");

        return new PuzzleAnswer(answer, 296006754704850L);
    }

    private static long Traverse(Dictionary<string, long> cache, GraphVertex<object> vertex, string outputVertexName)
    {
        if (vertex.Name == outputVertexName)
        {
            return 1;
        }

        if (cache.TryGetValue(vertex.Name, out var paths))
        {
            return paths;
        }

        foreach (var edge in vertex.Edges)
        {
            paths += Traverse(cache, edge.Target.Vertex, outputVertexName);
        }

        cache[vertex.Name] = paths;
        return paths;
    }
}