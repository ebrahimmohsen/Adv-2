
namespace Adv_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X
            void CountGreaterThanX()
            {
                int[] array = { 11, 5, 3 };
                int[] queries = { 1, 5, 13 };

                foreach (int x in queries)
                {
                    int count = array.Count(n => n > x);
                    Console.WriteLine(count);
                }
            }

            #endregion

            #region Q2 Given a number N and an array of N numbers. Determine if it's palindrome or not.
            bool IsPalindrome(int[] arr)
            {
                for (int i = 0; i < arr.Length / 2; i++)
                    if (arr[i] != arr[arr.Length - 1 - i]) return false;
                return true;
            }

            #endregion


        }
    }
}
