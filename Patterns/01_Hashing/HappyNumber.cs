using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._01_Hashing
{
    public class HappyNumber : IProblem
    {
        public void Run()
        {
            int n = 21;
            var result = Solution(n);
            Console.WriteLine($"Result = {result}");

        }
        public bool Solution(int n)
        {
            HashSet<int> set = new();
            bool isOne = false;

            while (!isOne)
            {
                int sum = 0;
                var arr = n.ToString().Select(c => c - '0').ToArray();
                foreach(int num in arr)
                {
                    sum += num * num;
                }
                if (sum == 1)
                {
                    isOne = true;
                    return true;
                }
                if (set.Contains(sum))
                {
                    return false;
                }
                else
                {
                    set.Add(sum);
                    Console.WriteLine(sum);
                    n = sum;
                }

            }
            return false;
        }
    }
}
