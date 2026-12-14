namespace LeetCode.Library.Algorithms;

public class Lc2088Solution {
    // Counts pyramids growing in one row direction using two rolling row buffers
    // instead of mutating the input grid, so each cell is only visited once per
    // direction and the caller's grid is left untouched.
    private static int Count(int[][] grid, bool topDown) {
        int n = grid.Length, m = grid[0].Length;
        if (m < 3) {
            return 0;
        }

        int ans = 0;
        var prev = (int[])grid[topDown ? 0 : n - 1].Clone();
        var curr = new int[m];
        for (int step = 1; step < n; step++) {
            int i = topDown ? step : n - 1 - step;
            Array.Copy(grid[i], curr, m);
            for (int j = 1; j < m - 1; j++) {
                if (curr[j] > 0 && prev[j] > 0) { // check if current cell can be a tip of pyramid or not.
                    curr[j] = Math.Min(prev[j - 1], prev[j + 1]) + 1; // if its a pyramid, find the height.
                    ans += curr[j] - 1;
                }
            }
            (prev, curr) = (curr, prev);
        }
        return ans;
    }

    public int CountPyramids(int[][] grid) {
        return Count(grid, topDown: true) + Count(grid, topDown: false);
    }
}