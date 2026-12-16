using AdventOfCode.Framework.Puzzle;
using AdventOfCode.Utilities.Geometry;
using AdventOfCode.Utilities.Numerics;
using System.Diagnostics;

namespace AdventOfCode.Year2026.Day07;

[Puzzle(2026, 7, "Lava Flows")]
public class Day07PuzzleSolver : IPuzzleSolver
{
    private IReadOnlyList<LocationInstruction> _locationInstructions = [];

    public void ParseInput(string[] inputLines)
    {
        _locationInstructions = [.. inputLines.Select(LocationInstruction.Parse)];
    }

    public PuzzleAnswer GetPartOneAnswer()
    {
        Coordinate2D outCoordinate;

        var coordinates = new Dictionary<string, Coordinate2D>();
        var stack = new Stack<string>();

        var lookup = _locationInstructions.ToLookup(x => x.Name);

        stack.Push("SHOVEL");

        while (stack.TryPop(out var location))
        {
            if (coordinates.ContainsKey(location))
            {
                continue;
            }

            foreach (var instruction in lookup[location])
            {
                if (instruction is ExactLocationInstruction exactLocationInstruction)
                {
                    coordinates[exactLocationInstruction.Name] = exactLocationInstruction.Coordinate;
                }
                else if (instruction is RelativeLocationInstruction relativeLocationInstruction)
                {
                    var currentCoordinate = coordinates.TryGetValue(relativeLocationInstruction.Name, out outCoordinate) ? outCoordinate : default(Coordinate2D?);
                    var otherCoordinate = coordinates.TryGetValue(relativeLocationInstruction.OtherName, out outCoordinate) ? outCoordinate : default(Coordinate2D?);

                    if (currentCoordinate.HasValue && otherCoordinate.HasValue)
                    {
                        // Do nothing
                    }
                    else if (currentCoordinate.HasValue && !otherCoordinate.HasValue)
                    {
                        coordinates[relativeLocationInstruction.OtherName] = currentCoordinate.Value - relativeLocationInstruction.Vector;
                    }
                    else if (!currentCoordinate.HasValue && otherCoordinate.HasValue)
                    {
                        coordinates[relativeLocationInstruction.Name] = otherCoordinate.Value + relativeLocationInstruction.Vector;
                    }
                    else
                    {
                        stack.Push(relativeLocationInstruction.Name);
                        stack.Push(relativeLocationInstruction.OtherName);
                    }
                }
                else if (instruction is BetweenLocationInstruction betweenLocationInstruction)
                {
                    var currentCoordinate = coordinates.TryGetValue(betweenLocationInstruction.Name, out outCoordinate) ? outCoordinate : default(Coordinate2D?);
                    var coordinateA = coordinates.TryGetValue(betweenLocationInstruction.NameA, out outCoordinate) ? outCoordinate : default(Coordinate2D?);
                    var coordinateB = coordinates.TryGetValue(betweenLocationInstruction.NameB, out outCoordinate) ? outCoordinate : default(Coordinate2D?);

                    if (currentCoordinate.HasValue && coordinateA.HasValue && coordinateB.HasValue)
                    {
                        // Do nothing
                    }
                    else if (!currentCoordinate.HasValue && coordinateA.HasValue && coordinateB.HasValue)
                    {
                        var vector = coordinateB.Value - coordinateA.Value;
                        coordinates[betweenLocationInstruction.Name] = coordinateA.Value + new Vector2D(vector.DX / 2, vector.DY / 2);
                    }
                    else if (currentCoordinate.HasValue && !coordinateA.HasValue && coordinateB.HasValue)
                    {
                        var vector = coordinateB.Value - currentCoordinate.Value;
                        coordinates[betweenLocationInstruction.NameA] = currentCoordinate.Value + new Vector2D(vector.DX / 2, vector.DY / 2);
                    }
                    else if (currentCoordinate.HasValue && coordinateA.HasValue && !coordinateB.HasValue)
                    {
                        var vector = coordinateA.Value - currentCoordinate.Value;
                        coordinates[betweenLocationInstruction.NameB] = coordinateA.Value + new Vector2D(vector.DX / 2, vector.DY / 2);
                    }
                    else
                    {
                        stack.Push(betweenLocationInstruction.Name);
                        stack.Push(betweenLocationInstruction.NameA);
                        stack.Push(betweenLocationInstruction.NameB);
                    }
                }
                else
                {
                    throw new UnreachableException($"Invalid instruction type {instruction.GetType()}");
                }
            }
        }

        var answer = coordinates["SHOVEL"].ToString();

        return new PuzzleAnswer(answer, "19811,18879");
    }

    public PuzzleAnswer GetPartTwoAnswer()
    {
        var variableIndexes = _locationInstructions
            .SelectMany<LocationInstruction, string>(instruction =>
            {
                return instruction switch
                {
                    ExactLocationInstruction exactLocationInstruction => [exactLocationInstruction.Name],
                    RelativeLocationInstruction relativeLocationInstruction => [relativeLocationInstruction.Name, relativeLocationInstruction.OtherName],
                    BetweenLocationInstruction betweenLocationInstruction => [betweenLocationInstruction.Name, betweenLocationInstruction.NameA, betweenLocationInstruction.NameB],
                    _ => throw new InvalidOperationException("Invalid instruction")
                };
            })
            .Distinct()
            .Select((Name, Index) => (Name, Index))
            .ToDictionary(x => x.Name, x => x.Index);

        var answerIndex = variableIndexes["X"];

        var matrix = new Matrix(_locationInstructions.Count, variableIndexes.Count + 2);
        var xConstantColumnIndex = variableIndexes.Count;
        var yConstantColumnIndex = variableIndexes.Count + 1;

        foreach (var (instruction, row) in _locationInstructions.Select((item, index) => (item, index)))
        {
            switch (instruction)
            {
                case ExactLocationInstruction exactLocationInstruction:
                    {
                        var column = variableIndexes[exactLocationInstruction.Name];

                        matrix[row, column] = new(1L);
                        matrix[row, xConstantColumnIndex] = new(exactLocationInstruction.Coordinate.X);
                        matrix[row, yConstantColumnIndex] = new(exactLocationInstruction.Coordinate.Y);

                        break;
                    }
                case RelativeLocationInstruction relativeLocationInstruction:
                    {
                        var column1 = variableIndexes[relativeLocationInstruction.Name];
                        matrix[row, column1] = new(1L);

                        var column2 = variableIndexes[relativeLocationInstruction.OtherName];
                        matrix[row, column2] = new(-1L);

                        matrix[row, xConstantColumnIndex] = new(relativeLocationInstruction.Vector.DX);
                        matrix[row, yConstantColumnIndex] = new(relativeLocationInstruction.Vector.DY);
                        break;
                    }
                case BetweenLocationInstruction betweenLocationInstruction:
                    {
                        var column1 = variableIndexes[betweenLocationInstruction.NameA];
                        matrix[row, column1] = new(1L);

                        var column2 = variableIndexes[betweenLocationInstruction.Name];
                        matrix[row, column2] = new(-2L);

                        var column3 = variableIndexes[betweenLocationInstruction.NameB];
                        matrix[row, column3] = new(1L);

                        matrix[row, xConstantColumnIndex] = new(0);
                        matrix[row, yConstantColumnIndex] = new(0);
                    }
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        matrix.TransformToReducedRowEchelonForm(2);

        var x = matrix.GetLinearEquations(2, 0)[answerIndex].Expression.GetConstant();
        var y = matrix.GetLinearEquations(2, 1)[answerIndex].Expression.GetConstant();

        var answer = $"{x},{y}";

        return new PuzzleAnswer(answer, "16335,17193");
    }
}