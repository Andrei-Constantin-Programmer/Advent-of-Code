using Advent_of_Code.Challenge_Solutions.Year_2026;
using Advent_of_Code.Shared.Utilities;
using Advent_of_Code.Tests.Shared;
using NSubstitute;

namespace Advent_of_Code.Tests.Challenge_Solutions.Year_2026;

public class ChallengeSolutionTests03
{
    private readonly IConsole _consoleMock;
    private readonly ISolutionReader<ChallengeSolution03> _readerMock;

    private readonly ChallengeSolution03 _challengeSolution;

    private readonly string[] _sampleInput1 =
    [
        "#.###",
        ".##.#",
        "##.##",
        ".#.#.",
        ".##.#"
    ];

    private readonly string[] _sampleInput2 =
    [
        "#...#..",
        ".......",
        "..#...#",
        ".......",
        "#...#..",
        ".......",
        "..#...#"
    ];

    private readonly string[] _sampleInput3 =
    [
        "#.#.#",
        ".....",
        "#.#.#",
        ".....",
        "#.#.#"
    ];

    private readonly string[] _sampleInput4 =
    [
        "#####",
        "#####",
        "#####",
        "#####",
        "#####"
    ];

    private readonly string[] _sampleInput5 =
    [
        "#...#",
        ".....",
        ".....",
        ".....",
        "#...#"
    ];

    private readonly string[] _sampleInput6 =
    [
        ".#...",
        "....#",
        ".....",
        "#....",
        "...#."
    ];

    private readonly string[] _sampleInput7 =
    [
        "#..#..#",
        ".......",
        ".......",
        "#..#..#",
        ".......",
        ".......",
        "#..#..#"
    ];

    private readonly string[] _sampleInput8 =
    [
        "#######",
        "#######",
        "#######",
        "#######",
        "#######",
        "#######",
        "#######"
    ];

    public ChallengeSolutionTests03()
    {
        _consoleMock = Substitute.For<IConsole>();
        _readerMock = Substitute.For<ISolutionReader<ChallengeSolution03>>();

        _readerMock.ReadLines()
            .Returns(TestHelpers.GetInputFileContents(2026, 3));

        _challengeSolution = new ChallengeSolution03(_consoleMock, _readerMock);
    }

    [Fact]
    public void SolveFirstPart_SampleInput1()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput1);

        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(1)));
    }

    [Fact]
    public void SolveFirstPart_SampleInput2()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput2);

        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(2)));
    }

    [Fact]
    public void SolveFirstPart_SampleInput3()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput3);

        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(5)));
    }

    [Fact]
    public void SolveFirstPart_SampleInput4()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput4);

        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(30)));
    }

    [Fact]
    public void SolveFirstPart_RealInput()
    {
        // Act
        _challengeSolution.SolveFirstPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(415)));
    }

    [Fact]
    public void SolveSecondPart_SampleInput5()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput5);

        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(1)));
    }

    [Fact]
    public void SolveSecondPart_SampleInput6()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput6);

        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(1)));
    }

    [Fact]
    public void SolveSecondPart_SampleInput7()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput7);

        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(6)));
    }

    [Fact]
    public void SolveSecondPart_SampleInput8()
    {
        // Arrange
        _readerMock.ReadLines()
            .Returns(_sampleInput8);

        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(196)));
    }

    [Fact]
    public void SolveSecondPart_RealInput()
    {
        // Act
        _challengeSolution.SolveSecondPart();

        // Assert
        _consoleMock.Received().WriteLine(Arg.Is<string>(s => s.ContainsInt(2553)));
    }
}
