using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3872Tests {
    public static TheoryData<int[], int> Lc3872Data => new()
    {
        {[9,7,5,10,1], 5},
        {[1,2,6,7], 3},
        {[3,7,11,4,7,10,13], 5},
    };
    
    [Theory]
    [MemberData(nameof(Lc3872Data))]
    public void Test_LongestArithmetic(int[] nums, int expected) {
        // Arrange
        var solution = new Lc3872Solution();

        // Act
        var result = solution.LongestArithmetic(nums);

        // Assert
        Assert.Equal(expected, result);
    }
}