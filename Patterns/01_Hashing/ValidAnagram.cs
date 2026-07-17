using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace CodingPtc.Patterns._01_Hashing
{
    public class ValidAnagram : IProblem
    {
        public void Run()
        {
            string s = "silent";
            string t = "listdsen";
            var result = Solution(s, t);
            Console.WriteLine(result);
        }

        public bool Solution(string s,string t)
        {
            if(s.Length != t.Length)
            {
                return false;
            }
            Dictionary<char, int> freq = new();

            foreach (char ch in s)
            {
                if (freq.ContainsKey(ch))
                {
                    freq[ch]++;
                }
                else
                {
                    freq[ch] = 1;
                }
            }

            foreach(char ch in t)
            {
                if (!freq.ContainsKey(ch))
                {
                    return false;
                }
                
                freq[ch]--;
                
                if (freq[ch] < 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
