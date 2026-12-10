using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2295Tests {
    public static TheoryData<int[], int[][], int[]> Lc2295Data => new()
    {
        { new int[] { 1, 2, 4, 6 }, new int[][] { new int[] { 1, 3 }, new int[] { 4, 7 }, new int[] { 6, 1 } }, new int[] { 3, 2, 7, 1 } }
    };
    
    [Theory]
    [MemberData(nameof(Lc2295Data))]
    public void Test_ArrayChange(int[] nums, int[][] operations, int[] expected) {
        // Arrange
        var solution = new Lc2295Solution();

        // Act
        var result = solution.ArrayChange(nums, operations);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ArrayChange_ReusesValuesAndHandlesBounds() {
        int[] nums = [1, 1_000_000];
        int[][] operations = [[1, 2], [1_000_000, 1], [2, 1_000_000], [1, 2]];

        var result = new Lc2295Solution().ArrayChange(nums, operations);

        Assert.Same(nums, result);
        Assert.Equal<int>([1_000_000, 2], result);
    }

    [Fact]
    public void ArrayChange_HandlesMaximumInputSizes() {
        int[] nums = Enumerable.Range(1, 100_000).ToArray();
        int[][] operations = Enumerable.Range(1, 100_000)
            .Select(i => (int[])[i, i + 100_000])
            .ToArray();

        var result = new Lc2295Solution().ArrayChange(nums, operations);

        Assert.Equal(Enumerable.Range(100_001, 100_000), result);
    }

    [Fact]
    public void ArrayChange_HandlesRepeatedAndReusedValues() {
        int[] nums = [1, 3];
        int[][] operations = [[1, 2], [2, 4], [3, 1], [1, 2], [4, 3], [2, 1]];

        var result = new Lc2295Solution().ArrayChange(nums, operations);

        Assert.Equal<int>([3, 1], result);
    }

    [Fact]
    public void ArrayChange_HandlesConsecutiveCallsWithOverlappingValues() {
        var solution = new Lc2295Solution();
        solution.ArrayChange([1, 2], [[1, 3]]);

        int[] result = solution.ArrayChange([3, 1], [[1, 2], [3, 1]]);

        Assert.Equal<int>([1, 2], result);
    }

    [Fact]
    public void ArrayChange_HandlesConcurrentCalls() {
        Parallel.For(0, 1_000, iteration => {
            int[] nums = Enumerable.Range(0, 128)
                .Select(i => (i + iteration) % 128 + 1)
                .ToArray();
            int[] expected = nums.Select(value => value + 128).ToArray();
            int[][] operations = Enumerable.Range(1, 128)
                .Select(value => (int[])[value, value + 128])
                .ToArray();

            int[] result = new Lc2295Solution().ArrayChange(nums, operations);

            Assert.Equal(expected, result);
        });
    }

    [Fact]
    public void ArrayChange_MatchesSequentialReplacements() {
        var random = new Random(2295);
        for (int trial = 0; trial < 100; trial++) {
            int[] nums = Enumerable.Range(1, 20).ToArray();
            int[] expected = (int[])nums.Clone();
            int[][] operations = new int[100][];
            for (int i = 0; i < operations.Length; i++) {
                int index = random.Next(expected.Length);
                int newValue;
                do {
                    newValue = random.Next(1, 41);
                } while (Array.IndexOf(expected, newValue) >= 0);

                operations[i] = [expected[index], newValue];
                expected[index] = newValue;
            }

            var result = new Lc2295Solution().ArrayChange(nums, operations);

            Assert.Equal(expected, result);
        }
    }
}