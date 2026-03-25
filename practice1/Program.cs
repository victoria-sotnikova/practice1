using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите четырехзначное число: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int firstDigit = n / 1000;
        int lastDigit = n % 10;

        int sum = firstDigit + lastDigit;

        Console.WriteLine("Первая цифра: {0}", firstDigit);
        Console.WriteLine("Последняя цифра: {0}", lastDigit);
        Console.WriteLine("Сумма: {0}", sum);
    }
}