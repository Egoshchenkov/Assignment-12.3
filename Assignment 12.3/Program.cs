using System.Text;

namespace Assignment_12._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.

            string s = "abbaca";

            Console.WriteLine("Example 1: " + RemoveDuplicates(s));

            s = "azxxzy";

            Console.WriteLine("Example 2: " + RemoveDuplicates(s));
        }

        public static string RemoveDuplicates(string str1)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in str1)
            {
                if(stack.Count == 0 || stack.Peek() != c) stack.Push(c);
                else stack.Pop();
            }

            StringBuilder sb = new StringBuilder();

            var s = stack.Reverse();

            foreach (char c in s)
            {
                sb.Append(c);
            }

            return sb.ToString();
        }
    }
}
