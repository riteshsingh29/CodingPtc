using CodingPractice.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodingPtc.Patterns._01_Hashing
{
    public class GroupAnagrams : IProblem
    {
        public void Run()
        {
            string[] s = ["eat", "tea", "tan", "ate", "nat", "bat"];
            var Result = Solution(s);
            foreach (var group in Result)
            {
                Console.Write("[ ");

                foreach (var word in group)
                {
                    Console.Write(word + " ");
                }

                Console.WriteLine("]");
            }

        }

        public IList<IList<String>> Solution(string[] s)
        {
            Dictionary<String, List<String>> map = new();
            foreach( string word in s)
            {
                char[] chars = word.ToCharArray();

                Array.Sort(chars);

                string key = new string(chars);

                if (!map.ContainsKey(key))
                {
                    map[key] = new List<string>();
                }
                map[key].Add(word);


            }
            return map.Values.Select(x => (IList<string>)x).ToList();

        }
    }
}
