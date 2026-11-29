/*
 * @lc app=leetcode id=189 lang=csharp
 *
 * [189] Rotate Array
 */

// @lc code=start
public class Solution {
    public void Rotate(int[] nums, int k) {

        k = k % nums.Count() ;

        Array.Reverse(nums, 0, nums.Count());
        Array.Reverse(nums, 0, k);
        Array.Reverse(nums, k, nums.Count()-k);

    }
}
// @lc code=end

