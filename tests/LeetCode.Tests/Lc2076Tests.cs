using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;

public class Lc2076Tests {
    public static TheoryData<int, int[][], int[][], bool[]> Lc2076Data => new()
    {
        {3, [[0,1]], [[0,2],[2,1]], [true, false]},
        {8, [[6,4],[7,5],[2,6],[1,5],[6,7],[6,5],[0,3],[5,4],[0,4],[2,7],[0,2]], [[6,3],[0,2],[0,5],[0,3],[6,4],[2,4],[1,0],[2,1],[2,5],[6,7],[7,0],[3,2],[3,5],[2,1],[1,6],[7,4],[6,3],[1,3],[6,5],[3,7],[7,0],[6,5],[0,5],[0,4],[7,5],[7,0],[7,0],[1,3]], [true,false,true,false,false,true,false,true,false,false,false,false,false,true,false,false,true,false,false,false,false,false,true,false,false,false,false,false]}
    };
    
    [Theory]
    [MemberData(nameof(Lc2076Data))]
    public void Test_FriendRequests(int n, int[][] restrictions, int[][] requests, bool[] expected) {
        // Arrange
        var solution = new Lc2076Solution();

        // Act
        var result = solution.FriendRequests(n, restrictions, requests);

        // Assert
        Assert.Equal(expected, result);
    }
}