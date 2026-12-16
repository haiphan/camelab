using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3738Tests {
    public static TheoryData<int[], int> Lc3738Data => new()
    {
        {[1, 2, 3, 1, 2], 4},
        {[1, 4, 2, 3], 4},
        {[5, 4, 3], 2},
        {[1, 2, 3], 3},
        {[3, 2, 1], 2}
    };
    
    [Theory]
    [MemberData(nameof(Lc3738Data))]
    public void Test_LongestSubarray(int[] nums, int expected) {
        // Arrange
        var solution = new Lc3738Solution();

        // Act
        var result = solution.LongestSubarray(nums);

        // Assert
        Assert.Equal(expected, result);
    }
}