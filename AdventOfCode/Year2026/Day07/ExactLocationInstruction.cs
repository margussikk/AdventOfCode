using AdventOfCode.Utilities.Geometry;

namespace AdventOfCode.Year2026.Day07;

internal class ExactLocationInstruction : LocationInstruction
{
    public Coordinate2D Coordinate { get; }

    public ExactLocationInstruction(string name, Coordinate2D coordinate) : base(name)
    {
        Coordinate = coordinate;
    }

    public override string ToString()
    {
        return $"{Name} is at {Coordinate}";
    }
}
