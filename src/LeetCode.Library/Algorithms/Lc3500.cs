namespace LeetCode.Library.Algorithms;

public class Lc3500Solution {
    public long MinimumCost(int[] nums, int[] cost, int k) {
        int n = nums.Length;
        long[] prefixCost = new long[n + 1];
        for (int i = 0; i < n; i++)
        {
            prefixCost[i + 1] = prefixCost[i] + cost[i];
        }

        long[] intercept = new long[n + 1];
        int[] hull = new int[n + 1];
        int head = 0;
        int tail = 1;
        intercept[0] = (long)k * prefixCost[n];
        long prefixNums = 0;
        long minimumCost = 0;

        // Each split i contributes a line with slope -prefixCost[i].
        for (int j = 1; j <= n; j++)
        {
            prefixNums += nums[j - 1];
            while (tail - head >= 2 &&
                   intercept[hull[head]] - prefixNums * prefixCost[hull[head]] >=
                   intercept[hull[head + 1]] - prefixNums * prefixCost[hull[head + 1]])
            {
                head++;
            }

            int best = hull[head];
            minimumCost = prefixNums * prefixCost[j] +
                          intercept[best] - prefixNums * prefixCost[best];
            intercept[j] = minimumCost + k * (prefixCost[n] - prefixCost[j]);

            // Remove a line when its intersection occurs after the next one's.
            while (tail - head >= 2)
            {
                int first = hull[tail - 2];
                int second = hull[tail - 1];
                if ((Int128)(intercept[second] - intercept[first]) * (prefixCost[j] - prefixCost[second]) <
                    (Int128)(intercept[j] - intercept[second]) * (prefixCost[second] - prefixCost[first]))
                {
                    break;
                }
                tail--;
            }
            hull[tail++] = j;
        }
        return minimumCost;
    }
}