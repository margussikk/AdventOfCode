namespace AdventOfCode.Utilities.GraphTheory;

internal class GraphVertex<T>
{
    private readonly List<GraphEdge<T>> _edges = [];

    public int Id { get; }

    public string Name { get; }

    public T Object { get; set; } = default!;

    public IEnumerable<GraphEdge<T>> Edges
    {
        get
        {
            foreach (var edge in _edges)
            {
                if (edge.Source.Vertex == this)
                {
                    yield return edge;
                }
                else if (edge.Birectional && edge.Target.Vertex == this)
                {
                    yield return new GraphEdge<T>(edge.Id, edge.Birectional, edge.Target, edge.Source, edge.Weight);
                }
            }
        }
    }

    public IEnumerable<GraphVertex<T>> AdjacentVertices => Edges.Select(edge => edge.Target.Vertex);

    public GraphVertex(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void AddEdge(GraphEdge<T> edge)
    {
        if ((edge.Birectional && edge.Source.Vertex != this && edge.Target.Vertex != this) ||
            (!edge.Birectional && edge.Source.Vertex != this))

        {
            throw new InvalidOperationException("Edge doesn't reference the vertex");
        }

        _edges.Add(edge);        
    }
}
