using AdventOfCode.Framework.Puzzle;

namespace AdventOfCode.Year2026.Day02;

[Puzzle(2026, 2, "Fulminating Farmland")]
public class Day02PuzzleSolver : IPuzzleSolver
{
    private const int PatternLength = (int)Waypoint.Violet + 1;
    private IEnumerable<Waypoint> _program = [];

    public void ParseInput(string[] inputLines)
    {
        _program = [.. inputLines[0]
            .Select(c => c switch
            {
                'r' => Waypoint.Red,
                'o' => Waypoint.Orange,
                'y' => Waypoint.Yellow,
                'g' => Waypoint.Green,
                'b' => Waypoint.Blue,
                'v' => Waypoint.Violet,
                _ => throw new ArgumentException($"Invalid waypoint character: {c}")
            })];
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var answer = 0;
        var currentWaypoint = Waypoint.Red;

        foreach (var nextWaypoint in _program)
        {
            var distance = CalculateDistance(currentWaypoint, nextWaypoint);
            answer += distance;
            currentWaypoint = nextWaypoint;
        }

        return new PuzzleAnswer(answer, 3716);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var answer = 0;
        var currentWaypoint = Waypoint.Red;

        var waypointKvps = _program.CountBy(waypoint => waypoint).ToList();
        while (waypointKvps.Count > 0)
        {
            var nextWaypointKvp = waypointKvps.MaxBy(waypointKvp => CalculateDistance(currentWaypoint, waypointKvp.Key));
            var distance = CalculateDistance(currentWaypoint, nextWaypointKvp.Key);

            answer += distance + (nextWaypointKvp.Value - 1) * PatternLength;
            currentWaypoint = nextWaypointKvp.Key;
            waypointKvps.Remove(nextWaypointKvp);
        }

        return new PuzzleAnswer(answer, 6217);
    }

    private static int CalculateDistance(Waypoint from, Waypoint to)
    {
        return to > from
            ? to - from
            : PatternLength - (from - to);
    }
}