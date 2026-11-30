using LeetCode.Library.Algorithms;
using Xunit;

namespace LeetCode.Tests;
public record BillOp(int[] product, int[] amount, double total);
public class Lc1357Tests {
    public static TheoryData<int, int, int[], int[], BillOp[]> Lc1357Data => new()
    {
        // n, discount, products, prices, billOps
        {3,50,[1,2,3,4,5,6,7],[100,200,300,400,300,200,100], new BillOp[]
        {
            new BillOp([1,2],[1,2],500.0),
            new BillOp([3,7],[10,10],4000.0),
            new BillOp([1,2,3,4,5,6,7],[1,1,1,1,1,1,1],800.0),
            new BillOp([4],[10],4000.0),
            new BillOp([7,3],[10,10],4000.0),
            new BillOp([7,5,3,1,6,4,2],[10,10,10,9,9,9,7],7350.0),
            new BillOp([2,3,5],[5,3,2],2500.0)
        }
        }
    };
    
    [Theory]
    [MemberData(nameof(Lc1357Data))]
    public void Test_Cashier(int n, int discount, int[] products, int[] prices, BillOp[] billOps) {
        // Arrange
        var solution = new Lc1357Solution(n, discount, products, prices);
        double epsilon = 1e-6;
        foreach (var billOp in billOps)
        {
            var result = solution.GetBill(billOp.product, billOp.amount);
            Assert.Equal(billOp.total, result, epsilon);
        }
    }
}