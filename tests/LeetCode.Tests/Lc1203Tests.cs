using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc1203Tests {
    // LeetCode 1203 allows multiple valid orderings, so instead of asserting an
    // exact sequence we validate the two required properties: every "before"
    // dependency is respected, and items belonging to the same group are contiguous.
    public static TheoryData<int, int, int[], IList<IList<int>>> Lc1203Data => new()
    {
        { 8, 2, new int[] { -1,-1,1,0,0,1,0,-1 }, new List<IList<int>> {
            new List<int>(), new List<int>{6}, new List<int>{5}, new List<int>{6}, new List<int>{3,6}, new List<int>(), new List<int>(), new List<int>()
        } }
    };

    [Theory]
    [MemberData(nameof(Lc1203Data))]
    public void Test_SortItems(int n, int m, int[] group, IList<IList<int>> beforeItems) {
        // Arrange
        var solution = new Lc1203Solution();

        // Act
        var result = solution.SortItems(n, m, group, beforeItems);

        // Assert
        Assert.Equal(n, result.Length);
        Assert.Equal(Enumerable.Range(0, n).OrderBy(x => x), result.OrderBy(x => x));

        int[] position = new int[n];
        for (int i = 0; i < n; i++)
        {
            position[result[i]] = i;
        }

        for (int i = 0; i < n; i++)
        {
            foreach (var beforeItem in beforeItems[i])
            {
                Assert.True(position[beforeItem] < position[i], $"Item {beforeItem} should come before item {i}.");
            }
        }

        // `group` is mutated in-place by SortItems: items with no group are assigned a unique group id.
        HashSet<int> seenGroups = new HashSet<int>();
        int? previousGroup = null;
        foreach (var item in result)
        {
            int currentGroup = group[item];
            if (previousGroup != currentGroup)
            {
                Assert.True(seenGroups.Add(currentGroup), $"Group {currentGroup} is not contiguous in the result.");
                previousGroup = currentGroup;
            }
        }
    }
}