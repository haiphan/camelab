using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2053Tests {
    public static TheoryData<string[], int, string> Lc2053Data => new()
    {
        // arr = ["d","b","c","b","c","a"], k = 2
        { new string[] { "d","b","c","b","c","a" }, 2, "a" }
    };
    
    [Theory]
    [MemberData(nameof(Lc2053Data))]
    public void Test_KthDistinct(string[] arr, int k, string expected) {
        // Arrange
        var solution = new Lc2053Solution();

        // Act
        var result = solution.KthDistinct(arr, k);

        // Assert
        Assert.Equal(expected, result);
    }
}