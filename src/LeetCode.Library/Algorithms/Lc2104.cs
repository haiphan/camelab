namespace LeetCode.Library.Algorithms;

public class Lc2104Solution {
    // Sum of subarray ranges = sum of subarray maximums - sum of subarray minimums.
    // Both sums are accumulated in a single left-to-right pass. For each index i, maxDot
    // (resp. minDot) holds the sum of maximums (resp. minimums) over every subarray ending
    // at i. A monotonic stack of (value, count) pairs lets each new element absorb all
    // previously-pushed entries it dominates in O(1) amortized time, so the whole array is
    // visited once instead of the twice-per-extreme, four-pass approach of a left/right
    // boundary array scheme.
    public long SubArrayRanges(int[] nums) {
        int n = nums.Length;
        var maxStack = new Stack<(int Value, int Count)>();
        var minStack = new Stack<(int Value, int Count)>();
        long maxDot = 0, minDot = 0, result = 0;

        for (int i = 0; i < n; i++) {
            int val = nums[i];

            int maxCount = 1;
            while (maxStack.Count > 0 && maxStack.Peek().Value <= val) {
                var (topValue, topCount) = maxStack.Pop();
                maxCount += topCount;
                maxDot -= (long)topValue * topCount;
            }
            maxDot += (long)val * maxCount;
            maxStack.Push((val, maxCount));

            int minCount = 1;
            while (minStack.Count > 0 && minStack.Peek().Value >= val) {
                var (topValue, topCount) = minStack.Pop();
                minCount += topCount;
                minDot -= (long)topValue * topCount;
            }
            minDot += (long)val * minCount;
            minStack.Push((val, minCount));

            result += maxDot - minDot;
        }

        return result;
    }
}