using System;
using System.Collections.Generic;

namespace ValidationCheck
{
    class Program
    {
        // Тест з завдання: (a+b)^2 = a^2 + 2ab + b^2
        static void testAPlusBSquare<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
            T aPlusB = a.Add(b);
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("(a + b) = " + aPlusB);
            Console.WriteLine("(a+b)^2 = " + aPlusB.Multiply(aPlusB));
            Console.WriteLine(" = = = ");
            T curr = a.Multiply(a);
            Console.WriteLine("a^2 = " + curr);
            T wholeRightPart = curr;
            curr = a.Multiply(b); // ab
            curr = curr.Add(curr); // ab + ab = 2ab
            // I'm not sure how to create constant factor "2" in more elegant way,
            // without knowing how IMyNumber is implemented
            Console.WriteLine("2*a*b = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            curr = b.Multiply(b);
            Console.WriteLine("b^2 = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);
            Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
        }

        // Наш тест: (a-b) і (a^2-b^2)/(a+b) мають збігатися.
        // Перевіряє віднімання, ділення та виняток при діленні на 0.
        static void testSquaresDifference<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a-b)=(a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            T aMinusB = a.Subtract(b);
            Console.WriteLine("(a - b) = " + aMinusB);

            T aSquared = a.Multiply(a);
            T bSquared = b.Multiply(b);
            T numerator = aSquared.Subtract(bSquared);
            Console.WriteLine("a^2 - b^2 = " + numerator);

            T denominator = a.Add(b);
            Console.WriteLine("a + b = " + denominator);

            try
            {
                T result = numerator.Divide(denominator);
                Console.WriteLine("(a^2-b^2)/(a+b) = " + result);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Division by zero caught: " + ex.Message);
            }

            Console.WriteLine("=== Finishing testing (a-b)=(a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
        }

        static void Main(string[] args)
        {
            // Основна перевірка з завдання
            testAPlusBSquare(new MyFrac(1, 3), new MyFrac(1, 6));
            testAPlusBSquare(new MyComplex(1, 3), new MyComplex(1, 6));

            // Різниця квадратів
            testSquaresDifference(new MyFrac(1, 3), new MyFrac(1, 6));
            testSquaresDifference(new MyComplex(1, 3), new MyComplex(1, 6));

            // Перевірка ділення на нуль: a = -b, тому a + b = 0
            testSquaresDifference(new MyFrac(1, 2), new MyFrac(-1, 2));
            testSquaresDifference(new MyComplex(1, 2), new MyComplex(-1, -2));

            // IComparable<MyFrac>: сортуємо дроби бібліотечним методом
            Console.WriteLine("=== Sorting fractions (IComparable<MyFrac>) ===");
            List<MyFrac> fractions = new List<MyFrac>
            {
                new MyFrac(1, 2),
                new MyFrac(-3, 4),
                new MyFrac(5, 6),
                new MyFrac(1, 3),
                new MyFrac(7, -8),
                new MyFrac(0, 5)
            };

            Console.WriteLine("Before: " + string.Join(", ", fractions));
            fractions.Sort();
            Console.WriteLine("After:  " + string.Join(", ", fractions));

            // Короткий синтаксис через перевантажені оператори
            MyFrac x = new MyFrac(1, 3);
            MyFrac y = new MyFrac(1, 6);
            Console.WriteLine("1/3 + 1/6 = " + (x + y));
            Console.WriteLine("1/3 * 1/6 = " + (x * y));

            Console.ReadKey();
        }
    }
}
