using System;
using static System.Console;

namespace HW_03_2
{
    public interface ILogger
    {
        void Event(string message);
        void Error(string message);
    }
    public class Logger : ILogger
    {
        public void Error(string message)
        {
            BackgroundColor = ConsoleColor.Red;
            WriteLine(message);
        }

        public void Event(string message)
        {
            BackgroundColor = ConsoleColor.Blue;
            WriteLine(message);
        }
    }
}
