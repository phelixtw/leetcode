/*
 * @lc app=leetcode id=80 lang=csharp
 *
 * [80] Remove Duplicates from Sorted Array II
 */

// @lc code=start
public class Solution {
    public int RemoveDuplicates(int[] nums) {
        if(nums.Count() <= 2) return nums.Count();
        int k = 2;
        for(int i = 2; i < nums.Count(); i++){
            if(nums[i] != nums[k-2]){
                nums[k] = nums[i];
                k++;
            }
        }

        return k;
    }
}
// @lc code=end

