namespace Pertama
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            var numbers = new List<int> { 1, 2, 3, 4, 5 };
            var target = 5;
            var answer = FindPairs(numbers, target);
            foreach (var pair in answer)
            {
                Console.WriteLine($"({pair.Item1}, {pair.Item2})");
            }
        }

        //public List<(int, int)> FindPairs(List<int> numbers, int target)
        //{
        //    var pairs = new List<(int, int)>();
        //    for (int i = 0; i < numbers.Count; i++)
        //    {
        //        for (int j = 0; j < numbers.Count; j++)
        //        {
        //            if (i != j && numbers[i] + numbers[j] == target)
        //            {
        //                pairs.Add((numbers[i], numbers[j]));
        //            }
        //        }
        //    }
        //    return pairs;
        //}

        // 1. Explain the main performance issue with this code.
        // Main perfomance issue with code above is the nested loop that we knew as O(n^2) time complexity, and the result time will increase as input size.

        // 2. Write an optimized version with better time complexity (without external libraries). 
        public static List<(int, int)> FindPairs(List<int> numbers, int target)
        {
            var pairs = new List<(int, int)>();
            var seen = new HashSet<int>();
            foreach(var num in numbers)
            {
                var numContain = target - num;
                if(seen.Contains(numContain))
                {
                    pairs.Add((numContain, num));
                }
                seen.Add(num);
            }
            return pairs;
        }

        // 3. Describe how your version avoids duplicate pairs such as (2,3) and (3,2). 
        // i have added var seen to store number that already proceed, then inside loop i check if the target - num value
        // is already exist in seen, if exist i will store the value inside var seen.
        // So variable seen is to store number that already processed.
    }
}
