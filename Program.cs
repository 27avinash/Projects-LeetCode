using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace LeetCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var input = "MCMXCIV";
            var target = 6;
            var result = RomanToInt(input);
        }

        public static int[] TwoSum(int[] nums, int target)
        {
            var result = new int[2];
            Dictionary<int, int> otherNumber = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                int other = target - nums[i];
                if (otherNumber.TryGetValue(other, out int index))
                {
                    result[0] = index;
                    result[1] = i;
                    break;
                }
                else
                    otherNumber[nums[i]] = i;
            }
            return result;
        }

        public static bool IsPalindrome(int x)
        {

            var number = x.ToString();
            var reverse = new string(number.Reverse().ToArray());

            if (number == reverse)
                return true;

            return false;

        }

        public static int RomanToInt(string s)
        {
            if (s.Length == 0 || s.Length > 15)
                return 0;

            var array = s.ToCharArray();
            var result = new StringBuilder();
            var iteratorOnes = 0;
            var iteratorTens = 0;
            var iteratorHundreds = 0;
            var iteratorThousands = 0;

            for (int i = 0; i < array.Length; i++)
            {
                var current = array[i];
                var previous = (i - 1 < 0) ? ' ' : array[i - 1];

                if (current == 'V')
                {
                    if (previous == 'I')
                        iteratorOnes += 3;
                    else
                        iteratorOnes += 5;
                }
                else if (current == 'X')
                {
                    if (previous == 'I')
                        iteratorOnes += 8;
                    else
                        iteratorOnes += 10;
                }
                else if (current == 'I')
                {
                    iteratorOnes += 1;
                }
                else if (current == 'L')
                {
                    if (previous == 'X')
                        iteratorOnes += 30;
                    else
                        iteratorOnes += 50;
                }
                else if (current == 'C')
                {
                    if (previous == 'X')
                        iteratorOnes += 80;
                    else
                        iteratorOnes += 100;
                }
                else if (current == 'D')
                {
                    if (previous == 'C')
                        iteratorOnes += 300;
                    else
                        iteratorOnes += 500;
                }
                else if (current == 'M')
                {
                    if (previous == 'C')
                        iteratorOnes += 800;
                    else
                        iteratorOnes += 1000;
                }
            }

            return iteratorThousands + iteratorHundreds + iteratorTens + iteratorOnes;
        }
    }
}
