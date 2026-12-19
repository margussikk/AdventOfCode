using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2016.Day24;

internal class VertexWalker
{
    public GraphVertex<object> CurrentVertex { get; }

    public int Steps { get; init; }

    public int Numbers { get; set; }

    public VertexWalker(GraphVertex<object> currentVertex)
    {
        CurrentVertex = currentVertex;
    }
}