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

    private readonly string[] _sampleInput =
    [
        ""
    ];

    public ChallengeSolutionTests02()
    {
        _consoleMock = Substitute.For<IConsole>();
        _readerMock = Substitute.For<ISolutionReader<ChallengeSolution02>>();

        _readerMock.ReadLines()
            .Returns(TestHelpers.GetInputFileContents(2026, 2));

        _challengeSolution = new ChallengeSolution02(_consoleMock, _readerMock);
    }

    [Fact(Skip = TestHelpers.NotYetFinished)]
    public void SolveFirstPart_SampleInput()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput);

        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(-1)));
    }

    [Fact(Skip = TestHelpers.NotYetFinished)]
    public void SolveFirstPart_RealInput()
    {
        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(-1)));
    }

    [Fact(Skip = TestHelpers.NotYetFinished)]
    public void SolveSecondPart_SampleInput()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput);

        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(-1)));
    }

    [Fact(Skip = TestHelpers.NotYetFinished)]
    public void SolveSecondPart_RealInput()
    {
        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(-1)));
    }
}
