// Task: https://adventofcode.com/2026/day/1

using Advent_of_Code.Shared;
using Advent_of_Code.Shared.Utilities;

namespace Advent_of_Code.Challenge_Solutions.Year_2026;

public class ChallengeSolution01(IConsole console, ISolutionReader<ChallengeSolution01> reader)
    : ChallengeSolution<ChallengeSolution01>(console, reader)
{
    public override void SolveFirstPart()
    {
        var containerIds = ReadContainerIds();
        var idsSortedByFrequency = 
            GetFrequency(containerIds)
            .OrderByDescending(x => x.Value)
            .Select(x => x.Key)
            .ToList();

        var contraptions = idsSortedByFrequency[0];
        var gizmos       = idsSortedByFrequency[1];
        var apparatuses  = idsSortedByFrequency[2];

        var product = contraptions * gizmos * apparatuses;

        Console.WriteLine($"Result: {product}");
    }

    public override void SolveSecondPart()
    {
        var containerIds = ReadContainerIds();
        var idsSortedByFrequency =
            GetFrequency(containerIds)
            .OrderBy(x => x.Value)
            .Select(x => x.Key)
            .ToList();

        var thingamabobs = idsSortedByFrequency[0];
        var thingamajigs = idsSortedByFrequency[1];
        var screws       = idsSortedByFrequency[2];

        var product = thingamabobs * thingamajigs * screws;

        Console.WriteLine($"Result: {product}");
    }

    private static Dictionary<long, int> GetFrequency(long[] containerIds)
    {
        var frequencyDictionary = new Dictionary<long, int>();
        foreach (var id in containerIds)
        {
            if (frequencyDictionary.TryGetValue(id, out var frequency))
            {
                frequencyDictionary[id]++;
            }
            else
            {
                frequencyDictionary.Add(id, 1);
            }
        }

        return frequencyDictionary;
    }

    private long[] ReadContainerIds()
    {
        return Reader
            .ReadLines()
            .Select(long.Parse)
            .ToArray();
        
    }
}
