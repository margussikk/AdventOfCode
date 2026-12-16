using AdventOfCode.Framework.Puzzle;
using System.Text;

namespace AdventOfCode.Year2026.Day08;

[Puzzle(2026, 8, "Word Pass")]
public class Day08PuzzleSolver : IPuzzleSolver
{
    private Parameters _parameters = new Parameters();

    public void ParseInput(string[] inputLines)
    {
        _parameters = Parameters.Parse(inputLines);
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var seed = ExtendSeed(_parameters.Seed, _parameters.PasswordStart + _parameters.PasswordLength);

        var answer = seed[(_parameters.PasswordStart - 1)..(_parameters.PasswordStart - 1 + _parameters.PasswordLength)];

        return new PuzzleAnswer(answer, "pbbkcsppkvwspbtv");
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var seed = _parameters.Seed;
        var start = _parameters.PasswordStart + 100000000000000L;
        var length = _parameters.PasswordLength;

        var stringBuilder = new StringBuilder();

        for (var index = start; index < start + length; index++)
        {
            stringBuilder.Append(GetLetterAtIndex(seed, index));
        }

        var answer = stringBuilder.ToString();

        return new PuzzleAnswer(answer, "kpsctvwsckbtvwps");
    }

    private static long GetNewIndex(int seedLength, long indexMinusSeed)
    {
        // ax^2 + bx + c = 0
        // x = (-b + sqrt(b^2 -4ac)) / 2a
        var step = Convert.ToInt64(Math.Ceiling((-1 + Math.Sqrt(1 + 8 * indexMinusSeed)) / 2));

        var sequenceSum = step * (step + 1) / 2;

        return sequenceSum - seedLength - indexMinusSeed + step;
    }

    private static char GetLetterAtIndex(string seed, long index)
    {
        var indexMinusSeed = index - seed.Length;
        while (indexMinusSeed > 0)
        {
            indexMinusSeed = GetNewIndex(seed.Length, indexMinusSeed);
        }

        var realIndex = indexMinusSeed + seed.Length - 1;

        return seed[(int)realIndex];
    }

    private static string ExtendSeed(string seed, int length)
    {
        var index = 0;

        while (seed.Length < length)
        {
            var stringBuilder = new StringBuilder(seed);

            var appendix = new string([.. seed[index..(2 * index + 1)].Reverse()]);
            stringBuilder.Append(appendix);

            seed = stringBuilder.ToString();

            index++;
        }

        return seed;
    }
}