using AdventOfCode.Framework.Puzzle;

namespace AdventOfCode.Year2026.Day01;

[Puzzle(2026, 1, "Dusty Shed")]
public class Day01PuzzleSolver : IPuzzleSolver
{
    private List<long> _ids = [];

    public void ParseInput(string[] inputLines)
    {
        _ids = [.. inputLines.Select(long.Parse)];
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var answer = GetAnswer(1);

        return new PuzzleAnswer(answer, 50516100L);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var answer = GetAnswer(2);

        return new PuzzleAnswer(answer, 65444400L);
    }

    public long GetAnswer(int part)
    {
        var query = _ids
            .CountBy(id => id)
            .OrderByDescending(kvp => kvp.Value)
            .Select(kvp => kvp.Key);

        query = part == 1
            ? query.Take(3)
            : query.TakeLast(3);

        return query.Aggregate(1L, (acc, curr) => acc * curr);
    }
}