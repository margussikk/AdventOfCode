using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Year2026.Day05;

internal abstract class Button
{
    public abstract int Press(int value, bool maxFourDigits);

    public static Button Parse(string input)
    {
        if (input[0] != '[' || input[^1] != ']')
        {
            throw new ArgumentException($"Invalid button input: {input}");
        }

        var body = input[1..^1];
        if (body.All(char.IsDigit))
        {
            return new AppendButton(int.Parse(body));
        }
        else if (body[0] == '*')
        {
            return new MultiplyButton(int.Parse(body[1..]));
        }
        else if (body[0] == '/')
        {
            return new DivideButton(int.Parse(body[1..]));
        }
        else if (body.Length == 4 && body[1] == '-' && body[2] == '>')
        {
            return new ReplaceButton(body[0], body[^1]);
        }
        else if (body == "oct")
        {
            return new OctalButton();
        }
        else if (body == "bksp")
        {
            return new BackspaceButton();
        }

        throw new ArgumentException($"Invalid button input: {input}");
    }
}
