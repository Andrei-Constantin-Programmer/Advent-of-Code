// Task: https://adventofcode.com/2026/day/2

using Advent_of_Code.Shared;
using Advent_of_Code.Shared.Utilities;
using static Advent_of_Code.FSharp.Challenge_Solutions.Year_2025.ChallengeSolution08;

namespace Advent_of_Code.Challenge_Solutions.Year_2026;

public class ChallengeSolution02(IConsole console, ISolutionReader<ChallengeSolution02> reader)
    : ChallengeSolution<ChallengeSolution02>(console, reader)
{
    private int _waypointColourCount = Enum.GetValues<WaypointColour>().Length;

    public override void SolveFirstPart()
    {
        var instructions = ReadInstructions();

        var currentWaypoint = WaypointColour.Red;
        var distance = 0;

        foreach (var instruction in instructions)
        {
            distance += DistanceToNextWaypoint(false, currentWaypoint, instruction);
            currentWaypoint = instruction;
        }

        Console.WriteLine($"Result: {distance}");
    }

    public override void SolveSecondPart()
    {
        var instructions = ReadInstructions();
        var initialWaypoint = WaypointColour.Red;
        var maxAnticlockwiseDistance =
            instructions
            .Select(instruction => DistanceToNextWaypoint(true, instruction, initialWaypoint))
            .Aggregate(Math.Max);

        var distance = (_waypointColourCount * instructions.Count) - maxAnticlockwiseDistance;

        Console.WriteLine($"Result: {distance}");
    }

    private int DistanceToNextWaypoint(bool canStayAtWaypoint, WaypointColour currentWaypoint, WaypointColour nextWaypoint)
    {
        if (!canStayAtWaypoint && nextWaypoint == currentWaypoint)
        {
            return _waypointColourCount;
        }

        return Utilities.Mod(nextWaypoint - currentWaypoint, _waypointColourCount);
    }

    private List<WaypointColour> ReadInstructions() =>
        Reader.ReadLines()[0]
            .Select(c => c switch
            {
                'r' => WaypointColour.Red,
                'o' => WaypointColour.Orange,
                'y' => WaypointColour.Yellow,
                'g' => WaypointColour.Green,
                'b' => WaypointColour.Blue,
                'v' => WaypointColour.Violet,
                _ => throw new ArgumentException($"Unknown waypoint colour {c}")
            })
            .ToList();

    private enum WaypointColour
    {
        Red = 0,
        Orange = 1,
        Yellow = 2,
        Green = 3,
        Blue = 4,
        Violet = 5
    }
}
