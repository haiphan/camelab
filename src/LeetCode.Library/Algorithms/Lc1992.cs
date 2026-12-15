namespace LeetCode.Library.Algorithms;

public class Lc1992Solution {
    public int[][] FindFarmland(int[][] land) {
        int m = land.Length, n = land[0].Length;
        var result = new List<int[]>();
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (land[i][j] == 1) {
                    int x = i, y = j;
                    while (x + 1 < m && land[x + 1][j] == 1) x++;
                    while (y + 1 < n && land[i][y + 1] == 1) y++;
                    result.Add(new[] { i, j, x, y });
                    for (int a = i; a <= x; a++)
                        for (int b = j; b <= y; b++)
                            land[a][b] = 0;
                }
            }
        }
        return result.ToArray();
    }
}