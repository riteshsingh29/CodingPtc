using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class RemoveDuplicateSorted :IProblem
    {
        public void Run()
        {
            int[] arr = [1, 2, 2, 3, 3, 4, 4, 4, 4, 5, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9];
            var res = Solution(arr);
            Console.WriteLine($"Updated Array = [{String.Join(",",arr.Take(res))}]");
        }
        public int Solution(int[] nums)
        {
            int current = 0;
            int unique = 1;
            while (unique < nums.Length)
            {
                if (nums[current] != nums[unique])
                {
                    current++;
                    nums[current] = nums[unique];
                }
                unique++;
            }
            return current+1 ;
        }
    }
}
