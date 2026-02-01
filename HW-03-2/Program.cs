using System;
using static System.Console;

namespace HW_03_2
{
    class Program
    {
        private static ILogger? Logger { get; set; }
        static void Main(string[] args)
        {
            Logger = new Logger();
            var calculator = new Calculator();
            try
            {
                Write("Укажите первое целое число: ");
                string inputA = ReadLine();
                if (!int.TryParse(inputA, out int NumberOne))  // проверяем корректность ввода иначе выбрасываем ошибку
                {
                    throw new FormatException("Неверный формат первого числа.");
                }

                Write("Укажите второе целое число: ");
                string inputB = ReadLine();
                if (!int.TryParse(inputB, out int NumberTwo)) // проверяем корректность ввода иначе выбрасываем ошибку
                {
                    throw new FormatException("Неверный формат второго числа.");
                }  
                int result = calculator.Sum(NumberOne, NumberTwo);
                Logger.Event(result.ToString());
            }
            catch (FormatException ex) // Исключение по формату (принимаем только целые чиста)
            {
                //WriteLine(ex.Message);
                Logger.Error(ex.Message);
            }
            finally
            {
                WriteLine("Завершение работы");
            }
        }
    }
}
