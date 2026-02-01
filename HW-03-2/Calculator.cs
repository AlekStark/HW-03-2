using System;


namespace HW_03_2
{
    /// <summary>
    /// Интерфейс для калькулятора
    /// </summary>
    public interface ICalculator
    {
        int Sum(int a, int b);
    }
    /// <summary>
    /// Калькулятор на вход принимаем только целые числа (для добных нужно переделать на double)
    /// </summary>
    public class Calculator() : ICalculator
    {
        public int Sum(int a, int b)
        {
            return a + b;
        }
    }
}
