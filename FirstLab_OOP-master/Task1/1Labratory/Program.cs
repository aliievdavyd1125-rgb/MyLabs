using _1Labratory._1Labratory;
using _1Labratory.Traingle;

namespace _1Labratory
{

    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Введіть номер задачі(1,2):");
            int switch_between = int.Parse(Console.ReadLine());
            switch(switch_between)
            {
                case 1:
                    Console.WriteLine("\n Робота з Трикутником");

                    TTriangle triangle1 = new TTriangle();

                    bool workWithTriangle = true;
                    while (workWithTriangle)
                    {
                        Console.WriteLine("\nОберіть дію:");
                        Console.WriteLine("1 - Вивести сторони трикутника");
                        Console.WriteLine("2 - Порахувати периметр");
                        Console.WriteLine("3 - Порахувати площу");
                        Console.WriteLine("4 - Змінити сторону A");
                        Console.WriteLine("5 - Змінити сторону B");
                        Console.WriteLine("6 - Змінити сторону C");
                        Console.WriteLine("7 - Задати всі сторони одразу (Fill_sides)");
                        Console.WriteLine("0 - Повернутися назад / Вийти");
                        Console.Write("Ваш вибір: ");

                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                Console.WriteLine($"Поточні сторони: A = {triangle1.FillSide_A}, B = {triangle1.FillSide_B}, C = {triangle1.FillSide_C}");
                                break;

                            case "2":
                                Console.WriteLine($"Периметр трикутника: {triangle1.count_perimeter()}");
                                break;

                            case "3":
                                  double area = triangle1.count_area();
                                  Console.WriteLine($"Площа трикутника: {area}");
                                  break;
                                
                            case "4":
                                Console.Write("Введіть нове значення для сторони A: ");
                                if (double.TryParse(Console.ReadLine(), out double newA))
              
                                {
                                    double oldA = triangle1.FillSide_A;
                                    triangle1.FillSide_A = newA;

                                    if (triangle1.FillSide_A == newA)
                                        Console.WriteLine("Сторону A успішно змінено!");
                                    else
                                        Console.WriteLine("Помилка: трикутник з такою стороною не існує, значення не змінено!");
                                }
                                else
                                {
                                    Console.WriteLine("Будь ласка, введіть коректне число!");
                                }
                                break;

                            case "5":
                                Console.Write("Введіть нове значення для сторони B: ");
                                if (double.TryParse(Console.ReadLine(), out double newB))
                                {
                                    triangle1.FillSide_B = newB;
                                    Console.WriteLine($"Сторона B тепер дорівнює: {triangle1.FillSide_B} (якщо змінилася — значить перевірку пройдено)");
                                }
                                else
                                {
                                    Console.WriteLine("Будь ласка, введіть коректне число!");
                                }
                                break;

                            case "6":
                                Console.Write("Введіть нове значення для сторони C: ");
                                if (double.TryParse(Console.ReadLine(), out double newC))
                                {
                                    triangle1.FillSide_C = newC;
                                    Console.WriteLine($"Сторона C тепер дорівнює: {triangle1.FillSide_C}");
                                }
                                else
                                {
                                    Console.WriteLine("Будь ласка, введіть коректне число!");
                                }
                                break;

                            case "7":
                                Console.Write("Введіть три сторони через пробіл (наприклад: 5 12 13): ");
                                string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                if (parts.Length == 3 &&
                                    double.TryParse(parts[0], out double sa) &&
                                    double.TryParse(parts[1], out double sb) &&
                                    double.TryParse(parts[2], out double sc))
                                {
                                    triangle1.Fill_sides(sa, sb, sc);
                                }
                                else
                                {
                                    Console.WriteLine("Невірний формат введення! Потрібно ввести рівно три числа.");
                                }
                                break;

                            case "0":
                                workWithTriangle = false;
                                Console.WriteLine("Вихід з меню трикутника.");
                                break;

                            default:
                                Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                                break;
                        }
                    }

                    Console.ReadKey();
                    break;

                case 2:
                    Console.WriteLine("\n Робота з арифметичною прогресією");

                    double[] mas = new double[] { 5, 6, 7, 8 };
                    Progression my_prog = new Progression(mas);

                    bool workWithProgression = true;
                    while (workWithProgression)
                    {
                        Console.WriteLine("\nОберіть дію:");
                        Console.WriteLine("1 - Вивести всю прогресію (Read)");
                        Console.WriteLine("2 - Порахувати суму прогресії (CountProgression)");
                        Console.WriteLine("3 - Отримати елемент за індексом (через індексатор)");
                        Console.WriteLine("4 - Ввести нову прогресію з клавіатури (Input)");
                        Console.WriteLine("0 - Повернутися назад / Вийти");
                        Console.Write("Ваш вибір: ");

                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                Console.Write("Поточна прогресія: ");
                                my_prog.Read();
                                break;

                            case "2":
                                double sum = my_prog.CountProgression();
                                Console.WriteLine($"Сума членів прогресії: {sum}");
                                break;

                            case "3":                 
                                {
                                    Console.Write("Введіть номер елемента (рахунок з 1): ");
                                    int index = int.Parse(Console.ReadLine());

                                    Console.WriteLine($"Елемент під номером {index} = {my_prog[index]}");
                                    break;
                                }


                            case "4":
                                Console.WriteLine("Введіть числа через пробіл (наприклад: 2 4 6 8):");
                                try
                                {
                                    my_prog.Input();
                                    Console.WriteLine("Нову прогресію успішно зчитано та збережено!");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Помилка при введенні: {ex.Message}");
                                }
                                break;

                            case "0":
                                workWithProgression = false;
                                Console.WriteLine("Вихід з меню прогресії.");
                                break;

                            default:
                                Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                                break;
                        }
                    }

                    Console.ReadKey();
                    break;

            }       
        }
    }
}
