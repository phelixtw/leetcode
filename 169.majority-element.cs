/*
 * @lc app=leetcode id=169 lang=csharp
 *
 * [169] Majority Element
 */

// @lc code=start
public class Solution {
    public int MajorityElement(int[] nums) {
        return nums.GroupBy(num => num).MaxBy(g=>g.Count()).Key;
    }
}
// @lc code=end

