namespace ZAdachaPolindrom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            bool isPalindrome = IsPalindrome(input);
            Console.WriteLine(isPalindrome);
        }

        static bool IsPalindrome(string text)
        {
            string reversed = string.Concat(text.Reverse());
            return text == reversed;

            //int length = text.Length;

            //for (int i = 0; i < length / 2; i++)
            //{
            //    if (text[i] != text[length - 1 - i])
            //    {
            //        return false;
            //    }
            //}

            //return true;
        }
    }
}
