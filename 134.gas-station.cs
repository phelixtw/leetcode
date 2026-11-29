/*
 * @lc app=leetcode id=134 lang=csharp
 *
 * [134] Gas Station
 */

// @lc code=start
public class Solution {
    public int CanCompleteCircuit(int[] gas, int[] cost) {
        int journeyStep = gas.Count();
        int currentTank = 0;
        int netTank = 0;
        int startStation = 0;
        int totalTank = 0;
        for(int i = 0; i < journeyStep; i++){

            netTank = gas[i] - cost[i];
            currentTank += netTank;
            totalTank += netTank;
            if(currentTank < 0){
                startStation = i+1;
                currentTank = 0;
            }

        }
        return totalTank >= 0 ? startStation : -1 ;
    }
}
// @lc code=end

