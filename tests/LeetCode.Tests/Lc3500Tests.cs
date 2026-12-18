using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc3500Tests {
    public static TheoryData<int[], int[], int, long> Lc3500Data => new()
    {
        // nums = [3,1,4], cost = [4,6,6], k = 1
        {[3,1,4], [4,6,6], 1, 110L}
    };
    
    [Theory]
    [MemberData(nameof(Lc3500Data))]
    public void Test_MinimumCost(int[] nums, int[] cost, int k, long expected) {
        // Arrange
        var solution = new Lc3500Solution();

        // Act
        var result = solution.MinimumCost(nums, cost, k);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(1, 501000500000L)]
    [InlineData(1000, 530320000000L)]
    public void MinimumCost_LargeInputs_DoesNotOverflow(int k, long expected) {
        int[] nums = Enumerable.Repeat(1000, 1000).ToArray();
        int[] cost = Enumerable.Repeat(1000, 1000).ToArray();

        var result = new Lc3500Solution().MinimumCost(nums, cost, k);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void MinimumCost_MatchesQuadraticDynamicProgramming() {
        var random = new Random(3500);
        var solution = new Lc3500Solution();

        for (int iteration = 0; iteration < 603; iteration++)
        {
            int n = iteration < 600 ? random.Next(1, 41) : 1000;
            int limit = iteration % 2 == 0 ? 5 : 1000;
            int[] nums = Enumerable.Range(0, n).Select(_ => random.Next(1, limit + 1)).ToArray();
            int[] cost = Enumerable.Range(0, n).Select(_ => random.Next(1, limit + 1)).ToArray();
            int k = random.Next(1, 1001);

            Assert.Equal(QuadraticMinimumCost(nums, cost, k), solution.MinimumCost(nums, cost, k));
        }
    }

    private static long QuadraticMinimumCost(int[] nums, int[] cost, int k) {
        int n = nums.Length;
        long[] prefixNums = new long[n + 1];
        long[] prefixCost = new long[n + 1];
        long[] dp = new long[n + 1];
        for (int i = 0; i < n; i++)
        {
            prefixNums[i + 1] = prefixNums[i] + nums[i];
            prefixCost[i + 1] = prefixCost[i] + cost[i];
        }
        for (int j = 1; j <= n; j++)
        {
            dp[j] = long.MaxValue;
            for (int i = 0; i < j; i++)
            {
                long candidate = dp[i] + k * (prefixCost[n] - prefixCost[i]) +
                                 prefixNums[j] * (prefixCost[j] - prefixCost[i]);
                dp[j] = Math.Min(dp[j], candidate);
            }
        }
        return dp[n];
    }
}