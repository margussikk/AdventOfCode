using AdventOfCode.Framework.Puzzle;
using System.Diagnostics;

namespace AdventOfCode.Year2026.Day04;

[Puzzle(2026, 4, "Perilous Pier")]
public class Day04PuzzleSolver : IPuzzleSolver
{
    private List<Color[]> _barcodes = [];

    public void ParseInput(string[] inputLines)
    {
        _barcodes = [.. inputLines
            .Select(line => line
                .Select(character => character switch
                {
                    'r' => Color.Red,
                    'o' => Color.Orange,
                    'y' => Color.Yellow,
                    'g' => Color.Green,
                    'b' => Color.Blue,
                    'v' => Color.Violet,
                    '?' => Color.Illegible,
                    _ => throw new ArgumentException($"Invalid color character: {character}")
                }).ToArray()
            )];
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        var answer = _barcodes.Sum(GetAnswer);

        return new PuzzleAnswer(answer, 7987);
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var barcode = _barcodes.SelectMany(barcode => barcode).ToArray();

        var answer = GetAnswer(barcode);

        return new PuzzleAnswer(answer, 1867);
    }

    private static int GetAnswer(Color[] barcode)
    {
        var colorChoices = barcode
            .Where(color => color != Color.Illegible)
            .Distinct()
            .ToArray();

        if (colorChoices.Length == 0)
        {
            return 1;
        }

        for (var instructionsLength = colorChoices.Length; instructionsLength <= barcode.Length; instructionsLength++)
        {
            if (CanFillBarcode(barcode, colorChoices, instructionsLength))
            {
                return instructionsLength;
            }
        }

        throw new UnreachableException("Could not fill barcode with any instructions length.");
    }

    private static bool CanFillBarcode(Color[] barcode, Color[] colorChoices, int instructionsLength)
    {
        Color[] filledBarcode = [.. barcode];

        for (var instructionIndex = 0; instructionIndex < instructionsLength; instructionIndex++)
        {
            if (!TryFillInstruction(filledBarcode, colorChoices, instructionIndex, instructionsLength))
            {
                return false;
            }
        }

        return !filledBarcode.Contains(Color.Illegible);
    }

    private static bool TryFillInstruction(Color[] barcode, Color[] colorChoices, int instructionIndex, int instructionsLength)
    {
        var choices = barcode[instructionIndex] == Color.Illegible ? colorChoices : [barcode[instructionIndex]];

        foreach (var color in choices)
        {
            if (TryFillBarcode(barcode, instructionIndex, color, instructionsLength))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryFillBarcode(Color[] barcode, int instructionIndex, Color color, int instructionsLength)
    {
        for (var index = instructionIndex; index < barcode.Length; index += instructionsLength)
        {
            if (barcode[index] != Color.Illegible && barcode[index] != color)
            {
                return false;
            }
        }

        for (var index = instructionIndex; index < barcode.Length; index += instructionsLength)
        {
            barcode[index] = color;
        }

        return true;
    }
}