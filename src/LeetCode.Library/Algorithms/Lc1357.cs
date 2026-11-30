namespace LeetCode.Library.Algorithms;

public class Lc1357Solution {
    private int _n;
    private int _discount;
    private int _customerIndex = 0;
    private int[] _productPrices = new int[201];
    public Lc1357Solution(int n, int discount, int[] products, int[] prices) {
        _n = n;
        _discount = discount;
        for (int i = 0; i < products.Length; i++) {
            _productPrices[products[i]] = prices[i];
        }
    }
    public double GetBill(int[] product, int[] amount) {
        _customerIndex++;
        double total = 0;
        for (int i = 0; i < product.Length; i++) {
            total += _productPrices[product[i]] * amount[i];
        }
        if (_customerIndex % _n == 0) {
            total = total * (100 - _discount) / 100.0;
        }
        return total;
    }
}