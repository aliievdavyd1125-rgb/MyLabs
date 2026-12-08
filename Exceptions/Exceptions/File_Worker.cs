using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    internal class File_Worker
    {

        private string folderPath = @"D:\Labs\Exceptions\files";
        private string templ = ".txt";
        private int avarage_sum;
        private int counter;

        public void Create_file()
        {
            Console.WriteLine("Введіть номер файлу");

            int number_of_file = FillNumberOfFile();

            Console.WriteLine("Введіть текст для файлу:");

            StringBuilder builder = new StringBuilder();

            string line;

            while ((line = Console.ReadLine()) != "")
            {
                builder.AppendLine(line);
            }

            string written_text = builder.ToString();

            string fileName = $"{number_of_file}{templ}";
            Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, fileName);
            File.WriteAllText(fullPath, written_text);

            Console.WriteLine("Файл створено успішно");
        }

        public void ReadFiles()
        {
            ClearAllFiles();

            for (int i = 10;i<30;i++)
            {
                string filename = $"{i+templ}";
                string fullpath = $"{folderPath}\\{filename}";
                try
                {
                    using (StreamReader reader = new StreamReader(fullpath))
                    {
                        int firstLine = int.Parse(reader.ReadLine());
                        int secondLine = int.Parse(reader.ReadLine());

                        int product = checked(firstLine * secondLine);

                        avarage_sum += product;
                        counter += 1;
                    }
                }

                catch (FileNotFoundException)
                {
                    File.AppendAllText(Path.Combine(folderPath, "no_file.txt"), filename + Environment.NewLine);
                }
                catch (FormatException)
                {
                    // обробка формату(дробових чисел)
                    File.AppendAllText(Path.Combine(folderPath, "bad_data.txt"), filename + Environment.NewLine);
                }
                catch (ArgumentNullException)
                {   
                    // у фалі немає рядків або 1 рядок
                    File.AppendAllText(Path.Combine(folderPath, "bad_data.txt"), filename + Environment.NewLine);
                }
                catch (OverflowException)
                {
                    File.AppendAllText(Path.Combine(folderPath, "overflow.txt"), filename + Environment.NewLine);
                }
            }

            double avg = Count_Avarage();
            Console.WriteLine(avg);
        }

        public double Count_Avarage()
        {
            double res = 0;

            try
            {

                res = avarage_sum / counter;
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return res;     
        }

        public void ClearAllFiles()
        {
            File.WriteAllText(Path.Combine(folderPath, "no_file.txt"), string.Empty);
            File.WriteAllText(Path.Combine(folderPath, "bad_data.txt"), string.Empty);
            File.WriteAllText(Path.Combine(folderPath, "overflow.txt"), string.Empty);
        }

        public int FillNumberOfFile()
        {
            int number_of_file = 0;

            bool notFilled = false;
            while(!notFilled)
            {   
                try
                {
                    number_of_file = int.Parse(Console.ReadLine());
                    if (number_of_file >= 10 && number_of_file <= 29)
                    {    
                        notFilled = true;
                    }

                    else
                    {
                        Console.WriteLine("Дані повині бути в межах від 10 до 29");
                    }
                }

                catch
                {
                    Console.WriteLine("Неправильний тип даних");
                }
                            
            }

            return number_of_file;
        }
        
    }
}
