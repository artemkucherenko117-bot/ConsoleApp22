using System; // Підключаємо бібліотеку для роботи з консоллю

class Program // Оголошення класу
{
    static void Main(string[] args) // Головний метод програми
    {
        Console.Write("Введіть число: "); // Просимо користувача ввести число
        int number = Convert.ToInt32(Console.ReadLine()); // Зчитуємо число

        Console.WriteLine($"Число додатне: {IsPositive(number)}"); // Виводимо, чи є число додатним
        Console.WriteLine($"Число парне: {IsEven(number)}"); // Виводимо, чи є число парним
        Console.WriteLine($"Квадрат числа: {Square(number)}"); // Виводимо квадрат числа
        Console.WriteLine($"Куб числа: {Cube(number)}"); // Виводимо куб числа
    }

    static bool IsPositive(int number) // Метод перевіряє, чи є число додатним
    {
        return number > 0; // Повертає true, якщо число більше нуля
    }

    static bool IsEven(int number) // Метод перевіряє, чи є число парним
    {
        return number % 2 == 0; // Повертає true, якщо число ділиться на 2 без остачі
    }

    static int Square(int number) // Метод обчислює квадрат числа
    {
        return number * number; // Повертає квадрат числа
    }

    static int Cube(int number) // Метод обчислює куб числа
    {
        return number * number * number; // Повертає куб числа
    }
}