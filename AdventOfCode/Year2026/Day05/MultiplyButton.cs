namespace AdventOfCode.Year2026.Day05;

internal class MultiplyButton : Button
{
    private readonly int _number;

    public MultiplyButton(int number)
    {
        _number = number;
    }

    public override int Press(int value, bool maxFourDigits)
    {
        var newValue = value * _number;
        return !maxFourDigits || newValue <= 9999 ? newValue : value;
    }

    public override string ToString()
    {
        return $"[*{_number}]";
    }
}
