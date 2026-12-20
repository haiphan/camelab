using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2104Tests {
    public static TheoryData<int[], long> Lc2104Data => new()
    {
        {[1,2,3], 4}
    };
    
    [Theory]
    [MemberData(nameof(Lc2104Data))]
    public void Test_SubArrayRanges(int[] nums, long expected) {
        // Arrange
        var solution = new Lc2104Solution();

        // Act
        var result = solution.SubArrayRanges(nums);

        // Assert
        Assert.Equal(expected, result);
    }
}