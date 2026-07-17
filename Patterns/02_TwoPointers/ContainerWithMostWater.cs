using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class ContainerWithMostWater : IProblem
    {
        public void Run()
        {
            int[] height = [1, 8, 6, 2, 5, 4, 8, 3, 7];
            var res = Solution(height);
            Console.WriteLine($"the max area is : {res}");
        }
        public int Solution(int[] ht)
        {
            int left = 0;
            int right = ht.Length - 1;
            int maxArea = 0;

            while (left < right)
            {
                int currentArea = (right - left) * Math.Min(ht[left], ht[right]);
                maxArea = Math.Max(maxArea, currentArea);

                if (ht[left] < ht[right])
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }

            return maxArea;
        }
    }
}
