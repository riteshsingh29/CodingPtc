using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class SquaresofaSortedArray : IProblem
    {
        public void Run()
        {
            int[] nums = [-4, -1, 0, 3, 10];
            var res = Solution(nums);
            Console.WriteLine(String.Join(",", res));
        }
        public int sq(int num)
        {
            return num * num;
        }
        public List<int> Solution(int[] arr)
        {
            int left = 0;
            int right = arr.Length-1;
            List<int> res = new();
            while (left <= right)
            {
                int big = Math.Max(sq(arr[left]), sq(arr[right]));
                if(big== sq(arr[left]))
                {
                    left++;
                    res.Add(big);
                }else if(big == sq(arr[right]))
                {
                    right--;
                    res.Add(big);
                }
            }
            res.Reverse();
            return res;
        }
    }
}


//var employees = await _context.Persons.Orderby(e => e.id).Skip((Page - 1)* pagesize).take(pagesize).ToListAsync()