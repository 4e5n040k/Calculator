using CalculatorLib;
using System;

namespace CalculatorProject
{
    public class App
    {
        private readonly Calculator calculator = new Calculator();
        private double value = 0;
        private bool hasValue = false;
        private bool chainMode = true; // режим цепочки операций

        public void Run()
        {
            Console.WriteLine("Консольный калькулятор");
            Console.WriteLine("Введите 'exit' для выхода");
            Console.WriteLine("Введите 'clear' для сброса результата");

            while (true)
            {
                if (!chainMode || !hasValue)
                {
                    Console.Write("\nВведите первое число: ");
                    string input = Console.ReadLine() ?? "";
                    if (Validator.IsExit(input)) break;
                    if (Validator.IsClear(input))
                    {
                        hasValue = false;
                        Console.WriteLine("Результат сброшен.");
                        continue;
                    }

                    if (!Validator.TryParseNumber(input, out value))
                    {
                        Console.WriteLine("Ошибка: введено не число!");
                        continue;
                    }
                    hasValue = true;
                }

                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. +");
                Console.WriteLine("2. -");
                Console.WriteLine("3. *");
                Console.WriteLine("4. /");
                Console.WriteLine("5. ^");
                Console.WriteLine("6. %");
                Console.WriteLine("7. √");
                Console.WriteLine("8. =");

                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine() ?? "";
                if (Validator.IsExit(choice)) break;
                if (Validator.IsClear(choice))
                {
                    hasValue = false;
                    Console.WriteLine("Результат сброшен.");
                    continue;
                }

                if (!Validator.IsValidOperation(choice))
                {
                    Console.WriteLine("Ошибка: неизвестная операция!");
                    continue;
                }

                if (choice == "7")
                {
                    if (!Validator.CanSqrt(value))
                    {
                        Console.WriteLine("Ошибка: нельзя извлечь корень из отрицательного числа!");
                        continue;
                    }
                    value = calculator.Sqrt(value);
                    Console.WriteLine($"Результат: {value}");
                    if (!chainMode) hasValue = false;
                    continue;
                }

                if (choice == "8")
                {
                    Console.WriteLine($"Результат: {value}");
                    if (!chainMode) hasValue = false;
                    continue;
                }

                Console.Write("Введите второе число: ");
                string input2 = Console.ReadLine() ?? "";
                if (!Validator.TryParseNumber(input2, out double num2))
                {
                    Console.WriteLine("Ошибка: введено не число!");
                    continue;
                }

                switch (choice)
                {
                    case "1": value = calculator.Add(value, num2); break;
                    case "2": value = calculator.Subtract(value, num2); break;
                    case "3": value = calculator.Multiply(value, num2); break;
                    case "4":
                        if (!Validator.CanDivide(num2))
                        {
                            Console.WriteLine("Ошибка: деление на ноль!");
                            continue;
                        }
                        value = calculator.Divide(value, num2);
                        break;
                    case "5": value = calculator.Power(value, num2); break;
                    case "6": value = calculator.Mod(value, num2); break;
                }

                Console.WriteLine($"Результат: {value}");
                if (!chainMode) hasValue = false;
            }

            Console.WriteLine("Выход из программы...");
        }

        public static void Main()
        {
            var app = new App();
            app.Run();
        }
    }
}
