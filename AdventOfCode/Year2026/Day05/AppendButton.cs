namespace AdventOfCode.Year2026.Day05;

internal class AppendButton : Button
{
    private readonly int _number;

    public AppendButton(int number)
    {
        _number = number;
    }

    public override int Press(int value, bool maxFourDigits)
    {
        if (value == 0)
        {
            return _number;
        }

        var newValue = value * 10 + _number;
        return !maxFourDigits || newValue <= 9999 ? newValue : value;
    }

    public override string ToString()
    {
        return $"[{_number}]";
    }
}
