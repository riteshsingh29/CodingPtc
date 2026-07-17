using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CodingPtc.Patterns._01_Hashing
{
    public class SubarraySumEqualsK : IProblem
    {
        public void Run()
        {
            int[] arr = [1, 1, 1, 2, 3, 3, 4, 2, 3, 3, 4, 4, 2, 3, 2, 3];
            int k = 3;
            var result = Solution(arr, k);
            Console.WriteLine(result);
        }
        public int Solution(int[] arr, int k)
        {
            Dictionary<int, int> prefixCount = new();
            prefixCount[0] = 1;
            int currentsum = 0;
            int count = 0;

            foreach(int num in arr)
            {
                currentsum += num;
                int needed = currentsum - k;
                if (prefixCount.ContainsKey(needed))
                {
                    count += prefixCount[needed];
                }

                if (prefixCount.ContainsKey(currentsum))
                {
                    prefixCount[currentsum]++;
                }
                else
                {
                    prefixCount[currentsum] = 1;
                }
            }
            return count;
        }
    }
}
