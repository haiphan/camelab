using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2262Tests {
    public static TheoryData<string, long> Lc2262Data => new()
    {
        { "abbca", 28L },
        { "", 0L },
        { "a", 1L },
        { "aaaa", 10L },
        { "code", 20L },
        { "abca", 19L },
    };
    
    [Theory]
    [MemberData(nameof(Lc2262Data))]
    public void Test_AppealSum(string s, long expected) {
        // Arrange
        var solution = new Lc2262Solution();

        // Act
        var result = solution.AppealSum(s);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void AppealSum_HandlesLargeTotals() {
        var solution = new Lc2262Solution();

        Assert.Equal(5_000_050_000L, solution.AppealSum(new string('a', 100_000)));
    }

    [Fact]
    public void AppealSum_MatchesBruteForceForShortStrings() {
        var solution = new Lc2262Solution();
        for (int length = 0, count = 1; length <= 6; length++, count *= 3) {
            for (int value = 0; value < count; value++) {
                string s = "";
                int remaining = value;
                for (int i = 0; i < length; i++) {
                    s += (char)('a' + remaining % 3);
                    remaining /= 3;
                }

                long expected = 0;
                for (int start = 0; start < length; start++) {
                    var distinct = new HashSet<char>();
                    for (int end = start; end < length; end++) {
                        distinct.Add(s[end]);
                        expected += distinct.Count;
                    }
                }

                Assert.Equal(expected, solution.AppealSum(s));
            }
        }
    }
}