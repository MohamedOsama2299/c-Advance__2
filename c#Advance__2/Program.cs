using System.Collections;
using System.Collections.Generic;

namespace c_Advance__2
{
    internal class Program
    {
        public static void PrintArrayList(ArrayList arrayList)
        {
            Console.WriteLine();
            foreach (var item in arrayList) 
            {
                Console.WriteLine($"items {item}");
            }
            Console.WriteLine();
        }

        public static int SumArrayList(ArrayList list)
        {
            int Sum= 0;
            if(list is not null)
            {
                for (int i = 0; i < list.Count; i++) 
                {
                    Sum += (int)list[i];
                }
            }
            return Sum;
        }

        public static void PrintList<T>(List<T>values) 
        {
            foreach (var item in values) 
            {
                Console.Write($"{item}");
            }
            Console.WriteLine();
        }

        public static void printLinkedList(LinkedList<int>linked)
        {
            Console.Write("Null");
            foreach (var item in linked)
            {
                Console.Write($"<--{item}-->");
            }
            Console.WriteLine("Null");
            Console.WriteLine();
        }


        public static void printStack(Queue<int>stack)
        {
            Console.Write("Null");
            foreach (var item in stack)
            {
                Console.Write($"<--{item}-->");
            }
            Console.WriteLine("Null");
            Console.WriteLine();
        }

        public static void printQueue(Queue<int> queue)
        {
            Console.Write("Null");
            foreach (var item in queue)
            {
                Console.Write($"<--{item}-->");
            }
            Console.WriteLine("Null");
            Console.WriteLine();
        }
        static void Main()
        {
            #region what is Collections?  
            //collection : Built-in DS In c#
            //Array : Container
            // Collection in c# 
            //lists
            //Hastables



            //Generic -- non-generic 
            //Lists 
            //non-generic lists: ArrayLists-Static-Queue
            //generis :List,LinkedList,Static-Queue


            //Hastables
            //non-generic : Hashtable,
            //generic : Dictionary, SortedDictionary 
            #endregion

            #region Non Genaric Lists : ArrayList
            ////List 
            ////non-genaric  List :ArrayList

            ////ArrayList Like Array
            ////Array Based
            ////Index
            //// Array Indexed Collection :Fixed Size
            //// ArrayList Indexed Collection :Dynamic Size

            //////index : 0 1 2 3 4 5
            /////items :4 5 6 7 8 1 
            /////size 6
            ///// Arr[1]--->5

            ////int[] numbers = {9,8,7,6,1,2,3,4,5 };
            ////Console.WriteLine(numbers[1]);
            ////numbers[1] = 12;
            ////Console.WriteLine(numbers[1]);

            ////ArrayList list = new ArrayList(capacity: 6) ;
            ////Console.WriteLine($"Count:{ list.Count}   Capacity: {list.Capacity}  ");
            ////list.Add(5);
            ////list.Add(5);
            ////list.Add(5);
            ////list.Add(5);
            ////list.Add(5);
            ////list.Add(5);
            ////list.Add(5);
            ////list.Add(5);
            ////list.Add(5);
            ////Console.WriteLine($"Count:{list.Count}   Capacity: {list.Capacity}  ");
            //////Console.WriteLine($"Count:{list.Count}   Capacity: {list.Capacity}  ");

            //ArrayList list = new ArrayList();
            //////    list.Add(1);
            //////Console.WriteLine($"Count:{list.Count}   Capacity: {list.Capacity}  ");
            //list.Add(2);
            //list.Add(3);
            //list.Add(4);
            ////////Console.WriteLine($"Count:{list.Count}   Capacity: {list.Capacity}  ");
            ////////list.Add(5);
            ////////Console.WriteLine($"Count:{list.Count}   Capacity: {list.Capacity}  ");
            ////////list.Add(6);
            ////////list.Add(7);
            ////////list.Add(8);
            ////////list.Add(9);
            ////////Console.WriteLine($"Count:{list.Count}   Capacity: {list.Capacity}  ");
            ////ArrayList list = new ArrayList();
            //////Console.WriteLine(list.IsReadOnly);
            //////            //Console.WriteLine(list.IsFixedSize);
            //////            //Console.WriteLine(list[5]);
            ////list.AddRange(new ArrayList() { 5, 2, 3, 4, 5 });
            ////PrintArrayList(list);

            ////     Employee e1 = new Employee() {id=1,Name="Mohamed",Salary=12000,Age=25 }; 
            ////     Employee e2 = new Employee() {id=2,Name="Ahmed",Salary=13000,Age=28 };  
            ////     Employee e3 = new Employee() {id=3,Name="Mona",Salary=11000,Age=21 };
            ////     Employee e4 = new Employee() { id=4, Name = "Aymen", Salary = 10000, Age= 19 };
            ////     ArrayList list = new ArrayList();
            ////     list.AddRange(new Employee[] {e1,e2,e3,e4});
            ////int index=     list.BinarySearch(e2);
            ////     Console.WriteLine($"index{index}");
            ////     foreach (Employee item in list)
            ////     {
            ////         Console.WriteLine(item);
            ////     }    
            //int[] arr = new int[4];
            //list.CopyTo(arr);
            //foreach(int i in arr)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion

            #region Problem of non Genaric Lists[Array Lists]
            //ArrayList list = new ArrayList();
            //list.Add(1);
            //list.Add(2);
            //list.Add(3);
            //list.Add(4);
            //list.Add(5);
            //list.Add("Hello World");
            //int sum = SumArrayList(list);
            //Console.WriteLine(sum); 
            #endregion


            #region Genaric lists :List
            //Genaric Lists : Lists
            // Lists :Vertion Genaric of ArrayList
            //List like ArrayList Like Array :Genaric Dynamic Size
            //List<int> list = new List<int>(new int[]
            ////{
            ////    1, 2, 3, 4, 5, 6, 7, 8, 9,
            ////});
            //  List<int> list = new List<int>();
            //  list.Add(1);
            //  list.Add(2);
            //  list.Add(3);
            //  list.Add(4);
            //  list.Add(5);
            //  //list.Add("Hello World"); //Compiler
            //PrintList(list);
            //  list.AddRange(new List<int> {10,2,0,30,4,40,50,60});
            //  list.AsReadOnly();


            //  int index = list.BinarySearch(5);
            //  Console.WriteLine(index);

            //    Employee e1 = new Employee() { id = 1, Name = "Mohamed", Salary = 12000, Age = 25 };
            //    Employee e2 = new Employee() { id = 2, Name = "Ahmed", Salary = 13000, Age = 28 };
            //    Employee e3 = new Employee() { id = 3, Name = "Mona", Salary = 11000, Age = 21 };
            //    Employee e4 = new Employee() { id = 4, Name = "Aymen", Salary = 10000, Age = 19 };
            //    List<Employee> list = new List<Employee>();
            //int i = list.BinarySearch(e1, new EmployeeCompareName());
            //Console.WriteLine(i); 
            #endregion

            #region GenaricLists:LinkedList
            //GenaricLists:LinkedList

            LinkedList<int> linkedList = new LinkedList<int>();
            linkedList.AddFirst(5);
            linkedList.AddFirst(2);
            linkedList.AddFirst(3);
            linkedList.AddLast(4);

            printLinkedList(linkedList);
            #endregion


            #region Genaric List :STACK
            //Genaric List :STACK
            //Stack<int> stack = new Stack<int>();
            //stack.Push(5);
            //stack.Push(6);
            //stack.Push(4);
            //stack.Push(3);
            //stack.Push(2);
            ////int top= stack.Pop();
            ////Console.WriteLine(top);
            ////int top = stack.Peek();
            ////Console.WriteLine(top); 
            #endregion


            //Genaric List :Queue
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(5);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Enqueue(4);
            printQueue(queue);
            queue.Dequeue();
            printQueue(queue);

        }
    }
}
