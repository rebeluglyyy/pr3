using System;

class Calculator
{
    static void Main()
    {
        Calculate();
    }

    static void Calculate()
    {
        Console.Write("Введите первое число: ");
        double number1 = double.Parse(Console.ReadLine());

        Console.Write("Введите оператор (+, -, *, /, ^, %, root): ");
        string operation = Console.ReadLine();

        Console.Write("Введите второе число: ");
        double number2 = double.Parse(Console.ReadLine());

        switch (operation)
        {
            case "+": 
                Console.WriteLine($"Результат: {number1 + number2}");
                break;
            case "-": 
                Console.WriteLine($"Результат: {number1 - number2}");
                break;
            case "*": 
                Console.WriteLine($"Результат: {number1 * number2}");
                break;
            case "/":
                    Console.WriteLine($"Результат: {number1 / number2}");
                break;
            case "^": 
                Console.WriteLine($"Результат: {Math.Pow(number1, number2)}");
                break;
            case "%": 
                Console.WriteLine($"Результат: {number1 % number2}");
                break;
            case "root":
                Console.WriteLine($"Результат: {Math.Pow(number1, 1.0 / number2)}");
                break;
            default:
                Console.WriteLine("Неизвестный оператор");
                break;
        }
    }
}