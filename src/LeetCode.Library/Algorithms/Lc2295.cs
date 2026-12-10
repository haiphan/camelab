namespace LeetCode.Library.Algorithms;

public class Lc2295Solution {
    private static readonly int[] IndexMap = new int[1_000_001];
    private static readonly object SyncRoot = new();

    public int[] ArrayChange(int[] nums, int[][] operations) {
        lock (SyncRoot) {
            // Only values present in nums are queried, so stale entries need no clearing.
            for (int i = 0; i < nums.Length; i++) {
                IndexMap[nums[i]] = i;
            }

            foreach (var operation in operations) {
                int newValue = operation[1];
                int index = IndexMap[operation[0]];
                nums[index] = newValue;
                IndexMap[newValue] = index;
            }
        }

        return nums;
    }
}