namespace LeetCode.Library.Algorithms;

public class Lc3872Solution {
    public int LongestArithmetic(int[] nums) {
        int n = nums.Length;

        // g[i]: length of the longest arithmetic run starting at index i.
        int[] g = new int[n];
        Array.Fill(g, 2);
        g[n - 1] = 1;
        for (int i = n - 3; i >= 0; i--)
        {
            if (nums[i + 2] - nums[i + 1] == nums[i + 1] - nums[i])
            {
                g[i] = g[i + 1] + 1;
            }
        }

        int ans = Math.Min(3, n);
        int prevF = 1; // f[i - 1]: length of the longest arithmetic run ending at i - 1.
        for (int i = 0; i < n; i++)
        {
            int f;
            if (i == 0)
            {
                f = 1;
            }
            else if (i == 1)
            {
                f = 2;
            }
            else if (nums[i] - nums[i - 1] == nums[i - 1] - nums[i - 2])
            {
                f = prevF + 1;
            }
            else
            {
                f = 2;
            }

            ans = Math.Max(ans, Math.Max(f, g[i]));
            if (i > 0)
            {
                // replace nums[i] to extend the run ending at i - 1 by one element
                ans = Math.Max(ans, prevF + 1);
            }
            if (i + 1 < n)
            {
                // replace nums[i] to extend the run starting at i + 1 by one element
                ans = Math.Max(ans, g[i + 1] + 1);
            }
            if (i > 0 && i + 1 < n)
            {
                int diff = nums[i + 1] - nums[i - 1];
                if (diff % 2 == 0)
                {
                    // bridge the run ending at i - 1 and the run starting at i + 1
                    // by replacing nums[i] with the shared common difference diff / 2
                    int half = diff / 2;
                    int k = 3;
                    if (i > 1 && half == nums[i - 1] - nums[i - 2])
                    {
                        k += prevF - 1;
                    }
                    if (i + 2 < n && half == nums[i + 2] - nums[i + 1])
                    {
                        k += g[i + 1] - 1;
                    }
                    ans = Math.Max(ans, k);
                }
            }

            prevF = f;
        }
        return ans;
    }
}