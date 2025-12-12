using AdventOfCode.Common;
using AdventOfCode.Days;
using FluentAssertions;
using Xunit;

namespace AdventOfCode.Tests.Days;


public class Day01Tests
{
    private readonly ISolution _sut = new Day01();
    
    private readonly string[] _testData =
    {   "L68",
        "L30",
        "R48",
        "L5",
        "R60",
        "L55",
        "L1",
        "L99",
        "R14",
        "L82"
    };


    [Fact]
    public void PartOne_WhenCalled_DoesNotThrowNotImplementedException()
    {
        Action act = () => _sut.PartOne(_sut.Input());

        act.Should().NotThrow<NotImplementedException>();
    }
    
    [Fact]
    public void PartOne_WhenCalled_ReturnsCorrectTestAnswer()
    {
        var actual = _sut.PartOne(_testData);

        actual.Should().Be("3");
    }


    [Fact]
    public void PartTwo_WhenCalled_DoesNotThrowNotImplementedException()
    {
        Action act = () => _sut.PartTwo(_sut.Input());

        act.Should().NotThrow<NotImplementedException>();
    }
    
    [Fact]
    public void PartTwo_WhenCalled_ReturnsCorrectTestAnswer()
    {
        var actual = _sut.PartTwo(_testData);

        actual.Should().Be("6");
    }
    
    [Fact]
    public void PartTwo_WhenCalled_ReturnsCorrectTestAnswer_R1000()
    {
        var actual = _sut.PartTwo(["R1000"]);

        actual.Should().Be("10");
    }
    
    [Fact]
    public void PartTwo_WhenCalled_ReturnsCorrectTestAnswer_L1000()
    {
        var actual = _sut.PartTwo([ "L1000"]);

        actual.Should().Be("10");
    }
    
    [Fact]
    public void PartTwo_WhenCalled_ReturnsCorrectTestAnswer_R50_L1()
    {
        var actual = _sut.PartTwo([ "R50", "L1"]);

        actual.Should().Be("1");
        
    }   
    [Fact]
    public void PartTwo_WhenCalled_ReturnsCorrectTestAnswer_R50_R1()
    {
        var actual = _sut.PartTwo([ "R50", "R1"]);

        actual.Should().Be("1");
    }
    
    [Fact]
    public void PartTwo_WhenCalled_ReturnsCorrectTestAnswer_L50_L1()
    {
        var actual = _sut.PartTwo([ "L50", "L1"]);

        actual.Should().Be("1");
        
    }   
    [Fact]
    public void PartTwo_WhenCalled_ReturnsCorrectTestAnswer_L50_R1()
    {
        var actual = _sut.PartTwo([ "L50", "R1"]);

        actual.Should().Be("1");
    }

    
    [Theory]
    [InlineData(99, 99)]
    [InlineData(100, 0)]
    [InlineData(101, 1)]
    [InlineData(50, 50)]
    [InlineData(-1, 99)]
    [InlineData(-99, 1)]
    [InlineData(-100, 0)]
    [InlineData(-101, 99)]
    public void PartTwo_WhenCalled_ReturnsCorrectTestAnswer_Mod(int value, int expected)
    {
        var actual =Grid.Mod(value,100);

        actual.Should().Be(expected);
    }
}