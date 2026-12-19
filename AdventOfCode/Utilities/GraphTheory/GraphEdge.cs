namespace AdventOfCode.Utilities.GraphTheory;

internal class GraphEdge<T>
{
    public int Id { get; }

    public bool Birectional { get; }

    public GraphVertexPort<T> Source { get; }

    public GraphVertexPort<T> Target { get; }

    public int Weight { get; }

    public GraphEdge(int id, bool birectional, GraphVertexPort<T> source, GraphVertexPort<T> target, int weight)
    {
        Id = id;
        Birectional = birectional;
        Source = source;
        Target = target;
        Weight = weight;
    }
}
