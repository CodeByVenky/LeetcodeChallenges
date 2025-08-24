public class Solution {
    public int LongestSubarray(int[] nums) {
        int maxLen = 0;
        int left = 0;  
        int right = 0; 
        bool zeroFound = false;

        for (int i = 0; i < nums.Length; i++) {
            if (nums[i] == 1) {
                right++;
            } else {
                maxLen = Math.Max(maxLen, left + right);
                left = right;
                right = 0;
                zeroFound = true;
            }
        }

        maxLen = Math.Max(maxLen, left + right);
        return zeroFound ? maxLen : nums.Length - 1;
    }
}
