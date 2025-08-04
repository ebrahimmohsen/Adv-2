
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

            #region Q3 Given a Queue, implement a function to reverse the elements of a queue using a stack
            Queue<int> ReverseQueue(Queue<int> queue)
            {
                Stack<int> stack = new Stack<int>();
                while (queue.Count > 0) stack.Push(queue.Dequeue());
                while (stack.Count > 0) queue.Enqueue(stack.Pop());
                return queue;
            }

            #endregion


            #region Q4 Given a Stack, implement a function to check if a string of parentheses is balanced using a stack
            bool IsBalanced(string s)
            {
                Stack<char> stack = new Stack<char>();
                foreach (char c in s)
                {
                    if ("([{".Contains(c)) stack.Push(c);
                    else if (")]}".Contains(c))
                    {
                        if (stack.Count == 0) return false;
                        char top = stack.Pop();
                        if ((c == ')' && top != '(') ||
                            (c == ']' && top != '[') ||
                            (c == '}' && top != '{')) return false;
                    }
                }
                return stack.Count == 0;
            }

            #endregion

            #region Q5 Given an array, implement a function to remove duplicate elements from an array.
            int[] RemoveDuplicates(int[] arr)
            {
                return arr.Distinct().ToArray();
            }

            #endregion

            #region Q6 Given an array list , implement a function to remove all odd numbers from it
            int[] RemoveOdds(int[] arr)
            {
                return arr.Where(n => n % 2 == 0).ToArray();
            }

            #endregion

            #region Q7 
            Queue<object> mixedQueue = new Queue<object>();
            mixedQueue.Enqueue(1);
            mixedQueue.Enqueue("Apple");
            mixedQueue.Enqueue(5.28);
            #endregion

            #region Q8 Create a function that pushes a series of integers onto a stack. Then, search for a target integer in the stack. If the target is found, print a message indicating that the target was found how many elements were checked before finding the target (“Target was found successfully and the count = 5”). If the target is not found, print a message indicating that the target was not found(“Target was not found”).
            void SearchInStack(Stack<int> stack, int target)
            {
                int count = 0;
                Stack<int> temp = new Stack<int>();
                bool found = false;

                while (stack.Count > 0)
                {
                    int val = stack.Pop();
                    temp.Push(val);
                    count++;
                    if (val == target)
                    {
                        Console.WriteLine($"Target was found successfully and the count = {count}");
                        found = true;
                        break;
                    }
                }

                if (!found) Console.WriteLine("Target was not found");

                while (temp.Count > 0)
                    stack.Push(temp.Pop()); 
            }
            #endregion

            #region Q9 Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            List<int> FindIntersection(int[] a, int[] b)
            {
                Dictionary<int, int> dict = new Dictionary<int, int>();
                foreach (int num in a)
                {
                    if (!dict.ContainsKey(num)) dict[num] = 0;
                    dict[num]++;
                }

                List<int> result = new List<int>();
                foreach (int num in b)
                {
                    if (dict.ContainsKey(num) && dict[num] > 0)
                    {
                        result.Add(num);
                        dict[num]--;
                    }
                }
                return result;
            }
            #endregion

            #region Q10 Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target
            List<int> FindSublistWithSum(int[] arr, int target)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    int sum = 0;
                    List<int> sublist = new List<int>();
                    for (int j = i; j < arr.Length; j++)
                    {
                        sum += arr[j];
                        sublist.Add(arr[j]);
                        if (sum == target) return sublist;
                        if (sum > target) break;
                    }
                }
                return new List<int>(); // Not found
            }

            #endregion

            #region Q11 Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order
            Queue<int> ReverseFirstK(Queue<int> queue, int k)
            {
                Stack<int> stack = new Stack<int>();
                for (int i = 0; i < k; i++) stack.Push(queue.Dequeue());
                while (stack.Count > 0) queue.Enqueue(stack.Pop());
                int size = queue.Count;
                for (int i = 0; i < size - k; i++) queue.Enqueue(queue.Dequeue());
                return queue;
            }
            #endregion
        }
    }
}
