using System;
using System.Threading;
using System.Collections.Generic;

namespace MoneyDemo
{
    // Клас винятку "Банкрут"
    public class BankruptException : ApplicationException
    {
        public BankruptException(string message) : base(message) { }
    }

    // Клас для зберігання грошової суми
    public class Money
    {
        private int hryvnias;
        private int kopecks;

        public int Hryvnias
        {
            get => hryvnias;
            private set => hryvnias = value;
        }

        public int Kopecks
        {
            get => kopecks;
            private set => kopecks = value;
        }

        public Money(int hryvnias, int kopecks)
        {
            if (hryvnias < 0 || kopecks < 0)
                throw new BankruptException("Сума не може бути від'ємною!");

            this.hryvnias = hryvnias + kopecks / 100;
            this.kopecks = kopecks % 100;
        }

        private static Money FromTotalKopecks(int totalKopecks)
        {
            if (totalKopecks < 0)
                throw new BankruptException("Результат операції призвів до від'ємної суми!");

            int hryvnias = totalKopecks / 100;
            int kopecks = totalKopecks % 100;
            return new Money(hryvnias, kopecks);
        }

        private int ToTotalKopecks() => hryvnias * 100 + kopecks;

        // Перевантаження операторів
        public static Money operator +(Money a, Money b)
        {
            return FromTotalKopecks(a.ToTotalKopecks() + b.ToTotalKopecks());
        }

        public static Money operator -(Money a, Money b)
        {
            return FromTotalKopecks(a.ToTotalKopecks() - b.ToTotalKopecks());
        }

        public static Money operator *(Money a, int n)
        {
            return FromTotalKopecks(a.ToTotalKopecks() * n);
        }

        public static Money operator /(Money a, int n)
        {
            if (n == 0)
                throw new DivideByZeroException("Ділення на нуль неможливе!");
            return FromTotalKopecks(a.ToTotalKopecks() / n);
        }

        public static Money operator ++(Money a)
        {
            return FromTotalKopecks(a.ToTotalKopecks() + 1);
        }

        public static Money operator --(Money a)
        {
            return FromTotalKopecks(a.ToTotalKopecks() - 1);
        }

        public static bool operator <(Money a, Money b) => a.ToTotalKopecks() < b.ToTotalKopecks();
        public static bool operator >(Money a, Money b) => a.ToTotalKopecks() > b.ToTotalKopecks();
        public static bool operator ==(Money a, Money b) => a.ToTotalKopecks() == b.ToTotalKopecks();
        public static bool operator !=(Money a, Money b) => a.ToTotalKopecks() != b.ToTotalKopecks();

        public override bool Equals(object obj)
        {
            if (obj is Money other)
                return this == other;
            return false;
        }

        public override int GetHashCode() => ToTotalKopecks().GetHashCode();

        public override string ToString() => $"{hryvnias} грн {kopecks:D2} коп";
    }

    class Program
    {
        static void Main()
        {
            try
            {
                Money a = new Money(10, 50);
                Money b = new Money(5, 75);

                Console.WriteLine("Початкові суми:");
                Console.WriteLine($"A = {a}");
                Console.WriteLine($"B = {b}");

                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 - Додавання");
                Console.WriteLine("2 - Віднімання");
                Console.WriteLine("3 - Множення");
                Console.WriteLine("4 - Ділення");
                Console.WriteLine("5 - Інкремент");
                Console.WriteLine("6 - Декремент");
                Console.WriteLine("7 - Порівняння (<, >, ==, !=)");
                Console.Write("\nВиберіть операцію: ");
                int choice = int.Parse(Console.ReadLine());

                Money result = null;

                switch (choice)
                {
                    case 1:
                        result = a + b;
                        Console.WriteLine($"A + B = {result}");
                        break;
                    case 2:
                        result = a - b;
                        Console.WriteLine($"A - B = {result}");
                        break;
                    case 3:
                        Console.Write("Введіть число: ");
                        int m = int.Parse(Console.ReadLine());
                        result = a * m;
                        Console.WriteLine($"A * {m} = {result}");
                        break;
                    case 4:
                        Console.Write("Введіть число: ");
                        int d = int.Parse(Console.ReadLine());
                        result = a / d;
                        Console.WriteLine($"A / {d} = {result}");
                        break;
                    case 5:
                        a++;
                        Console.WriteLine($"A++ = {a}");
                        break;
                    case 6:
                        a--;
                        Console.WriteLine($"A-- = {a}");
                        break;
                    case 7:
                        Console.WriteLine($"A < B : {a < b}");
                        Console.WriteLine($"A > B : {a > b}");
                        Console.WriteLine($"A == B: {a == b}");
                        Console.WriteLine($"A != B: {a != b}");
                        break;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
            catch (BankruptException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}