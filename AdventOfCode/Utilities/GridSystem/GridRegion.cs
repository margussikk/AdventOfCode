namespace AdventOfCode.Utilities.GridSystem;

internal class GridRegion
{
    public int FirstRow { get; }
    public int LastRow { get; }

    public int FirstColumn { get; }
    public int LastColumn { get; }

    public GridCoordinate TopLeftCoordinate { get; }
    public GridCoordinate BottomRightCoordinate { get; }

    public int Width => LastColumn - FirstColumn + 1;
    public int Height => LastRow - FirstRow + 1;

    public GridRegion(GridCoordinate topLeftCoordinate, GridCoordinate bottomRightCoordinate)
    {
        FirstRow = topLeftCoordinate.Row;
        FirstColumn = topLeftCoordinate.Column;
        LastRow = bottomRightCoordinate.Row;
        LastColumn = bottomRightCoordinate.Column;

        TopLeftCoordinate = topLeftCoordinate;
        BottomRightCoordinate = bottomRightCoordinate;
    }

    public GridRegion(IEnumerable<GridCoordinate> coordinates)
    {
        var firstRow = int.MaxValue;
        var lastRow = int.MinValue;
        var firstColumn = int.MaxValue;
        var lastColumn = int.MinValue;

        foreach (var coordinate in coordinates)
        {
            firstRow = int.Min(coordinate.Row, firstRow);
            lastRow = int.Max(coordinate.Row, lastRow);

            firstColumn = int.Min(coordinate.Column, firstColumn);
            lastColumn = int.Max(coordinate.Column, lastColumn);
        }

        FirstRow = firstRow;
        LastRow = lastRow;
        FirstColumn = firstColumn;
        LastColumn = lastColumn;

        TopLeftCoordinate = new GridCoordinate(firstRow, firstColumn);
        BottomRightCoordinate = new GridCoordinate(lastRow, lastColumn);
    }

    public virtual bool InBounds(GridCoordinate coordinate)
    {
        return coordinate.Row >= FirstRow && coordinate.Row <= LastRow &&
               coordinate.Column >= FirstColumn && coordinate.Column <= LastColumn;
    }
}
