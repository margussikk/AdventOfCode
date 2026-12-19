using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2015.Day09;

internal class State
{
    public GraphVertex<object> CurrentVertex { get; set; }

    public int Distance { get; set; }

    public int VisitedBitMask { get; set; }

    public State(GraphVertex<object> currentVertex, int distance)
    {
        CurrentVertex = currentVertex;
        Distance = distance;
    }
}
