using Lab2.MyFrac;
using System;
using System.Diagnostics;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Тест створення з двовимірного масиву
            double[,] arr = {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };
            MyMatrix m1 = new MyMatrix(arr);
            Console.WriteLine("Матриця m1:");
            Console.WriteLine(m1);
            Console.WriteLine();

            // Тест створення з зубчастого масиву
            double[][] jagged = new double[][] {
                new double[] { 1, 0 },
                new double[] { 2, 1 },
                new double[] { 0, 3 }
            };
            MyMatrix m2 = new MyMatrix(jagged);
            Console.WriteLine("Матриця m2:");
            Console.WriteLine(m2);
            Console.WriteLine();

            
            MyMatrix m3 = new MyMatrix("10 20\n30 40");
            Console.WriteLine("Матриця m3:");
            Console.WriteLine(m3);
            Console.WriteLine();

            //MyMatrix m4 = new MyMatrix("10 b\n30 40");
            //Console.WriteLine("Матриця m4:");
            //Console.WriteLine(m3);
            //Console.WriteLine();

            MyMatrix m5 = new MyMatrix(["-3 -2 1 0","0 -5 2 1","0 1 0 1","0 6 7 8"]);


            Work_with_fraction myfrac = new Work_with_fraction("5","3");
            Work_with_fraction myfrac2 = new Work_with_fraction("6","2");

            //Console.WriteLine(myfrac2.ToStringWithIntPart());

            Console.WriteLine(Work_with_fraction.Plus(myfrac,myfrac2));
            Console.WriteLine(Work_with_fraction.Minus(myfrac, myfrac2));

            Console.WriteLine(Work_with_fraction.CalcSum1(5));
            Console.WriteLine(Work_with_fraction.CalcSum2(5));

            Console.WriteLine(Work_with_fraction.CalcSum1(3));
            Console.WriteLine(Work_with_fraction.CalcSum2(3));

            //Console.WriteLine("Матриця m5:");
            //Console.WriteLine(m5);
            //Console.WriteLine();


            //Stopwatch stopwatch = new Stopwatch();
            //stopwatch.Start();

            //Console.WriteLine(m5.CalcDeterminant());

            //stopwatch.Stop();
            //Console.WriteLine($"Перше обчислення: {stopwatch.Elapsed.TotalMilliseconds} мс");

            //stopwatch.Restart();

            //Console.WriteLine(m5.CalcDeterminant());

            //stopwatch.Stop();

            //Console.WriteLine($"Отримання з кешу: {stopwatch.Elapsed.TotalMilliseconds} мс");



            //m5.TransponeMe();

            //Console.WriteLine(m5);


            // Тест додавання
            //MyMatrix sum = m3 + m3;
            //Console.WriteLine("m3 + m3:");
            //Console.WriteLine(sum);
            //Console.WriteLine();



            //// Тест множення (2x3 * 3x2)
            //MyMatrix mult = m1 * m2;
            //Console.WriteLine("m1 * m2:");
            //Console.WriteLine(mult);
            //Console.WriteLine();

            //// Тест GetTransponedCopy
            //MyMatrix m1Trans = m1.GetTransponedCopy();
            //Console.WriteLine("Транспонована копія m1:");
            //Console.WriteLine(m1Trans);
            //Console.WriteLine();

            //// Перевірка, що m1 не змінилась
            //Console.WriteLine("Оригінальна m1:");
            //Console.WriteLine(m1);
            //Console.WriteLine();

            //// Тест TransponeMe
            //m1.TransponeMe();
            //Console.WriteLine("m1 після TransponeMe():");
            //Console.WriteLine(m1);

            //Console.ReadLine();
        }
    }
}
