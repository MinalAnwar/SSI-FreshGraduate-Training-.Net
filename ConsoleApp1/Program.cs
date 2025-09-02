// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;


// lets write delegate 
namespace Practice {
        public class Program
        {
            // Delegate declaration
        public delegate void ConsoleDelegate(string name);


        // Method that matches the delegate signature so that it can point to it 
        static void WriteOnConsole(string name)
        {
            Console.WriteLine($"Writing passed name in function {name}");
        }

        // Method that takes a delegate as an argument to call it through pointer
        static void CallingFunction(ConsoleDelegate console, string name)
        {
            console(name);  // Invoking the delegate
        }
        public static void Main(string[] args)
        {
            Console.WriteLine("lets make delegate");
            // Creating the delegate and calling the function can pass this delagate anywhere and then 
            //that will be like method passing in js 
            ConsoleDelegate consoleDelegate = new ConsoleDelegate(WriteOnConsole);
            CallingFunction(consoleDelegate, "Minal");
            DelegateWithLambda.Greetings();

            //calling the linq funtions
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 4, 3, 2, 1 };

            Console.WriteLine("Filtered Numbers (greater than 3):");
            linqPractice.getFilteredNum(numbers);  

            Console.WriteLine("\nGrouped Numbers (Even and Odd):");
            linqPractice.getGroupedNumber(numbers); 

            Console.WriteLine("\nOrdered Numbers (Ascending):");
            linqPractice.getorderedNum(numbers);

            Console.WriteLine("\nOrdered Numbers (Descending):");
            linqPractice.getOrderByDescending(numbers);  

            Console.WriteLine("\nFirst Element (greater than 3):");
            linqPractice.getFirstOrDefault(numbers); 

            Console.WriteLine("\nAny Element (greater than 3):");
            linqPractice.getAny(numbers);

            Console.WriteLine("\nCount of Numbers (greater than 3):");
            linqPractice.getCount(numbers);  

            Console.WriteLine("\nDistinct Numbers:");
            linqPractice.getDistinct(numbers);  

        }
    }
 }





 