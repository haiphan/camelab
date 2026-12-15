using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc1992Tests {
    public static TheoryData<int[][], int[][]> Lc1992Data => new()
    {
        {[[1,0,0],[0,1,1],[0,1,1]], [[0,0,0,0],[1,1,2,2]]}
    };
    
    [Theory]
    [MemberData(nameof(Lc1992Data))]
    public void Test_FindFarmland(int[][] land, int[][] expected) {
        // Arrange
        var solution = new Lc1992Solution();

        // Act
        var result = solution.FindFarmland(land);

        // Assert
        Assert.Equal(expected, result);
    }
}