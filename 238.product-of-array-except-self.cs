/*
 * @lc app=leetcode id=238 lang=csharp
 *
 * [238] Product of Array Except Self
 */

// @lc code=start
public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        int[] left = new int[n];
        int[] right = new int[n];
        int[] ans = new int[n];

        // nums [1,2,3,4]
        // Left [1,1,2,6]
        var temp = 1;
        for(int i = 0; i < nums.Count(); i++){
            if(i == 0){
                left[i] = 1;
                continue;
            }
            temp = temp * nums[i-1];
            left[i] = temp;
        }

        // nums  [ 1,  2, 3, 4]
        // right [24, 12, 4, 1] // 右邊乘回來 -> index 大到小
        temp = 1;
        for (int i = nums.Count()-1; i >= 0; i--){
            if(i == nums.Count()-1){
                right[nums.Count()-1] = 1;
                continue;
            }
            temp = temp * nums[i+1]; // i 是當事人, i+1 是當事人右邊那個
            right[i] = temp;
        }

        for(int i = 0; i < left.Count(); i++ ){
            ans[i] = left[i] * right[i];
        }

        return ans;
    }
}
// @lc code=end

