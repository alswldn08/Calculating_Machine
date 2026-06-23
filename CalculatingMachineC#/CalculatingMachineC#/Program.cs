using System;
using System.Collections.Generic;

internal class Program
{
    static void Main()
    {
        Console.WriteLine("값을 입력하시오.");

        string expression = Console.ReadLine();

        expression = expression.Replace(" ", "");

        double result = Calculate(expression);

        Console.WriteLine($"결과 : {result}");
    }

    static double Calculate(string expression)
    {
        return MainCalculate(expression);
    }

    static double MainCalculate(string expression)
    {
        List<double> numbers = new List<double>();
        List<char> operators = new List<char>();

        string currentNumber = "";

        foreach (char c in expression)
        {
            if (currentNumber == "" && numbers.Count == 0 && (c == '+' || c == '-'))
            {
                currentNumber += c;
            }
            else if (char.IsDigit(c) || c == '.')
            {
                currentNumber += c;
            }
            else
            {
                numbers.Add(double.Parse(currentNumber));
                operators.Add(c);
                currentNumber = "";
            }
        }

        numbers.Add(double.Parse(currentNumber));

        int i = 0;

        while (i < operators.Count)
        {
            if (operators[i] == '*')
            {
                numbers[i] *= numbers[i + 1];
                numbers.RemoveAt(i + 1);
                operators.RemoveAt(i);
            }
            else if (operators[i] == '/')
            {
                numbers[i] /= numbers[i + 1];
                numbers.RemoveAt(i + 1);
                operators.RemoveAt(i);
            }
            else
            {
                i++;
            }
        }

        double result = numbers[0];

        for (i = 0; i < operators.Count; i++)
        {
            if (operators[i] == '+')
                result += numbers[i + 1];
            else if (operators[i] == '-')
                result -= numbers[i + 1];
        }

        return result;
    }
}