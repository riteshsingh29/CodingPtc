using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class TwoSums : IProblem
    {
        public void Run()
        {
            int[] arr = [1, 2, 4, 5, 6, 7, 7, 8, 9, 9, 6, 5, 4, 3, 2, 2, 4];
            int t = 16;
            var res = Solution(arr,t);
            Console.WriteLine($"[{res[0]},{res[1]}]");
        }
        public int[] Solution(int[] arr, int target)
        {
            int left = 0;
            int right = arr.Length - 1;
            int sum = 0;
            Array.Sort(arr);
            while (left < right)
            {
                sum = arr[left] + arr[right];
                if (target == sum)
                {
                    return new[] { left, right }; 
                }else if(target < sum)
                {
                    right--;
                }else if(target> sum)
                {
                    left++;
                }
            }return Array.Empty<int>();
        }
    }
}
