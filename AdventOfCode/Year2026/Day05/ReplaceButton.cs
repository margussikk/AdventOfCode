namespace AdventOfCode.Year2026.Day05;

internal class ReplaceButton : Button
{
    private readonly char _from;
    private readonly char _to;

    public ReplaceButton(char from, char to)
    {
        _from = from;
        _to = to;
    }

    public override int Press(int value, bool maxFourDigits)
    {
        var stringValue = $"{value}".Replace(_from, _to);
        return int.Parse(stringValue);
    }

    public override string ToString()
    {
        return $"[{_from}->{_to}]";
    }
}
