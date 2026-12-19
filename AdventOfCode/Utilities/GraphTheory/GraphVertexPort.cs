namespace AdventOfCode.Utilities.GraphTheory;

internal class GraphVertexPort<T>
{
    public GraphVertex<T> Vertex { get; }

    public GraphPort Port { get; set; }

    public GraphVertexPort(GraphVertex<T> vertex, GraphPort port)
    {
        Vertex = vertex;
        Port = port;
    }
}
