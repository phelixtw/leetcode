/*
 * @lc app=leetcode id=274 lang=csharp
 *
 * [274] H-Index
 */

// @lc code=start
public class Solution {
    public int HIndex(int[] citations) {
        citations.Sort();
        int max_h = 0;

        for(int i = citations.Count() - 1; i >= 0; i-- ){
            if(max_h < citations[i]){
                max_h++;
            }else{
                return max_h;
            }
        }

        return max_h;



    }
}
// @lc code=end

