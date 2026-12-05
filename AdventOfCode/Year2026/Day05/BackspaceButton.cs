namespace AdventOfCode.Year2026.Day05;

internal class BackspaceButton : Button
{
    public BackspaceButton()
    {
    }

    public override int Press(int value, bool maxFourDigits)
    {
        return value / 10;
    }

    public override string ToString()
    {
        return "[bksp]";
    }
}
