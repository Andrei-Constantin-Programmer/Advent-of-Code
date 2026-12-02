using Advent_of_Code.Challenge_Solutions.Year_2026;
using Advent_of_Code.Shared.Utilities;
using Advent_of_Code.Tests.Shared;
using NSubstitute;

namespace Advent_of_Code.Tests.Challenge_Solutions.Year_2026;

public class ChallengeSolutionTests02
{
    private readonly IConsole _consoleMock;
    private readonly ISolutionReader<ChallengeSolution02> _readerMock;

    private readonly ChallengeSolution02 _challengeSolution;

    public static TheoryData<string[], int> SampleInputsPartOne => new()
    {
        { ["obbvb"],  16 },
        { ["roygbv"], 11 },
        { ["vbgyor"], 30 },
        { ["vvvvvv"], 35 }
    };

    public static TheoryData<string[], int> SampleInputsPartTwo => new()
    {
        { ["rybryb"],             32 },
        { ["vrvbvg"],             33 },
        { ["groovyyoyo"],         55 },
        { ["roygbvroygbvroygbv"], 103 }
    };

    public ChallengeSolutionTests02()
    {
        _consoleMock = Substitute.For<IConsole>();
        _readerMock = Substitute.For<ISolutionReader<ChallengeSolution02>>();

        _readerMock.ReadLines()
            .Returns(TestHelpers.GetInputFileContents(2026, 2));

        _challengeSolution = new ChallengeSolution02(_consoleMock, _readerMock);
    }

    [Theory]
    [MemberData(nameof(SampleInputsPartOne))]
    public void SolveFirstPart_SampleInput(string[] sampleInput, int expectedResult)
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(sampleInput);

        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(expectedResult)));
    }

    [Fact]
    public void SolveFirstPart_RealInput()
    {
        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(3840)));
    }

    [Theory]
    [MemberData(nameof(SampleInputsPartTwo))]
    public void SolveSecondPart_SampleInput(string[] sampleInput, int expectedResult)
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(sampleInput);

        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(expectedResult)));
    }

    [Fact]
    public void SolveSecondPart_RealInput()
    {
        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(6493)));
    }
}
