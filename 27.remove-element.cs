/*
 * @lc app=leetcode id=27 lang=csharp
 *
 * [27] Remove Element
 */

// @lc code=start
public class Solution {
    public int RemoveElement(int[] nums, int val) {

        int[] validArr = nums.ToList().Where(x => x!= val).ToArray();

        Array.Copy(validArr, nums, validArr.Count());
        return validArr.Count();
    }
}
// @lc code=end

