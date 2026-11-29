/*
 * @lc app=leetcode id=135 lang=csharp
 *
 * [135] Candy
 */

// @lc code=start
public class Solution {
    public int Candy(int[] ratings) {
        int[] Candy = new int[ratings.Count()];
        Array.Fill(Candy, 1);
        //[1,1,1,1,1]
        for(int i = 0; i < ratings.Count()-1; i++){
            if(ratings[i+1] > ratings[i]){
                Candy[i+1] = Math.Max(Candy[i] ,Candy[i+1]) + 1;
            }
        }
        //[1,2,1,1,1]
        for(int i = ratings.Count() - 1; i > 0; i--){
            if(ratings[i] < ratings[i-1]){
                if(Candy[i] >= Candy[i-1]){
                    Candy[i-1] = Math.Max(Candy[i] ,Candy[i-1]) + 1;
                }
                // else{
                //     Candy[i-1] = Math.Max(Candy[i] ,Candy[i-1]);
                // }
                
            }
        }
        //[1,2,1,2,1]
        return Candy.Sum();
    }
}
// @lc code=end

