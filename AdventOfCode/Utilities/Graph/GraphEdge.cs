namespace AdventOfCode.Utilities.Graph;

internal class GraphEdge
{
    public int Id { get; }

    public GraphVertex SourceVertex { get; }

    public GraphVertexPort SourceVertexPort { get; set; }

    public GraphVertex DestinationVertex { get; }

    public GraphVertexPort DestinationVertexPort { get; set; }

    public int Weight { get; }

    public GraphEdge(int id, GraphVertex sourceVertex, GraphVertexPort sourceVertexPort, GraphVertex destinationVertex, GraphVertexPort destinationVertexPort, int weight)
    {
        Id = id;
        SourceVertex = sourceVertex;
        SourceVertexPort = sourceVertexPort;
        DestinationVertex = destinationVertex;
        DestinationVertexPort = destinationVertexPort;
        Weight = weight;
    }

    public bool Matches(GraphVertex sourceVertex, GraphVertexPort sourceVertexPort, GraphVertex destinationVertex, GraphVertexPort destinationVertexPort, int weight)
    {
        return SourceVertex == sourceVertex &&
               SourceVertexPort == sourceVertexPort &&
               DestinationVertex == destinationVertex &&
               DestinationVertexPort == destinationVertexPort &&
               Weight == weight;
    }
}
