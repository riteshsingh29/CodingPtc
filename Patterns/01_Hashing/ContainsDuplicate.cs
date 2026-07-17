using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._01_Hashing
{
    public class ContainsDuplicate : IProblem
    {
        public void Run()
        {
            int[] nums = [1, 2, 4, 5, 6,2, 7, 8, 3, 234, 21345234, 5345, 634, 55];
            var result = Solution(nums);
            Console.WriteLine($"[{result}]");
        }
        public bool Solution(int[] num)
        {
            if(num!=null && num.Length != 0)
            {
                int current = 0;

                Dictionary<int,int> set = new();
                foreach(int n in num)
                {
                    if (set.ContainsKey(n))
                    {
                        return true;
                    }
                    else
                    {
                        set[n] = n;
                    }
                }
                return false;
            }
            return false;
        }
    }
}
