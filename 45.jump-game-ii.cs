/*
 * @lc app=leetcode id=45 lang=csharp
 *
 * [45] Jump Game II
 */

// @lc code=start
public class Solution {
    //[2, 3, 1, 1, 4]
    public int Jump(int[] nums) {
        int target = nums.Count() -1;
        int jump = 0;
        int scanScope = 0;
        int maxJumpDist = 0;
        for(int i=0; i < target; i++ ){

            // when i = 1
            //[2, 3, 1, 1, 4]
            //.    ＾        |
            // maxJumpDist = 4

            // when i = 2
            //[2, 3, 1, 1, 4]
            //.       ＾|
            // maxJumpDist = 3

            maxJumpDist = Math.Max(maxJumpDist , i+nums[i]);

            // scansope = 2
            if(i == scanScope){
                jump++;

                // update 4 to scanscope
                scanScope = maxJumpDist;

                if(scanScope > target){
                    break;
                }
            }
        }
        return jump;
    }
}
// @lc code=end

