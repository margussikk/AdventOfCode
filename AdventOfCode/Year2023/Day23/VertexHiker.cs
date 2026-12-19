using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2023.Day23;

internal class VertexHiker
{
    public GraphVertex<object> CurrentVertex { get; }

    public int Distance { get; }

    public long VisitedBitMask { get; set; }

    public VertexHiker(GraphVertex<object> currentVertex, int distance, long visitedBitMask)
    {
        CurrentVertex = currentVertex;
        Distance = distance;
        VisitedBitMask = visitedBitMask;
    }
}
