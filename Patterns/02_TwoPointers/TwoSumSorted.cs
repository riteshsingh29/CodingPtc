using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class TwoSumSorted : IProblem
    {
        public void Run()
        {
            int[] arr = [2, 7, 11, 15];
            int t = 9;
            var result = Solution(arr, t);
            Console.WriteLine($"[{result[0]},{result[1]}]");
        }
        public int[] Solution(int[] arr, int k)
        {
            int left = 0;
            int right = arr.Length - 1;

            while (left<right)
            {


                int sum = arr[left] + arr[right];

                if (sum == k)
                {
                    return new[] { left + 1, right + 1 };
                }
                else if (sum < k)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }
            return Array.Empty<int>();
        }
    }
}
