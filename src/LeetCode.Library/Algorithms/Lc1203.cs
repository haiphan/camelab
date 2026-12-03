namespace LeetCode.Library.Algorithms;

public class Lc1203Solution {
    private List<int> TopologicalSort(List<int>[] graph) {
        int n = graph.Length;
        int[] indegree = new int[n];
        for (int i = 0; i < n; i++)
        {
            foreach (var neighbor in graph[i])
            {
                indegree[neighbor]++;
            }
        }
        Queue<int> queue = new Queue<int>();
        for (int i = 0; i < n; i++)
        {
            if (indegree[i] == 0)
            {
                queue.Enqueue(i);
            }
        }
        List<int> result = new List<int>();
        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            result.Add(node);
            foreach (var neighbor in graph[node])
            {
                indegree[neighbor]--;
                if (indegree[neighbor] == 0)
                {
                    queue.Enqueue(neighbor);
                }
            }
        }
        return result.Count == n ? result : new List<int>();
    }

    public int[] SortItems(int n, int m, int[] group, IList<IList<int>> beforeItems) {
        for (int i = 0; i < n; i++)
        {
            if (group[i] < 0)
            {
                group[i] = m + i;
            }
        }
        List<int>[] itemGraph = new List<int>[n];
        for (int i = 0; i < n; i++)
        {
            itemGraph[i] = new List<int>();
        }
        List<int>[] beforeGroups = new List<int>[m + n];
        for (int i = 0; i < m + n; i++)
        {
            beforeGroups[i] = new List<int>();
        }
        for (int i = 0; i < n; i++)
        {
            foreach (var beforeItem in beforeItems[i])
            {
                itemGraph[beforeItem].Add(i);
                if (group[beforeItem] != group[i])
                {
                    beforeGroups[group[beforeItem]].Add(group[i]);
                }
            }
        }
        List<int> result = TopologicalSort(itemGraph);
        List<int> groups = TopologicalSort(beforeGroups);
        if (result.Count == 0 || groups.Count == 0)
        {
            return [];
        }
        int[] rank = new int[m + n];
        for (int i = 0; i < m + n; i++)
        {
            rank[groups[i]] = i;
        }
        result = result.OrderBy(x => rank[group[x]]).ToList();
        return result.ToArray();
    }
}