using System;

namespace LearnCSharp10.Task1
{
    public class Task1
    {
        public void PrintMessage() 
        {
            Console.WriteLine("Hola desde consola");
            Console.WriteLine("Write your message:");
            string? userInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine($"This is your message: {userInput}");
            }
            else
            {
                Console.WriteLine("No message detected");
            }
        }
    }
}