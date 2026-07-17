using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class ThreeSumTA : IProblem

    {
        public void Run()
        {
            int[] arr = [-4, -1, -1, 0, 1, 2];
            var res = Solution(arr);
            foreach (var triplet in res)
            {
                Console.WriteLine($"[{string.Join(", ", triplet)}]");
            }
        }
        public IList<IList<int>> Solution(int[] arr)
        {
            List<IList<int>> result = new();
            Array.Sort(arr);

            for (int i = 0; i < arr.Length - 2; i++)
            {
                // Skip duplicate first elements
                if (i > 0 && arr[i] == arr[i - 1])
                    continue;

                int left = i + 1;
                int right = arr.Length - 1;

                while (left < right)
                {
                    int sum = arr[i] + arr[left] + arr[right];

                    if (sum == 0)
                    {
                        result.Add(new List<int> { arr[i], arr[left], arr[right] });

                        left++;
                        right--;

                        // Skip duplicate left values
                        while (left < right && arr[left] == arr[left - 1])
                            left++;

                        // Skip duplicate right values
                        while (left < right && arr[right] == arr[right + 1])
                            right--;
                    }
                    else if (sum < 0)
                    {
                        left++;
                    }
                    else
                    {
                        right--;
                    }
                }
            }

            return result;
        }
    }
}
