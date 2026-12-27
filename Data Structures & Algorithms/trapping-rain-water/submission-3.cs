public class Solution {
    public int Trap(int[] height) {
        int lMax = 0, rMax = 0, total = 0;
        int l = 0, r = height.Length - 1;

        while (l < r) {
            if (height[l] <= height[r]) {
                if (height[l] < lMax)
                    total += lMax - height[l];
                else
                    lMax = height[l];
                l++;
            } else {
                if (height[r] < rMax)
                    total += rMax - height[r];
                else
                    rMax = height[r];
                r--;
            }
        }
        return total;
    }
}