namespace AdventOfCode.Utilities.GraphTheory;

internal class Graph<T>
{
    private int _vertexId;
    private int _edgeId;

    private readonly Dictionary<string, GraphVertex<T>> _vertices = [];
    public IEnumerable<GraphVertex<T>> Vertices => _vertices.Values;
    public GraphVertex<T> Vertex(string name) => _vertices[name];

    private readonly List<GraphEdge<T>> _edges = [];
    public IEnumerable<GraphEdge<T>> Edges => _edges;

    public void AddUnidirectionalConnection(string sourceName, string targetName, int weight = 1)
    {
        AddUnidirectionalConnection(sourceName, GraphPort.Unspecified, targetName, GraphPort.Unspecified, weight);
    }

    public void AddUnidirectionalConnection(string sourceName, GraphPort sourcePort, string targetName, GraphPort targetPort, int weight = 1)
    {
        AddConnection(false, sourceName, sourcePort, targetName, targetPort, weight);
    }

    public void AddBidirectionalConnection(string sourceName, string targetName, int weight = 1)
    {
        AddBidirectionalConnection(sourceName, GraphPort.Unspecified, targetName, GraphPort.Unspecified, weight);
    }

    public void AddBidirectionalConnection(string sourceName, GraphPort sourcePort, string targetName, GraphPort targetPort, int weight)
    {
        AddConnection(true, sourceName, sourcePort, targetName, targetPort, weight);
    }

    private void AddConnection(bool bidirectional, string sourceName, GraphPort sourcePort, string targetName, GraphPort targetPort, int weight)
    {
        var sourceVertex = GetOrCreateVertex(sourceName);
        var targetVertex = GetOrCreateVertex(targetName);

        if (sourceVertex.Edges.Any(edge => edge.Birectional && edge.Weight == weight &&
            ((edge.Source.Vertex.Name == sourceName && edge.Source.Port == sourcePort && edge.Target.Vertex.Name == targetName && edge.Target.Port == targetPort) ||
            (edge.Source.Vertex.Name == targetName && edge.Source.Port == targetPort && edge.Target.Vertex.Name == sourceName && edge.Target.Port == sourcePort))))
        {
            return;
        }

        var source = new GraphVertexPort<T>(sourceVertex, sourcePort);
        var target = new GraphVertexPort<T>(targetVertex, targetPort);

        var edge = new GraphEdge<T>(++_edgeId, bidirectional, source, target, weight);

        sourceVertex.AddEdge(edge);

        if (bidirectional)
        {
            targetVertex.AddEdge(edge);
        }

        _edges.Add(edge);
    }

    private GraphVertex<T> GetOrCreateVertex(string name)
    {
        if (!_vertices.TryGetValue(name, out var vertex))
        {
            vertex = new GraphVertex<T>(++_vertexId, name);
            _vertices[name] = vertex;
        }

        return vertex;
    }
}
