namespace AdventOfCode.Utilities.GraphTheory;

internal class GraphVertex<T>
{
    private readonly List<GraphEdge<T>> _edges = [];
    public IEnumerable<GraphEdge<T>> Edges => _edges;

    public int Id { get; }

    public string Name { get; }

    public T Object { get; set; } = default!;

    public IEnumerable<GraphVertex<T>> AdjacentVertices => Edges.Select(edge => edge.Target.Vertex);

    public GraphVertex(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void AddEdge(GraphEdge<T> edge)
    {
        if (edge.Source.Vertex == this)
        {
            _edges.Add(edge);
        }
        else if (edge.Birectional && edge.Target.Vertex == this)
        {
            _edges.Add(new GraphEdge<T>(edge.Id, edge.Birectional, edge.Target, edge.Source, edge.Weight));
        }
        else
        {
            throw new InvalidOperationException("Edge doesn't reference the vertex");
        }
    }
}
