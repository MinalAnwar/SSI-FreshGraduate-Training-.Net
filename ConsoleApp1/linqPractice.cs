using System;
using System.Collections.Generic;
using System.Linq;


namespace Practice
{
    public static class linqPractice
    {
        public static void printResult(IEnumerable<int> result)
        {
            foreach (var item in result)
            {
                Console.WriteLine(item.ToString());
            }
        }
        public static void getFilteredNum(List<int> numbers)
        {
            /**
            var result = from n in numbers            
                         where n > 3
                         select n;
            **/
            var result = numbers.Where(n => n > 3).Select(n => n);
            printResult(result);
        }

        public static void getGroupedNumber(List<int> numbers)
        {
            var grouped = numbers.GroupBy(n => n % 2 == 0 ? "Even" : "Odd");

            foreach (var group in grouped)
            {
                Console.WriteLine(group.Key);
                foreach (var num in group)
                {
                    Console.WriteLine(num);
                }
            }
        }

        public static void getorderedNum(List<int> numbers)
        {
            var result = numbers.OrderBy(n => n);
            printResult(result);
        }
        public static void getOrderByDescending(List<int> numbers)
        {
            var result = numbers.OrderByDescending(n => n);
            printResult(result);
        }

        public static void getFirstOrDefault(List<int> numbers)
        {
            //give first element that match the condition or sent back default one 
            Console.WriteLine($"{numbers.FirstOrDefault(n => n > 3)}");
        }

        public static void getAny(List<int> numbers)
        {
            //Returns true false on basis of if condition meets 
            Console.WriteLine($"{numbers.Any(n => n > 3)}");
        }

        public static void getCount(List<int> numbers)
        {
            //Returns number of elements on basis of if condition meets if not condition written simple return count
            Console.WriteLine($"{numbers.Count(n => n > 3)}");
        }

        public static void getDistinct(List<int> numbers)
        {
            //Returns unique elements
            var result = numbers.Distinct();
            printResult(result);
        }
        

    }
}