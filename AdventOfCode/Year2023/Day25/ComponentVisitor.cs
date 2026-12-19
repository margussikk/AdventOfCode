using AdventOfCode.Utilities.GraphTheory;

namespace AdventOfCode.Year2023.Day25;

internal sealed record ComponentVisitor(GraphVertex<object> Component, int[] WireIds);
