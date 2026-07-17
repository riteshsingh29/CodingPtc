using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class MoveZeroes : IProblem
    {
        public void Run()
        {
            int[] arr = [0, 1, 0, 3, 12];
            var res = Solution(arr);
            Console.WriteLine($"[{string.Join(", ", arr)}]");
        }
        public int[] Solution(int[] arr)
        {

            int write = 0;

            for (int read = 0; read < arr.Length; read++)
            {
                if (arr[read] != 0)
                {
                    arr[write] = arr[read];
                    write++;
                }
            }

            while (write < arr.Length)
            {
                arr[write] = 0;
                write++;
            }

            return arr;
        }
    }
}
