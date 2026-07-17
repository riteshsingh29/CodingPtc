using CodingPractice.Common;

namespace CodingPractice.Patterns.Hashing;

public class TwoSum : IProblem
{
    public void Run()
    {
        int[] num = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
        int target = 9;
        var result = Solution(num, target);
        Console.WriteLine($"[{result[0]}, {result[1]}]");

    }
    public int[] Solution(int[] nums, int target)
    {
        Dictionary<int, int> map = new();
        for (int i = 0; i < nums.Length; i++)
        {
            var complement = target - nums[i];
            if (map.ContainsKey(complement))
            {
                return new[] { map[complement], i };
            }
            map[nums[i]] = i;

        }
        return Array.Empty<int>();


    }
}