namespace LeetCode.Library.Algorithms;

public class Lc3947Solution {
    record Item(int price, int factor);
    public int MaximumSaleItems(int[][] items, int budget) {
        int n = items.Length;
        int cheapest = items.Min(item => item[1]);
        int[] have = new int[n + 1];
        int[] deals = new int[n + 1];
        foreach (int[] item in items)
        {
            have[item[0]]++;
        }
        Array.Fill(deals, -1);
        List<Item> worth = items.Select(item => new Item(item[1], item[0])).Where(item => item.price < 2 * cheapest).ToList();
        PriorityQueue<Item, int> pq = new();
        foreach (Item item in worth)
        {
            pq.Enqueue(item, item.price);
        }
        int copies = 0;
        while (pq.Count > 0 && budget >= pq.Peek().price)
        {
            Item item = pq.Dequeue();
            if (deals[item.factor] == -1)
            {
                for (int multiple = item.factor; multiple <= n; multiple += item.factor)
                {
                    deals[item.factor] += have[multiple];
                }
            }
            int pairs = Math.Min(deals[item.factor], budget / item.price);
            copies += 2 * pairs;
            budget -= pairs * item.price;
        }
        return copies + (budget / cheapest);
    }
}