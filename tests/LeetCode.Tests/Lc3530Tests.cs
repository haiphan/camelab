using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3530Tests {
    public static TheoryData<int, int[][], int[], int> Lc3530Data => new()
    {
        // n = 2, edges = [[0,1]], score = [2,3]
        {2, new int[][] { new int[] {0,1} }, new int[] {2,3}, 8}
    };
    
    [Theory]
    [MemberData(nameof(Lc3530Data))]
    public void Test_MaxProfit(int n, int[][] edges, int[] score, int expected) {
        // Arrange
        var solution = new Lc3530Solution();

        // Act
        var result = solution.MaxProfit(n, edges, score);

        // Assert
        Assert.Equal(expected, result);
    }
}