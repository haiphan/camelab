using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3842Tests {
    public static TheoryData<IList<int>, IList<int>> Lc3842Data => new()
    {
        {[10,30,20,10], [20,30] }
    };
    
    [Theory]
    [MemberData(nameof(Lc3842Data))]
    public void Test_ToggleLightBulbs(IList<int> bulbs, IList<int> expected) {
        // Arrange
        var solution = new Lc3842Solution();

        // Act
        var result = solution.ToggleLightBulbs(bulbs);

        // Assert
        Assert.Equal(expected, result);
    }
}