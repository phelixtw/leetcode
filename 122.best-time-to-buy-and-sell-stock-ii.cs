/*
 * @lc app=leetcode id=122 lang=csharp
 *
 * [122] Best Time to Buy and Sell Stock II
 */

// @lc code=start
public class Solution {
    public int MaxProfit(int[] prices) {
        int renvernus = 0;
        int sellIndex = prices.Count() - 1;
        for(; sellIndex> 0; sellIndex--){
            int buyIndex = sellIndex - 1;
            if(prices[buyIndex] < prices[sellIndex]){
                renvernus += prices[sellIndex] - prices[buyIndex];
            }
        }
        return renvernus;

    }
}
// @lc code=end

