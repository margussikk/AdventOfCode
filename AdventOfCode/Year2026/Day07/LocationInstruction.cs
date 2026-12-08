using AdventOfCode.Utilities.Geometry;
using System.Text.RegularExpressions;

namespace AdventOfCode.Year2026.Day07;

internal abstract partial class LocationInstruction
{
    public string Name { get; }

    protected LocationInstruction(string name)
    {
        Name = name;
    }

    public static LocationInstruction Parse(string input)
    {
        var match = ExactLocationRegex().Match(input);
        if (match.Success)
        {
            return new ExactLocationInstruction(match.Groups[1].Value, new Coordinate2D(long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value)));
        }

        match = RelativeLocationRegex().Match(input);
        if (match.Success)
        {
            return new RelativeLocationInstruction(match.Groups[1].Value, new Vector2D(long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value)), match.Groups[4].Value);
        }

        match = BetweenLocationRegex().Match(input);
        if (match.Success)
        {
            return new BetweenLocationInstruction(match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value);
        }

        throw new InvalidOperationException($"Failed to parse input: {input}");
    }


    [GeneratedRegex(@"(\w+) is at (\d+),(\d+)")]
    private static partial Regex ExactLocationRegex();

    [GeneratedRegex(@"(\w+) is ([+\-]\d+),([+\-]\d+) from (\w+)")]
    private static partial Regex RelativeLocationRegex();

    [GeneratedRegex(@"(\w+) is between (\w+) and (\w+)")]
    private static partial Regex BetweenLocationRegex();
}
