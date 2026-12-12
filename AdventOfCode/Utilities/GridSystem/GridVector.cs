namespace AdventOfCode.Utilities.GridSystem;

internal readonly record struct GridVector
{
    public static readonly GridVector UnitRow = new(1, 0);

    public static readonly GridVector UnitColumn = new(0, 1);

    public int DRow { get; }

    public int DColumn { get; }

    public GridVector(int dRow, int dColumn)
    {
        DRow = dRow;
        DColumn = dColumn;
    }
}
