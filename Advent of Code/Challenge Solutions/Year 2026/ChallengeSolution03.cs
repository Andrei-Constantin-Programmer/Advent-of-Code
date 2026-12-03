// Task: https://adventofcode.com/2026/day/3

using Advent_of_Code.Shared;
using Advent_of_Code.Shared.Utilities;

namespace Advent_of_Code.Challenge_Solutions.Year_2026;

public class ChallengeSolution03(IConsole console, ISolutionReader<ChallengeSolution03> reader)
    : ChallengeSolution<ChallengeSolution03>(console, reader)
{
    private const char Tree = '#';

    public override void SolveFirstPart()
    {
        var forest = ReadForest();
        var squares = 0;

        for (var topRow = 0; topRow < forest.Length - 1; topRow++)
        {
            for (var bottomRow = topRow + 1; bottomRow < forest.Length; bottomRow++)
            {
                for (var leftCol = 0; leftCol < forest[topRow].Length - 1; leftCol++)
                {
                    if (forest[topRow][leftCol] != Tree
                        || forest[bottomRow][leftCol] != Tree)
                    {
                        continue;
                    }

                    for (var rightCol = leftCol + 1; rightCol < forest[topRow].Length; rightCol++)
                    {
                        if (forest[topRow][rightCol] == Tree && forest[bottomRow][rightCol] == Tree
                            && bottomRow - topRow == rightCol - leftCol)
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Result: {squares}");
    }

    public override void SolveSecondPart()
    {
        var trees = ReadForestAsTreesPerRow().ToHashSet();
        var squares = 0;
        
        foreach (var tree1 in trees)
        {
            foreach (var tree2 in trees)
            {
                if (tree1 == tree2)
                {
                    continue;
                }

                var rowDisplacement = tree2.Row - tree1.Row;
                var colDisplacement = tree2.Column - tree1.Column;

                if (OppositeCornersExist(trees, tree1, tree2, rowDisplacement, -colDisplacement))
                {
                    squares++;
                }

                if (OppositeCornersExist(trees, tree1, tree2, -rowDisplacement, colDisplacement))
                {
                    squares++;
                }
            }
        }

        squares /= 8;

        Console.WriteLine($"Result: {squares}");
    }

    private static bool OppositeCornersExist(HashSet<TreePosition> trees, TreePosition tree1, TreePosition tree2, int rowDisplacement, int colDisplacement)
    {
        TreePosition oppositeTree1 = new(tree1.Row + colDisplacement, tree1.Column + rowDisplacement);
        if (trees.Contains(oppositeTree1))
        {
            TreePosition oppositeTree2 = new(tree2.Row + colDisplacement, tree2.Column + rowDisplacement);
            if (trees.Contains(oppositeTree2))
            {
                return true;
            }
        }

        return false;
    }

    private List<TreePosition> ReadForestAsTreesPerRow()
    {
        var forest = ReadForest();
        List<TreePosition> trees = [];

        for (var row = 0; row < forest.Length; row++)
        {
            for (var col = 0; col < forest[row].Length; col++)
            {
                if (forest[row][col] == Tree)
                {
                    trees.Add(new(row, col));
                }
            }
        }

        return trees;
    }

    private string[] ReadForest() => Reader.ReadLines();

    private record TreePosition(int Row, int Column);
}
