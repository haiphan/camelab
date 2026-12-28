using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3964Tests {
    public static TheoryData<int[], int> Lc3964Data => new()
    {
        {[0,0,0,0], 2}
    };
    
    [Theory]
    [MemberData(nameof(Lc3964Data))]
    public void Test_MinLights(int[] lights, int expected) {
        // Arrange
        var solution = new Lc3964Solution();

        // Act
        var result = solution.MinLights(lights);

        // Assert
        Assert.Equal(expected, result);
    }
}