/*
 * @lc app=leetcode id=26 lang=csharp
 *
 * [26] Remove Duplicates from Sorted Array
 */

// @lc code=start
public class Solution {
    public int RemoveDuplicates(int[] nums) {
        Array.Sort(nums);
        var result = new HashSet<int>(nums).ToArray();

        Array.Copy(result, nums, result.Count());

        return result.Count();
    }
}
// @lc code=end

