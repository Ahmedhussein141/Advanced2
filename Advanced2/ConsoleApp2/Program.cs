using System.Collections;

namespace ConsoleApp2
{
    internal class Program
    {
        #region Question 03

        static Queue<T> ReverseQueueUsingStack<T>(Queue<T> InputQueue)
        {
            Stack<T> TempStack = new Stack<T>();

            // Dequeue All Elements and Push them to STACK

            while (InputQueue.Count > 0)
            {
                TempStack.Push(InputQueue.Dequeue());
            }

            // Pop All Elements FromSTACK and Enqueue them back To The Queue

            while (TempStack.Count > 0)
            {
                InputQueue.Enqueue(TempStack.Pop());
            }

            return InputQueue;
        }

        #endregion

        #region Question 04

        static bool ArePair(char Open, char Close)
        {
            if (Open == '(' && Close == ')')
                return true;
            else if (Open == '{' && Close == '}')
                return true;
            else if (Open == '[' && Close == ']')
                return true;
            return false;
        }

        static bool AreBalanced(string Exp)
        {
            Stack<char> stack = new Stack<char>();

            int Length = Exp.Length;

            for (int i = 0; i < Length; i++)
            {
                if (Exp[i] == '(' || Exp[i] == '{' || Exp[i] == '[')
                    stack.Push(Exp[i]);
                else if (Exp[i] == ')' || Exp[i] == '}' || Exp[i] == ']')
                {
                    if (stack.Count == 0 || !ArePair(stack.Peek(), Exp[i]))
                        return false;
                    else
                        stack.Pop();
                }
            }

            return stack.Count == 0 ? true : false;
        }

        #endregion

        #region Question 05

        static int[] RemoveDuplicates(ref int[] array)
        {
            if (array.Length == 0)
                return array;

            Array.Sort(array);

            int[] tempArray = new int[array.Length];
            int Count = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (i == 0 || array[i] != array[i - 1])
                {
                    tempArray[Count] = array[i];
                    Count++;
                }
            }

            int[] resultArray = new int[Count];
            Array.Copy(tempArray, resultArray, Count);

            return resultArray;
        }

        static void RemoveDuplicatesV02<T>(ref T[] Array)
        {
            int n = Array.Length;

            HashSet<T> values = new HashSet<T>();

            for (int i = 0; i < n; i++)
            {
                values.Add(Array[i]);
            }

            Array = values.ToArray();

        }

        #endregion

        #region Question 06

        static void ReverseOddNumbers(ArrayList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if ((int?)list[i] % 2 != 0)
                    list.RemoveAt(i);
            }
        }

        #endregion

        #region Question 08

        static void SearchTargetInStack(Stack<int> stack, int target)
        {
            bool flag = false;
            int Count = 0;

            foreach (var item in stack)
            {
                if (item == target)
                {
                    flag = true;
                    break;
                }
                Count++;
            }

            if (flag)
                Console.WriteLine($"Target was found successfully and the count = {Count} ");
            else
                Console.WriteLine("Target Not Found");
        }

        #endregion

        #region Question 09

        static int[] Intersect(int[] nums1, int[] nums2)
        {

            // used Dictionary to Count Occurances Of Elements in num1 Array
            Dictionary<int, int> CountMap = new Dictionary<int, int>();

            foreach (int num in nums1)
            {
                if (CountMap.ContainsKey(num))
                    CountMap[num]++;
                else
                    CountMap[num] = 1;
            }

            List<int> Intersection = new List<int>();

            foreach (int num in nums2)
            {
                if (CountMap.ContainsKey(num) && CountMap[num] > 0)
                {
                    Intersection.Add(num);
                    CountMap[num]--;
                }
            }

            return Intersection.ToArray();
        }

        static int[] IntersectV02(int[] nums1, int[] nums2)
        {
            Array.Sort(nums1);
            Array.Sort(nums2);

            List<int> list = new List<int>();

            int X = 0, Y = 0;

            while (X < nums1.Length && Y < nums2.Length)
            {
                if (nums1[X] < nums2[Y])
                    X++;
                else if (nums1[X] > nums2[Y])
                    Y++;
                else
                {
                    list.Add(nums1[X]);
                    X++;
                    Y++;
                }
            }


            return list.ToArray();
        }

        #endregion

        #region Question 10

        static ArrayList FindSubArray(ArrayList arrayList, int targetSum)
        {
            ArrayList Result = new ArrayList();

            int sum = 0;
            int StartIndex = 0;

            for (int endIndex = 0; endIndex < arrayList.Count; endIndex++)
            {
                sum += (int)arrayList[endIndex];

                while (sum > targetSum && StartIndex <= endIndex)
                {
                    sum -= (int)arrayList[StartIndex];
                    StartIndex++;
                }

                if (sum == targetSum)
                {
                    Result = new ArrayList(arrayList.GetRange(StartIndex, endIndex - StartIndex + 1));
                    break;
                }

            }
            return Result;
        }

        #endregion

        #region Question 11

        static void ReverseKElements(Queue<int> queue, int K)
        {
            if (K <= 0 || K >= queue.Count)
                throw new ArgumentException("Invalid Value Of K, K Must Be Less Than Queue Size and Must Be Poistive");

            Stack<int> stack = new Stack<int>();

            // 1. Remove Elements i Want To Reverse and Store Them In STACK To Reverse Them

            for (int i = 0; i < K; i++)
            {
                stack.Push(queue.Dequeue());
            }

            // 2. Add The Reversed Itmes in The Queue at The End

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            // 3. Move The Remaining Elements in The Queue To The End

            for (int i = 0; i < queue.Count - K; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }


        }

        #endregion

        static void Main(string[] args)
        {
            #region Question 01

            // 1.Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.

            // Ex:
            // Input
            // 3 3               // Size of array , number of queries
            // 11 5 3            // Array 
            // 1                 // Query1
            // 5                 // Query2
            // 13                // Query 3
            // Output
            // 3                 // 11,5,3
            // 1                // 11
            // 0

            int Size, NumOfQuerries;

            do
            {
                Console.Write("Enter Size Of Array: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);

            do
            {
                Console.Write("Enter Size Of Number Of Querries: ");

            } while (!int.TryParse(Console.ReadLine(), out NumOfQuerries) || NumOfQuerries <= 0);

            int[] Numbers = new int[Size];

            Console.WriteLine("Enter Elements Of Array: ");

            for (int i = 0; i < Size; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Numbers[i]));
            }

            int[] Querries = new int[NumOfQuerries];

            Console.WriteLine("Enter Elements Of Queries: ");

            for (int i = 0; i < NumOfQuerries; i++)
            {
                do
                {
                    Console.Write($"Query {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Querries[i]));
            }

            Console.Clear();

            for (int i = 0; i < Querries.Length; i++)
            {
                int Count = 0;

                for (int j = 0; j < Numbers.Length; j++)
                {
                    if (Numbers[j] > Querries[i])
                        Count++;
                }

                Console.WriteLine($"Number Of elments greater Than ({Querries[i]} is {Count})");
            }




            #endregion

            #region Question 02
            // 2.Given a number N and an array of N numbers.Determine if it's palindrome or not.
            // Ex:
            // Input:
            // 5
            // 1 3 2 3 1
            // Output:
            // YES


            int Size;

            do
            {
                Console.Write("Enter Size Of Array: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            int[] Numbers = new int[Size];

            Console.WriteLine("Enter Elements Of Array: ");

            for (int i = 0; i < Size; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Numbers[i]));
            }

            Console.Clear();

            bool IsPalindrome = true;

            for (int i = 0; i < Numbers.Length / 2; i++)
            {
                if (Numbers[i] != Numbers[Numbers.Length - i - 1])
                {
                    IsPalindrome = false;
                    break;
                }
            }

            Console.WriteLine(IsPalindrome ? "YES" : "NO");

            #endregion

            #region Question 03

            // 3. Given a Queue, implement a function to reverse the elements of a queue using a stack.

            int Size, Element;

            do
            {
                Console.Write("Enter Size Of Queue: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            Queue<int> InputQueue = new Queue<int>();

            Console.WriteLine("Enter Elements Of Queue: ");

            for (int i = 0; i < Size; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Element));
                InputQueue.Enqueue(Element);
            }

            Console.Clear();

            foreach (int num in InputQueue)
                Console.WriteLine(num);

            Console.WriteLine("**************** QUEUE After Reversed ****************");

            ReverseQueueUsingStack(InputQueue);

            foreach (int num in InputQueue)
                Console.WriteLine(num);


            #endregion

            #region Question 04

            // 4.Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            // Ex:
            // Input:
            // [()] { }     // Output:
            // Balanced


            string Experssion;

            do
            {
                Console.WriteLine("Enter An Experssion ");
                Experssion = Console.ReadLine() ?? "";
            } while (string.IsNullOrWhiteSpace(Experssion));

            if (AreBalanced(Experssion))
                Console.WriteLine("Balanced");
            else
                Console.WriteLine("Not Balanced");


            #endregion

            #region Question 05

            // 5. Given an array, implement a function to remove duplicate elements from an array

            int Size;

            do
            {
                Console.Write("Enter Size Of Array: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            int[] Numbers = new int[Size];

            Console.WriteLine("Enter Elements Of Array: ");

            for (int i = 0; i < Size; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Numbers[i]));
            }

            Console.Clear();

            foreach (int num in Numbers)
                Console.WriteLine(num);

            Console.WriteLine("**************** After Removing Duplicates ****************");
            // int[] array =  RemoveDuplicates(ref Numbers);


            RemoveDuplicatesV02(ref Numbers);

            foreach (int num in Numbers)
                Console.WriteLine(num);


            #endregion

            #region Question 06

            //6.Given an array list , implement a function to remove all odd numbers from it.

            int Size, Element;

            do
            {
                Console.Write("Enter Size Of Array: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            ArrayList Numbers = new ArrayList();

            Console.WriteLine("Enter Elements Of Array: ");

            for (int i = 0; i < Size; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Element));
                Numbers.Add(Element);
            }

            Console.Clear();

            ReverseOddNumbers(Numbers);

            foreach (int num in Numbers)
                Console.WriteLine(num);

            #endregion

            #region Question 07
            // 7.Implement a queue that can hold different data types. 
            // And insert the following data:
            // queue.Enqueue(1)
            // queue.Enqueue(“Apple”)
            // queue.Enqueue(5.28)

            int Size;

            do
            {
                Console.Write("Enter Size Of Queue: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            Queue<object> queue = new Queue<object>();

            Console.WriteLine("Enter Elemnts Of Queue");

            for (int i = 0; i < Size; i++)
            {
                object Element;

                do
                {
                    Console.Write($"Element {i + 1}: ");
                    Element = Console.ReadLine() ?? "";

                } while (string.IsNullOrWhiteSpace((string)Element));
                queue.Enqueue(Element);
            }

            Console.Clear();

            foreach (object Element in queue)
                Console.WriteLine(Element);

            #endregion

            #region Question 08

            //8.Create a function that pushes a series of integers onto a stack.Then, search for a target integer in the stack.If the target is found, print a message indicating that the target was found how many elements were checked before finding the target(“Target was found successfully and the count = 5”).If the target is not found, print a message indicating that the target was not found(“Target was not found”).
            //Note : take the target as input from the user


            int Size, Element, Target;

            do
            {
                Console.Write("Enter Number Of Elements: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            Stack<int> stack = new Stack<int>();

            Console.WriteLine("Enter Elements Of STACK: ");

            for (int i = 0; i < Size; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Element));
                stack.Push(Element);
            }


            do
            {
                Console.Write("Enter The Target To Search For it in The STACK:  ");

            } while (!int.TryParse(Console.ReadLine(), out Target));

            Console.Clear();

            SearchTargetInStack(stack, Target);



            #endregion

            #region Question 09
            // 9. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            // Ex : 
            // Input :
            // 5 , 3
            // [1,2,3,4,4] , [10,4,4]
            // Output : 
            // [4,4]

            int Size01, Size02;

            do
            {
                Console.Write("Enter Size Of 1st Array: ");

            } while (!int.TryParse(Console.ReadLine(), out Size01) || Size01 <= 0);


            int[] Array01 = new int[Size01];

            Console.WriteLine("Enter Elements Of 1st Array: ");

            for (int i = 0; i < Size01; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Array01[i]));
            }

            do
            {
                Console.Write("Enter Size Of 2nd Array: ");

            } while (!int.TryParse(Console.ReadLine(), out Size02) || Size02 <= 0);


            int[] Array02 = new int[Size02];

            Console.WriteLine("Enter Elements Of 1st Array: ");

            for (int i = 0; i < Size02; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Array02[i]));
            }

            Console.Clear();

            //int[] Result = Intersect(Array01, Array02);
            int[] Result = IntersectV02(Array01, Array02);

            Console.WriteLine("Intersection Between the Two Arrays ");

            foreach (int num in Result)
                Console.Write(num + " ");

            Console.WriteLine();


            #endregion

            #region Question 10

            // 10.Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.
            // Ex:
            // Input:
            // [1, 2, 3, 7, 5]
            // 12
            // Output:
            // [2, 3, 7]



            int Size, Element, TargetSum;

            do
            {
                Console.Write("Enter Number Of Elemts: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            ArrayList Numbers = new ArrayList();

            Console.WriteLine("Enter Elements Of Array: ");

            for (int i = 0; i < Size; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Element));
                Numbers.Add(Element);
            }

            do
            {
                Console.Write("Enter The Target Sum: ");

            } while (!int.TryParse(Console.ReadLine(), out TargetSum));


            Console.Clear();

            ArrayList Result = FindSubArray(Numbers, TargetSum);

            Console.Write("The SubArray: ");
            foreach (int item in Result)
                Console.Write(item + " ");

            Console.WriteLine();

            #endregion

            #region Question 11

            // 11.Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order
            // Ex : 
            // Input:
            // [1, 2, 3, 4, 5]
            // K = 3
            // Output:
            // [3, 2, 1, 4, 5]

            int Size, Element, K;

            do
            {
                Console.Write("Enter Size Of Queue: ");

            } while (!int.TryParse(Console.ReadLine(), out Size) || Size <= 0);


            Queue<int> queue = new Queue<int>();

            Console.WriteLine("Enter Elements Of Queue: ");

            for (int i = 0; i < Size; i++)
            {
                do
                {
                    Console.Write($"Element {i + 1}: ");

                } while (!int.TryParse(Console.ReadLine(), out Element));
                queue.Enqueue(Element);
            }

            do
            {
                Console.Write("Enter The K Value: ");

            } while (!int.TryParse(Console.ReadLine(), out K));

            Console.Clear();

            ReverseKElements(queue, K);

            Console.Write($"Queue After Reversing First {K} Elements: ");
            foreach (int item in queue)
                Console.Write(item + " ");
            Console.WriteLine();

            #endregion
        }
    }
}
