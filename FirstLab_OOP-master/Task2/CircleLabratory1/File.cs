using CircleLabratory1.Round;
using System;
using System.Collections.Generic;

namespace CircleLabratory1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            TDisk disk = new TDisk();
            TBall ball = new TBall();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("1. Робота з класом TDisk (Круг - 2D)");
                Console.WriteLine("2. Робота з класом TBall (Куля - 3D)");
                Console.WriteLine("3. Робота з класом TDisk (Hashset)");
                Console.WriteLine("4. Робота з класом TDiskF (Hashset)");
                Console.WriteLine("5. Робота з класом TBallD (Hashset)");
                Console.WriteLine("6. Робота з класом TBallFD (Hashset)");
                Console.WriteLine("0. Вихід з програми");
                Console.Write("Оберіть пункт меню: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        TestDisk(ref disk);
                        break;
                    case "2":
                        TestBall(ref ball);
                        break;
                    
                    case "3":
                        TestHashCode(ref disk);
                        break;

                    case "4":
                        TestHashCodeF();
                        break;

                    case "5":
                        TestHashCodeD();
                        break;

                    case "6":
                        TestHashCodeFD();
                        break;


                    case "0":
                        exit = true;
                        Console.WriteLine("Роботу завершено. Успішного захисту лаби!");
                        break;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }
        static void TestDisk(ref TDisk disk)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine($"Поточний стан: {disk}");
                Console.WriteLine("1. Ввести нові дані (Input)");
                Console.WriteLine("2. Вивести дані через Output()");
                Console.WriteLine("3. Обчислити площу (Count_S)");
                Console.WriteLine("4. Перевірити приналежність точки (Contains)");
                Console.WriteLine("5. Помножити радіус на константу (Оператор *)");
                Console.WriteLine("0. Назад до головного меню");
                Console.Write("Оберіть пункт меню: ");

                string subChoice = Console.ReadLine();
                Console.WriteLine();

                switch (subChoice)
                {
                    case "1":
                        disk.Input();
                        break;
                    case "2":
                        var (x, y, r) = disk.Output();
                        Console.WriteLine($"Центр: (x: {x}, y: {y}), Радіус: {r}");
                        break;
                    case "3":
                        Console.WriteLine($"Площа круга (S) = {disk.Count_S()}");
                        break;

                    case "4":
                        Console.Write("Введіть X точки: ");
                        double px = double.Parse(Console.ReadLine());
                        Console.Write("Введіть Y точки: ");
                        double py = double.Parse(Console.ReadLine());
                        bool inside = disk.Contains(px, py);
                        Console.WriteLine($"Результат: Точка ({px}, {py}) {(inside ? "належить" : "не належить")} кругу.");
                        break;

                    case "5":
                        Console.Write("Введіть коефіцієнт c: ");
                        double c = double.Parse(Console.ReadLine());
                        disk = disk * c; 
                        Console.WriteLine($"Після множення: {disk}");
                        break;

                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }

        // Меню тестування TBall
        static void TestBall(ref TBall ball)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine($"Поточний стан: {ball}");
                Console.WriteLine("1. Ввести нові дані (Input)");
                Console.WriteLine("2. Вивести дані через Output()");
                Console.WriteLine("3. Обчислити площу поверхні (Count_S)");
                Console.WriteLine("4. Обчислити об'єм (Count_V)");
                Console.WriteLine("5. Перевірити приналежність точки 3D (Contains)");
                Console.WriteLine("6. Помножити радіус на константу (Оператор *)");
                Console.WriteLine("0. Назад до головного меню");
                Console.Write("Оберіть пункт меню: ");

                string subChoice = Console.ReadLine();
                Console.WriteLine();

                switch (subChoice)
                {
                    case "1":
                        ball.Input();
                        break;
                    case "2":
                        var (x, y, z, r) = ball.Output();
                        Console.WriteLine($"Центр: (x: {x}, y: {y}, z: {z}), Радіус: {r}");
                        break;
                    case "3":
                        Console.WriteLine($"Площа поверхні кулі (S) = {ball.Count_S()}");
                        break;
                    case "4":
                        Console.WriteLine($"Об'єм кулі (V) = {ball.Count_V():F2}");
                        break;
                    case "5":
                        Console.Write("Введіть X точки: ");
                        double px = double.Parse(Console.ReadLine());
                        Console.Write("Введіть Y точки: ");
                        double py = double.Parse(Console.ReadLine());
                        Console.Write("Введіть Z точки: ");
                        double pz = double.Parse(Console.ReadLine());
                        bool inside = ball.Contains(px, py, pz);
                        Console.WriteLine($"Результат: Точка ({px}, {py}, {pz}) {(inside ? "Належить" : "не належить")} кулі.");
                        break;
                    case "6":
                        Console.Write("Введіть коефіцієнт c: ");
                        double c = double.Parse(Console.ReadLine());
                        ball = ball * c;
                        Console.WriteLine($"Після множення: {ball}");
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }

        static void Check_Exists<T>(HashSet<T> disks, T newdisk)
        {
            if (disks.Contains(newdisk))
            {
                Console.WriteLine("object new disk in the set");
            }
            else
            {
                Console.WriteLine("object new disk not in the set");
            }
        }

        static void TestHashCode(ref TDisk disk)
        {
            var disks = new HashSet<TDisk>();
            TDisk newdisk = new TDisk();

            //newdisk.Input();

            disks.Add(disk);

            Check_Exists(disks, newdisk);
        }

        

        static void TestHashCodeF()
        {
            TDiskF diskf = new TDiskF();
            TBall ball = new TBall();

            //diskf.Input();

            TDiskF newdisk = new TDiskF();

            //newdisk.Input();

            var disks = new HashSet<TDiskF>();

            disks.Add(ball);

            Check_Exists(disks, newdisk);
        }
        static void TestHashCodeD()
        {
            var disks = new HashSet<TDiskF>
            {
                new TBall(25, 5, 6, 2),
                new TBall(25, 5, 6, 3),
                new TBall(25, 5, 6, 4),
                new TBall(25, 5, 6, 5),
                new TBall(25, 5, 6, 6)
            };

            Console.WriteLine($"Кількість елементів у HashSet: {disks.Count}");
        }

        static void TestHashCodeFD()
        {
            var disks = new HashSet<TballF>
            {
                new TballF(25, 5, 6, 2),
                new TballF(25, 5, 6, 3),
                new TballF(25, 5, 6, 4),
                new TballF(25, 5, 6, 5),
                new TballF(25, 5, 6, 6)
            };

            Console.WriteLine($"Кількість елементів у HashSet: {disks.Count}");
        }
    }
}
