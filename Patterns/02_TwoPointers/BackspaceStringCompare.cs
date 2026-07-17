using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace CodingPtc.Patterns._02_TwoPointers
{
    public class BackspaceStringCompare : IProblem
    {
        public void Run()
        {
            string s = "a#c";

            string t = "b";
            var res = Solution(s,t);
            Console.WriteLine(res);
        }
        public bool Solution(string s, string t)
        {
            int a = s.Length - 1;
            int b = t.Length - 1;
            while(a>=0 && b>= 0){
                char s1 = s[a];
                char s2 = t[b];
                if (a == 0 && b == 0)
                {
                    return true;
                }
                if (s1 == s2 && s1!='#')
                {
                    a--;
                    b--;
                }
                 if (s1 == '#')
                {
                    a = a - 2;
                }
                 if (s2 == '#')
                {
                    b = b - 2;
                }
                 if (s1 != s2)
                {
                    return false;
                }
            }
            
            
            {
                return false;
            }
        }
    }
}
