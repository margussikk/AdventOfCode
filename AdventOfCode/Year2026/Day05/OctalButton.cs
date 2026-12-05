namespace AdventOfCode.Year2026.Day05;

internal class OctalButton : Button
{
    public override int Press(int value, bool maxFourDigits)
    {
        string octal = Convert.ToString(value, 8);

        var newValue = int.Parse(octal);
        return !maxFourDigits || newValue <= 9999 ? newValue : value;
    }
    public override string ToString()
    {
        return "[oct]";
    }
}
