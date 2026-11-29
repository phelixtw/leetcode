/*
 * @lc app=leetcode id=55 lang=csharp
 *
 * [55] Jump Game
 */

// @lc code=start
public class Solution {
    public bool CanJump(int[] nums) {
        int maxReach = 0;
        int target = nums.Count() - 1;

        for(int i = 0; i < nums.Count(); i++){
            if(i > maxReach){
                return false;
            }

            maxReach = Math.Max( maxReach, i+nums[i]);

            if(maxReach > target){
                return true;
            }
        }

        return true;
    }
}
// @lc code=end

