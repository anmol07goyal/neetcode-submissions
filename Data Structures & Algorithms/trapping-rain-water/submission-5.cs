public class Solution {
    public int Trap(int[] height) {
        int total = 0;
        int leftMax = 0, rightMax = 0;
        int l = 0, r = height.Length - 1;
        while (l < r) {
            if (height[l] <= height[r]) {
                if (leftMax < height[l])
                    leftMax = height[l];
                else
                    total += leftMax - height[l];
                l++;
            } else {
                if (rightMax < height[r])
                    rightMax = height[r];
                else
                    total += rightMax - height[r];
                r--;
            }
        }
        return total;
    }
}