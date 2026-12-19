namespace AdventOfCode.Utilities.GraphTheory;

// In computer science, the Bron–Kerbosch algorithm is an enumeration algorithm for finding all maximal cliques in an undirected graph.
internal static class BronKerbosch
{
    public static List<List<GraphVertex<T>>> FindCliques<T>(List<GraphVertex<T>> R, List<GraphVertex<T>> P, List<GraphVertex<T>> X)
    {
        var cliques = new List<List<GraphVertex<T>>>();

        if (P.Count == 0 && X.Count == 0)
        {
            cliques.Add([.. R]);
        }

        while (P.Count != 0)
        {
            var vertex = P[0];

            List<GraphVertex<T>> newR = [.. R, vertex];
            var newP = P.Intersect(vertex.AdjacentVertices).ToList();
            var newX = X.Intersect(vertex.AdjacentVertices).ToList();

            cliques.AddRange(FindCliques(newR, newP, newX));

            P.Remove(vertex);
            X.Add(vertex);
        }
        return cliques;
    }
}
