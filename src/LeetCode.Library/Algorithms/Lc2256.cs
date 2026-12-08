namespace LeetCode.Library.Algorithms;

public class Lc2256Solution {
    public int MinimumAverageDifference(int[] nums) {
        int n = nums.Length;
        if (n == 1) return 0;
        long sum = 0;
        for (int i = 0; i < n; i++) sum += nums[i];
        int minAD = (int)Math.Abs(nums[0] - (sum - nums[0]) / (n - 1));
        int ans = 0;
        long leftSum = nums[0];
        for (int i = 1; i < n - 1; i++) {
            leftSum += nums[i];
            long rightSum = sum - leftSum;
            int ad = (int)Math.Abs(leftSum / (i + 1) - rightSum / (n - i - 1));
            if (ad < minAD) {
                minAD = ad;
                ans = i;
            }
        }
        int lastAD = (int)(sum / n);
        if (lastAD < minAD) ans = n - 1;
        return ans;
    }
}