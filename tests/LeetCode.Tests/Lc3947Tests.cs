using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3947Tests {
    public static TheoryData<int[][], int, int> Lc3947Data => new()
    {
        // items, budget, expected
        {[[1,6],[2,4],[3,5]], 19, 5}
    };
    
    [Theory]
    [MemberData(nameof(Lc3947Data))]
    public void Test_MaximumSaleItems(int[][] items, int budget, int expected) {
        // Arrange
        var solution = new Lc3947Solution();

        // Act
        var result = solution.MaximumSaleItems(items, budget);

        // Assert
        Assert.Equal(expected, result);
    }
}