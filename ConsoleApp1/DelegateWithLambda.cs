using System;
namespace Practice
{
public static class DelegateWithLambda
    {
        public delegate void GreetDelegate(String name);
        internal static void Greetings()
        {
            GreetDelegate greet = (name) => Console.WriteLine("Hello " + name + "From Lambda Delegate");
            greet("Minal");


        }
    }
}