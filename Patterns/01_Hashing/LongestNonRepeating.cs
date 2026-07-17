using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._01_Hashing
{
    public class LongestNonRepeating:IProblem
    {
        public void Run()
        {
            int[] input = [1,2,3,4,5,57,64,32,4,65,76,87,45];
            var result = Solution(input);
            Console.WriteLine(result);
        }
        public int Solution(int[] Input)
        {
            int maxlength = 0;

            if (Input != null || Input.Length > 0)
            {
                HashSet<int> set = new(Input);

                foreach(int num in set)
                {
                    if (!set.Contains(num - 1))
                    {
                        int current = num;
                        int currentlength = 1;


                        while (set.Contains(current + 1))
                        {
                            currentlength++;
                            current++;
                        }

                        maxlength = Math.Max(currentlength, maxlength);
                    }
                }

            }
            return maxlength;
        }
    }
}
