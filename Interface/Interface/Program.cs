using Interface.Fracs;
using System;
using System.Collections.Generic;

namespace LabInterfaces
{
    class Program
    {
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
            Console.WriteLine("2*a*b = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            curr = b.Multiply(b);
            Console.WriteLine("b^2 = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);
            Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===\n");
        }

        // Власний метод для перевірки віднімання, ділення та виключення DivideByZeroException
        static void testSquaresDifference<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a-b) = (a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
            T aMinusB = a.Subtract(b);
            Console.WriteLine("a - b = " + aMinusB);

            T a2 = a.Multiply(a);
            T b2 = b.Multiply(b);
            T numerator = a2.Subtract(b2); // a^2 - b^2
            T denominator = a.Add(b);      // a + b

            try
            {
                T rightPart = numerator.Divide(denominator);
                Console.WriteLine("(a^2 - b^2) / (a + b) = " + rightPart);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Спіймано очікуване виключення: " + ex.Message);
            }
            Console.WriteLine("=== Finishing testing (a-b) = (a^2-b^2)/(a+b) ===\n");
        }

        static void Main(string[] args)
        {
            // 1. Обов'язкова перевірка з умови
            testAPlusBSquare(new MyFrac(1, 3), new MyFrac(1, 6));
            testAPlusBSquare(new MyComplex(1, 3), new MyComplex(1, 6));

            // 2. Перевірка віднімання, ділення та ділення на нуль
            testSquaresDifference(new MyFrac(1, 2), new MyFrac(1, 3));
            testSquaresDifference(new MyComplex(2, 4), new MyComplex(1, 2));

            // Перевірка виключення ділення на 0 (коли a + b = 0)
            testSquaresDifference(new MyFrac(1, 3), new MyFrac(-1, 3));
            testSquaresDifference(new MyComplex(1, 2), new MyComplex(-1, -2));

            // 3. Перевірка сортування дробів (IComparable<MyFrac>)
            Console.WriteLine("=== Тестування сортування дробів ===");
            List<MyFrac> fracs = new List<MyFrac>
            {
                new MyFrac(3, 4),
                new MyFrac(1, 2),
                new MyFrac(-2, 5),
                new MyFrac(5, 6),
                new MyFrac(1, 3)
            };

            Console.WriteLine("До сортування: " + string.Join(", ", fracs));
            fracs.Sort(); // Використовує наш метод CompareTo
            Console.WriteLine("Після сортування: " + string.Join(", ", fracs));

            Console.ReadKey();
        }
    }
}
