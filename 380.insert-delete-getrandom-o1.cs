/*
 * @lc app=leetcode id=380 lang=csharp
 *
 * [380] Insert Delete GetRandom O(1)
 */

// @lc code=start
public class RandomizedSet {

    HashSet<int> set = new HashSet<int>();
    public RandomizedSet() {

    }

    public bool Insert(int val) {
        if(set.Contains(val)) return false;
        set.Add(val);
        return true;
    }

    public bool Remove(int val) {
        if(!set.Contains(val)) return false;
        set.Remove(val);
        return true;
    }

    public int GetRandom() {
        int index = new Random().Next(0, set.Count());
        return set.ElementAt(index);
    }
}

/**
 * Your RandomizedSet object will be instantiated and called as such:
 * RandomizedSet obj = new RandomizedSet();
 * bool param_1 = obj.Insert(val);
 * bool param_2 = obj.Remove(val);
 * int param_3 = obj.GetRandom();
 */
// @lc code=end

