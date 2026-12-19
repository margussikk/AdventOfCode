using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Extensions;
using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2024.Day23;

[Puzzle(2024, 23, "LAN Party")]
public class Day23PuzzleSolver : IPuzzleSolver
{
    private IEnumerable<GraphVertex<object>> _vertices = [];

    public void ParseInput(string[] inputLines)
    {
        var graph = new Graph<object>();

        foreach (var line in inputLines)
        {
            var splits = line.Split('-');
            graph.AddBidirectionalConnection(splits[0], splits[1]);
        }

        _vertices = graph.Vertices;
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var sets = new HashSet<(string, string, string)>();

        foreach (var vertex in _vertices)
        {
            foreach (var pair in vertex.AdjacentVertices.Pairs())
            {
                if (pair.First.AdjacentVertices.Any(x => x.Name == pair.Second.Name) &&
                    (vertex.Name[0] == 't' || pair.First.Name[0] == 't' || pair.Second.Name[0] == 't'))
                {
                    var set = new string[] { vertex.Name, pair.First.Name, pair.Second.Name }
                        .Order(StringComparer.InvariantCulture)
                        .ToList();

                    sets.Add((set[0], set[1], set[2]));
                }
            }
        }

        return new PuzzleAnswer(sets.Count, 1419);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var cliques = BronKerbosch.FindCliques([], _vertices.ToList(), []);

        var clique = cliques.OrderByDescending(x => x.Count).First();

        var answer = string.Join(',', clique.Select(x => x.Name).Order(StringComparer.InvariantCulture));

        return new PuzzleAnswer(answer, "af,aq,ck,ee,fb,it,kg,of,ol,rt,sc,vk,zh");
    }
}