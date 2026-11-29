namespace LeetCode.Library.Algorithms;

public class Lc2076Solution {
    private int[] parent = Array.Empty<int>();

    private int find(int i) {
        while (parent[i] != i)
        {
            i = parent[i] = parent[parent[i]];
        }

        return i;
    }
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests) {
        parent = new int[n];
        for (int i = 0; i < n; i++)
        {
            parent[i] = i;
        }
        bool[] ans = new bool[requests.Length];
        for (int i = 0; i < requests.Length; i++)
        {
            int pa = find(requests[i][0]);
            int pb = find(requests[i][1]);
            if (pa == pb)
            {
                ans[i] = true;
                continue;
            }
            bool canFriend = true;
            foreach (var restriction in restrictions)
            {
                int rx = find(restriction[0]);
                int ry = find(restriction[1]);
                if ((rx == pa && ry == pb) || (rx == pb && ry == pa))
                {
                    canFriend = false;
                    break;
                }
            }
            ans[i] = canFriend;
            if (canFriend)
            {
                parent[pb] = pa;
            }
        }
        return ans;
    }
}
