using System;
using System.Text;
using Exceptions.MyFrac;

namespace Exceptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            //File_Worker worker = new File_Worker();

            ////worker.Create_file();
            //worker.ReadFiles();

            // 1. Автоматичне виправлення: якщо рядок чисельника порожній, замінюємо його на "1"
            Work_with_fraction autoFixedFrac = null;
            string rawNum = "";
            string rawDenom = "5";

            try
            {
                autoFixedFrac = new Work_with_fraction(rawNum, rawDenom);
            }
            catch (EmptyNumException ex)
            {
                Console.WriteLine($"Попередження: {ex.Message} Підставляємо 1 замість порожнього значення.");

                string fixedNum = string.IsNullOrWhiteSpace(rawNum) ? "1" : rawNum;
                string fixedDenom = string.IsNullOrWhiteSpace(rawDenom) ? "1" : rawDenom;

                autoFixedFrac = new Work_with_fraction(fixedNum, fixedDenom);
            }

            Console.WriteLine($"Дріб після автовиправлення: {autoFixedFrac}\n");

            // 2. Перепитування у користувача: якщо знаменник 0, просимо ввести інший
            Work_with_fraction userFrac = null;
            long userNum = 3;
            long userDenom = 0;
            bool isCreated = false;

            try
            {
                userFrac = new Work_with_fraction(userNum, userDenom);
                isCreated = true;
            }
            catch (DenomDivideByZeroException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            userFrac = new Work_with_fraction(userNum, 2);

            Console.WriteLine($"Створений дріб: {userFrac}");
            Console.WriteLine($"Їхня сума: {Work_with_fraction.Plus(autoFixedFrac, userFrac)}\n");

            // 3. Припинення роботи програми при переповненні типу long
            try
            {
                Work_with_fraction hugeResult = Work_with_fraction.CalcSum2(50);
                Console.WriteLine($"Результат: {hugeResult}");
            }
            catch (FracOverflowException ex)
            {
                Console.WriteLine($"Критична помилка: {ex.Message} Роботу програми зупинено.");
                return;
            }
            catch (FracException ex)
            {
                Console.WriteLine($"Помилка роботи з дробом: {ex.Message}");
                return;
            }
        }
    }
}
