using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class TrappingRainWaterTA : IProblem
    {
        public void Run()
        {
            int[] height = [0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1];
            var res = Solution(height);
            Console.WriteLine(res);
        }
        public int Solution(int[] heights)
        {
            int i = 0;
            int watersum = 0;

            while (i < heights.Length)
            {
                int left = 0;
                int right = i;
                int leftmax = 0;
                int rightmax = i;

                // Find max on left side: 0 -> i
                while (left <= i)
                {
                    if (heights[left] > heights[leftmax])
                    {
                        leftmax = left;
                    }
                    left++;
                }

                // Find max on right side: i -> end
                while (right < heights.Length)
                {
                    if (heights[right] > heights[rightmax])
                    {
                        rightmax = right;
                    }
                    right++;
                }

                int temp = Math.Min(heights[leftmax], heights[rightmax]) - heights[i];

                if (temp > 0)
                {
                    watersum += temp;
                }

                i++;
            }

            return watersum;
        }
    }
}
