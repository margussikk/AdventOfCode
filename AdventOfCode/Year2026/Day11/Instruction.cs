using AdventOfCode.Utilities.Numerics;

namespace AdventOfCode.Year2026.Day11;

internal class Instruction
{
    public InstructionOperation Operation { get; private set; }
    public long Argument { get; private set; }
    public InstructionCondition Condition { get; private set; }
    public long ConditionArgument { get; private set; }

    public long CalculateNextValue(long value)
    {
        if (Condition == InstructionCondition.NoCondition ||
            (Condition == InstructionCondition.GreaterThan && value > ConditionArgument) ||
            (Condition == InstructionCondition.LessThan && value < ConditionArgument))
        {
            if (Operation == InstructionOperation.AddTo)
            {
                return value + Argument;
            }
            else
            {
                return Argument - value;
            }
        }

        return value;
    }

    public NumberRange<long>[] CalculatePreviousValueRanges(NumberRange<long> valueRange)
    {
        var previousValueRanges = new List<NumberRange<long>>();

        var start = Operation == InstructionOperation.AddTo
            ? valueRange.Start - Argument
            : Argument - valueRange.Start;

        var end = Operation == InstructionOperation.AddTo
            ? valueRange.End - Argument
            : Argument - valueRange.End;

        var rangeStart = long.Min(start, end);
        var rangeEnd = long.Max(start, end);

        var previousRange = new NumberRange<long>(rangeStart, rangeEnd);

        if (Condition == InstructionCondition.NoCondition)
        {
            previousValueRanges.Add(previousRange);
        }
        else if (Condition == InstructionCondition.LessThan)
        {
            if (previousRange.End < ConditionArgument)
            {
                previousValueRanges.Add(previousRange);
            }
            else if (previousRange.Contains(ConditionArgument))
            {
                var ranges = previousRange.SplitBefore(ConditionArgument);
                previousValueRanges.Add(ranges[0]);
            }

            if (valueRange.Contains(ConditionArgument))
            {
                var ranges = valueRange.SplitBefore(ConditionArgument);
                previousValueRanges.Add(ranges[1]);
            }
            else if (valueRange.Start > ConditionArgument)
            {
                previousValueRanges.Add(valueRange);
            }
        }
        else if (Condition == InstructionCondition.GreaterThan)
        {
            if (previousRange.Start > ConditionArgument)
            {
                previousValueRanges.Add(previousRange);
            }
            else if (previousRange.Contains(ConditionArgument))
            {
                var ranges = previousRange.SplitAfter(ConditionArgument);
                previousValueRanges.Add(ranges[1]);
            }

            if (valueRange.Contains(ConditionArgument))
            {
                var ranges = valueRange.SplitAfter(ConditionArgument);
                previousValueRanges.Add(ranges[0]);
            }
            else if (valueRange.End < ConditionArgument)
            {
                previousValueRanges.Add(valueRange);
            }
        }

        return [.. previousValueRanges];
    }

    public static Instruction Parse(string input)
    {
        var instruction = new Instruction();

        var parts = input.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        if (parts[3] == "+")
        {
            instruction.Operation = InstructionOperation.AddTo;
            instruction.Argument = long.Parse(parts[4]);

        }
        else
        {
            instruction.Operation = InstructionOperation.SubtractFrom;
            instruction.Argument = long.Parse(parts[2]);
        }

        if (parts.Length == 9)
        {
            instruction.Condition = parts[7] == ">"
                ? InstructionCondition.GreaterThan
                : InstructionCondition.LessThan;

            instruction.ConditionArgument = long.Parse(parts[8]);
        }

        return instruction;
    }
}
