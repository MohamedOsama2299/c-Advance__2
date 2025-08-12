using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using System.Security.Cryptography;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_Advance__2
{


    internal class Program
    {
        static void ReverseQueue(Queue<int> queue)
        {
            Stack<int> stack = new Stack<int>();
            while (queue.Count > 0)
            {
                stack.Push(queue.Dequeue());
            }
            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
        }
        static void Main(string[] args)
        {
            #region EX1
            //            Given an array consists of numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
            // Ex:
            //Input
            //3 3   //Size of array , number of queries
            //11 5 3 //Array 
            //1 //Query1
            //5  //Query2
            //13 //Query 3
            //Output
            //3  //11,5,3
            //1     11
            //0

            //List<int> arr = new List<int>();
            //List<int> list1 = new List<int> { 11, 5, 3, 7 };
            //List<int> list2 = new List<int> { 6 };
            //GraterThan g1 = new GraterThan(list1);
            //GraterThan g2 = new GraterThan(list2);
            //int result = g1.CompareTo(g2);
            //Console.WriteLine($"Number of elements in list1 greater than elements in list2 = {result}"); 
            #endregion


            #region ex2
            //ex2
            //2.Given a number N and an array of N numbers.Determine if it's palindrome or not.
            //Ex:
            // Input:
            //5
            //1 3 2 3 1
            //Output:
            //YES
            //int[] arr = new int[] { 1, 3, 2, 3, 1 };
            //bool isPalindrome = true;
            //for (int i = 0; i < arr.Length / 2; i++)
            //{
            //    if (arr[i] != arr[arr.Length - 1 - i])
            //    {
            //        isPalindrome = false;
            //        break;
            //    }
            //}
            //if (isPalindrome) { 
            //    Console.WriteLine("Yes");
            //}
            //else
            //{
            //    Console.WriteLine("No");
            //} 
            #endregion


            #region EX3
            //3. Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //queue.Enqueue(5);
            //Console.WriteLine("Original Queue: " + string.Join(", ", queue));
            //ReverseQueue(queue);
            //Console.WriteLine("Reversed Queue: " + string.Join(", ", queue));

            #endregion

            #region EX4
            //   4.Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            //Ex:
            //        Input:
            //            [()] { }
            //        Output:
            //            Balanced 
            #endregion

            #region EX5
            //5. Given an array, implement a function to remove duplicate elements from an array.
            //List<int> arr = new List<int> { 1, 2, 3, 4, 5, 6, 7, 7, 6, 3, 2, 1 };
            //List<int> unique = new List<int>();

            //foreach (int num in arr)
            //{
            //    if (!unique.Contains(num))
            //    {
            //        unique.Add(num);
            //        Console.Write(num);
            //    }
            //} 
            #endregion

            #region EX6
            ////6.Given an array list , implement a function to remove all odd numbers from it.
            //List<int> arr = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //List<int> evenNumbers = new List<int>();
            //foreach (int num in arr)
            //{
            //    if (num % 2 == 0)
            //    {
            //        evenNumbers.Add(num);
            //    }
            //}

            //foreach (int num in evenNumbers)
            //{
            //    Console.Write(num + " ");
            //}

            #endregion

            #region EX7

            //            7.Implement a queue that can hold different data types. 
            //And insert the following data:
            //            queue.Enqueue(1)
            //queue.Enqueue(“Apple”)
            //queue.Enqueue(5.28)

            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);          
            //queue.Enqueue("Apple");   
            //queue.Enqueue(5.28);       
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion


            #region EX8
            //8.Create a function that pushes a series of integers onto a stack.Then, search for a target integer in the stack.If the target is found, print a message indicating that the target was found how many elements were checked before finding the target(“Target was found successfully and the count = 5”).If the target is not found, print a message indicating that the target was not found(“Target was not found”).
            //Stack<int> stack = new Stack<int>();
            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);
            //stack.Push(4);
            //stack.Push(5);
            //stack.Push(6);
            //int target = 30;
            //int count = 0;
            //bool found = false;
            //foreach (var item in stack)
            //{
            //    count++;
            //    if (item.Equals(target))
            //    {
            //        found = true;
            //        Console.WriteLine($"Target was found successfully and the count = {count}");
            //        break;
            //    }
            //}
            //if (!found)
            //{
            //    Console.WriteLine("Target was not found");
            //} 
            #endregion

            #region EX9
            //. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            //Ex : 
            //Input :
            //5 , 3
            //[1,2,3,4,4] , [10,4,4]
            //Output : 
            //[4,4]
            //. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            //Ex : 
            //Input :
            //5 , 3
            //[1,2,3,4,4] , [10,4,4]
            //Output : 
            //[4,4] 
            #endregion


            #region EX10
            //            10.Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.
            //Ex:
            //        Input:
            //        [1, 2, 3, 7, 5]
            //12
            //Output:
            //[2, 3, 7]

            //    ArrayList arr = new ArrayList() { 1, 2, 3, 7, 5 };
            //    int target = 12;

            //    bool found = false;

            //    for (int start = 0; start < arr.Count; start++)
            //    {
            //        int sum = 0;
            //        for (int end = start; end < arr.Count; end++)
            //        {
            //            sum += (int)arr[end];
            //            if (sum == target)
            //            {
            //                Console.WriteLine($"Sub list found from index {start} to {end}");
            //                found = true;
            //                break;
            //            }
            //        }
            //        if (found) break;
            //    }

            //    if (!found)
            //        Console.WriteLine("No sub list with the target sum found");
            //} 
            #endregion


            #region ex11
            //            11.Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order
            //Ex : 
            //Input:
            //[1, 2, 3, 4, 5]
            //K = 3
            //Output:
            //[3, 2, 1, 4, 5]

            #endregion

        }
    }
}
