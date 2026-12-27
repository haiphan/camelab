using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3894Tests {
    public static TheoryData<int, string> Lc3894Data => new()
    {
        { 60, "Red" },
    };
    
    [Theory]
    [MemberData(nameof(Lc3894Data))]
    public void Test_TrafficSignal(int timer, string expected) {
        // Arrange
        var solution = new Lc3894Solution();

        // Act
        var result = solution.TrafficSignal(timer);

        // Assert
        Assert.Equal(expected, result);
    }
}