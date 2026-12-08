namespace AdventOfCode.Year2026.Day07;

internal class BetweenLocationInstruction : LocationInstruction
{
    public string NameA { get; set; }
    public string NameB { get; set; }

    public BetweenLocationInstruction(string name, string nameA, string nameB) : base(name)
    {
        NameA = nameA;
        NameB = nameB;
    }

    public override string ToString()
    {
        return $"{Name} is between {NameA} and {NameB}";
    }
}
