using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._01_Hashing
{
    public class KMostFrequent : IProblem
    {
        public void Run()
        {
            int[] arr = [1, 1, 1, 2, 3, 3, 4, 2, 3, 3, 4, 4, 2, 3, 2, 3];
            int k = 4;
            var result = Solution(arr,k);
            Console.WriteLine($"The result is : [{string.Join(", ", result)}]");

        }
        public int[] Solution(int[] nums, int k)
        {
            Dictionary<int, int> freq = new();

            foreach(int n in nums)
            {
                if (freq.ContainsKey(n))
                {
                    freq[n] += 1;

                }
                else
                {
                    freq[n] = 1;

                }
            }
            var result = freq.OrderByDescending(x => x.Value).Take(k).Select(x=>x.Key).ToArray();
            return result;

        }
    }
}
