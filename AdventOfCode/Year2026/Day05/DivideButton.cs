namespace AdventOfCode.Year2026.Day05;

internal class DivideButton : Button
{
    private readonly int _number;

    public DivideButton(int number)
    {
        _number = number;
    }

    public override int Press(int value, bool maxFourDigits)
    {
        return value / _number;
    }

    public override string ToString()
    {
        return $"[/{_number}]";
    }
}
