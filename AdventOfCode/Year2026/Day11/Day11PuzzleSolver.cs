using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Numerics;

namespace AdventOfCode.Year2026.Day11;

[Puzzle(2026, 11, "Sprawling Warehouse")]
public class Day11PuzzleSolver : IPuzzleSolver
{
    private List<Instruction> _instructions = [];

    public void ParseInput(string[] inputLines)
    {
        _instructions = [.. inputLines.Select(Instruction.Parse)];
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var answer = 2026L;

        foreach (var instruction in _instructions)
        {
            answer = instruction.CalculateNextValue(answer);
        }

        return new PuzzleAnswer(answer, 5083369L);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var valueRanges = new NumberRange<long>[] { new(2026L, 2026L) };

        foreach (var instruction in _instructions.Reverse<Instruction>())
        {
            var previousValueRanges = new List<NumberRange<long>>();

            foreach (var value in valueRanges)
            {
                var ranges = instruction.CalculatePreviousValueRanges(value);

                previousValueRanges.AddRange(ranges);
            }

            valueRanges = NumberRange<long>.Merge([.. previousValueRanges]);
        }

        var answer = valueRanges.Sum(r => r.Length);

        return new PuzzleAnswer(answer, 175503000579814L);
    }
}