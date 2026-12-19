using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2015.Day09;

[Puzzle(2015, 9, "All in a Single Night")]
public class Day09PuzzleSolver : IPuzzleSolver
{
    private readonly Graph<object> _graph = new();
    private int _allVerticesBitMask = 0;

    public void ParseInput(string[] inputLines)
    {
        foreach (var line in inputLines)
        {
            var parts = line.Split(' ');
            _graph.AddBidirectionalConnection(parts[0], parts[2], int.Parse(parts[4]));
        }

        foreach (var vertex in _graph.Vertices)
        {
            _allVerticesBitMask |= 1 << vertex.Id;
        }
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var queue = new PriorityQueue<State, int>();
        foreach (var vertex in _graph.Vertices)
        {
            var state = new State(vertex, 0)
            {
                VisitedBitMask = 1 << vertex.Id
            };

            queue.Enqueue(state, state.Distance);
        }

        var answer = 0;

        while (queue.TryDequeue(out var state, out _))
        {
            if (state.VisitedBitMask == _allVerticesBitMask)
            {
                answer = state.Distance;
                break;
            }

            foreach (var edge in state.CurrentVertex.Edges)
            {
                var bitmask = 1 << edge.Target.Vertex.Id;
                if ((state.VisitedBitMask & bitmask) != 0) continue;

                var nextState = new State(edge.Target.Vertex, state.Distance + edge.Weight)
                {
                    VisitedBitMask = state.VisitedBitMask | bitmask
                };

                queue.Enqueue(nextState, nextState.Distance);
            }
        }

        return new PuzzleAnswer(answer, 251);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var queue = new Queue<State>();
        foreach (var vertex in _graph.Vertices)
        {
            var state = new State(vertex, 0)
            {
                VisitedBitMask = 1 << vertex.Id
            };

            queue.Enqueue(state);
        }

        var answer = 0;

        while (queue.TryDequeue(out var state))
        {
            if (state.VisitedBitMask == _allVerticesBitMask)
            {
                answer = int.Max(answer, state.Distance);
                continue;
            }

            foreach (var edge in state.CurrentVertex.Edges)
            {
                var bitmask = 1 << edge.Target.Vertex.Id;
                if ((state.VisitedBitMask & bitmask) != 0) continue;

                var nextState = new State(edge.Target.Vertex, state.Distance + edge.Weight)
                {
                    VisitedBitMask = state.VisitedBitMask | bitmask
                };

                queue.Enqueue(nextState);
            }
        }

        return new PuzzleAnswer(answer, 898);
    }
}