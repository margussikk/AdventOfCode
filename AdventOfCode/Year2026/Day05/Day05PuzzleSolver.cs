using AdventOfCode.Framework.Puzzle;

namespace AdventOfCode.Year2026.Day05;

[Puzzle(2026, 5, "Rhythmic Factory")]
public class Day05PuzzleSolver : IPuzzleSolver
{
    private List<Button> _buttons = [];

    public void ParseInput(string[] inputLines)
    {
        _buttons = [.. inputLines[0].Split(' ').Select(Button.Parse)];
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var values = new HashSet<int> { 0 };

        for (var buttonCount = 1; buttonCount <= 3; buttonCount++)
        {
            foreach (var buttons in GetButtons([], buttonCount))
            {
                var value = buttons.Aggregate(0, (acc, button) => button.Press(acc, false));
                values.Add(value);
            }
        }

        var answer = values.Sum();

        return new PuzzleAnswer(answer, 22118);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var values = new HashSet<int>();

        var visitedStates = new HashSet<(long, string)>();

        var queue = new Queue<State>();

        foreach (var button in _buttons)
        {
            queue.Enqueue(new State(0, button));
        }

        while (queue.TryDequeue(out var state))
        {
            if (!visitedStates.Add((state.Value, $"{state.Button}")))
            {
                continue;
            }

            values.Add(state.Value);

            var newValue = state.Button.Press(state.Value, true);
            foreach (var button in _buttons)
            {
                queue.Enqueue(new State(newValue, button));
            }
        }

        var answer = values.Sum();

        return new PuzzleAnswer(answer, 43595896);
    }

    private IEnumerable<IEnumerable<Button>> GetButtons(IEnumerable<Button> buttons, int depth)
    {
        if (depth == 0)
        {
            yield return buttons;
            yield break;
        }

        for (var i = 0; i < _buttons.Count; i++)
        {
            foreach (var combination in GetButtons([.. buttons, _buttons[i]], depth - 1))
            {
                yield return combination;
            }
        }
    }

    private sealed record State(int Value, Button Button);
}