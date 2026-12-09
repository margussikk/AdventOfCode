namespace AdventOfCode.Year2026.Day08;

internal class Parameters
{
    public string Seed { get; private set; } = string.Empty;
    public int PasswordStart { get; private set; }
    public int PasswordLength { get; private set; }

    public static Parameters Parse(string[] inputLines)
    {
        return new Parameters
        {
            Seed = inputLines[0].Split(':')[1].Trim(),
            PasswordStart = int.Parse(inputLines[1].Split(':')[1].Trim()),
            PasswordLength = int.Parse(inputLines[2].Split(':')[1].Trim()),
        };
    }
}
