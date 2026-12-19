using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2019.Day18;

internal class VertexWalker
{
    public GraphVertex<VertexObject?>[] CurrentVertices { get; }

    public int Steps { get; init; }

    public int Keys { get; set; }

    public VertexWalker(GraphVertex<VertexObject?>[] currentVertices)
    {
        CurrentVertices = currentVertices;
    }
}