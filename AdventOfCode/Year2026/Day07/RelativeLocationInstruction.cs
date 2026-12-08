using AdventOfCode.Utilities.Geometry;

namespace AdventOfCode.Year2026.Day07;

internal class RelativeLocationInstruction : LocationInstruction
{
    public Vector2D Vector { get; }
    public string OtherName { get; }

    public RelativeLocationInstruction(string name, Vector2D vector, string otherName) : base(name)
    {
        Vector = vector;
        OtherName = otherName;
    }

    public override string ToString()
    {
        return $"{Name} is {Vector} from {OtherName}";
    }
}
