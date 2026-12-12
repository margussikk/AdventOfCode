namespace AdventOfCode.Utilities.GridSystem;

internal static class GridConstants
{
    public static readonly GridDirection[] SideDirections = [GridDirection.Left, GridDirection.Up, GridDirection.Right, GridDirection.Down];

    public static readonly GridDirection[] TwoSideDirections = [
        GridDirection.UpAndDown,
        GridDirection.LeftAndRight,
        GridDirection.DownAndRight,
        GridDirection.DownAndLeft,
        GridDirection.UpAndRight,
        GridDirection.UpAndLeft,
    ];

    public static readonly GridDirection[] AroundDirections = [
        GridDirection.UpLeft, GridDirection.Up, GridDirection.UpRight,
        GridDirection.Left, GridDirection.Right,
        GridDirection.DownLeft, GridDirection.Down, GridDirection.DownRight
    ];
}
