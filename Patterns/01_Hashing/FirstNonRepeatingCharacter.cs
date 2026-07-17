using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._01_Hashing
{
    public class FirstNonRepeatingCharacter : IProblem 
    {
        public void Run()
        {
            string s = "jhdfjahsdljfaldsbvvlsdjvbmsdnfjad";
            var result = Solution(s);
            Console.WriteLine(result);
        }
        public char Solution(string s)
        {
            Dictionary<char, int> freq = new();
            foreach(char ch in s)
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
            foreach(char ch in s)
            {
                if (freq[ch] == 1)
                {
                    return ch;
                }
            }
            return '\0';
        }
    }
}
