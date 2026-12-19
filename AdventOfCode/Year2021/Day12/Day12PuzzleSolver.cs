using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2021.Day12;

[Puzzle(2021, 12, "Passage Pathing")]
public class Day12PuzzleSolver : IPuzzleSolver
{
    private GraphVertex<object> _startVertex = new(0, string.Empty);

    public void ParseInput(string[] inputLines)
    {
        var graph = new Graph<object>();

        foreach (var line in inputLines)
        {
            var splits = line.Split('-');

            graph.AddBidirectionalConnection(splits[0], splits[1]);
        }

        _startVertex = graph.Vertex("start");
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var answer = GetAnswer(false);

        return new PuzzleAnswer(answer, 3563);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var answer = GetAnswer(true);

        return new PuzzleAnswer(answer, 105453);
    }


    private int GetAnswer(bool duplicateSmallCaveAllowed)
    {
        var answer = 0;

        var queue = new Queue<CaveWalker>();

        var caveWalker = new CaveWalker(_startVertex, 0, duplicateSmallCaveAllowed);
        queue.Enqueue(caveWalker);

        while (queue.TryDequeue(out caveWalker))
        {
            if (caveWalker.IsVisitingSmallCave)
            {
                if (caveWalker.CurrentVertex.Name == "end")
                {
                    answer++;
                    continue;
                }

                var vertexBitMask = 1L << caveWalker.CurrentVertex.Id;
                if ((caveWalker.VisitedBitMask & vertexBitMask) == vertexBitMask)
                {
                    if (!caveWalker.DuplicateSmallCaveAllowed || caveWalker.CurrentVertex.Name == "start")
                    {
                        continue;
                    }
                    else
                    {
                        // Visit the small cave only once
                        caveWalker.DuplicateSmallCaveAllowed = false;
                    }
                }

                caveWalker.VisitedBitMask |= vertexBitMask;
            }

            foreach (var edge in caveWalker.CurrentVertex.Edges)
            {
                var newCaveWalker = new CaveWalker(edge.Target.Vertex, caveWalker.VisitedBitMask, caveWalker.DuplicateSmallCaveAllowed);
                queue.Enqueue(newCaveWalker);
            }
        }

        return answer;
    }
}