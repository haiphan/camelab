namespace LeetCode.Library.Algorithms;

public class Lc3738Solution {
    public int LongestSubarray(int[] nums) {
        int n = nums.Length;
        if (n == 0) {
            return 0;
        }

        int longestRun = 0;
        int longestJoinedRun = 0;
        int runStart = 0;
        int previousRunLength = 0;
        int previousRunLast = 0;
        int previousRunPenultimate = 0;

        for (int i = 1; i <= n; i++) {
            if (i < n && nums[i - 1] <= nums[i]) {
                continue;
            }

            int currentRunLength = i - runStart;
            longestRun = Math.Max(longestRun, currentRunLength);

            if (previousRunLength > 0) {
                bool canJoinByReplacingPreviousLast =
                    previousRunLength == 1 || previousRunPenultimate <= nums[runStart];
                bool canJoinByReplacingCurrentFirst =
                    currentRunLength == 1 || previousRunLast <= nums[runStart + 1];

                if (canJoinByReplacingPreviousLast || canJoinByReplacingCurrentFirst) {
                    longestJoinedRun = Math.Max(longestJoinedRun, previousRunLength + currentRunLength);
                }
            }

            previousRunLength = currentRunLength;
            previousRunLast = nums[i - 1];
            previousRunPenultimate = currentRunLength > 1 ? nums[i - 2] : 0;
            runStart = i;
        }

        return Math.Max(longestJoinedRun, Math.Min(n, longestRun + 1));
    }
}