using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _1Labratory
{
    using System;

    namespace _1Labratory
    {
        internal class Progression
        {
            private double a1;
            private int n;
            private double d;
            private double[] nums;

            public void Set_fields(double[] inputNums)
            {
                n = inputNums.Length;
                a1 = inputNums[0];
                d = inputNums[1] - inputNums[0];

                nums = new double[n];

                Array.Copy(inputNums, nums, n);
            }


            public Progression(double[] inputNums)
            {        

                if (Check_Full_Progression(inputNums))
                {         
                    Set_fields(inputNums);
                }

                else
                {
                    throw new ArgumentException("Переданий масив не є дійсною арифметичною прогресією.");
                }
            }

            public Progression()
            {
                a1 = 1;
                n = 5;
                d = 1;
                nums = new double[] {1,2,3,4,5};
            }

            public Progression(double a1,int n,double d)
            {    
                n = Math.Abs(n);
                nums = new double[n];

                fill_masive(a1,n,d);

            }

            public Progression(int n,double a1,double d)
            {
                n = Math.Abs(n);
                nums = new double[n];

                fill_masive(a1, n, d);

            }

            public void fill_masive(double a1,int n,double d)
            {
                nums[0] = a1;
                double previous_num = a1;

                for (int i = 1; i < n; i++)
                {
                    double curent = previous_num += d;
                    nums[i] = curent;
                }
            }

            public double this[int i]
            {
                get
                {
                    if (i < 1) throw new ArgumentOutOfRangeException();

                    if (i > n)
                    {
                        Console.WriteLine("Елемент не входить до поточної прогресії");
                    }

                    return a1 + (i - 1) * d;
                }
            }

     
            public void Input()
            {        

                double[] inputNums = Console.ReadLine()
                               .Split(' ',StringSplitOptions.RemoveEmptyEntries)
                               .Select(double.Parse)
                               .ToArray();
              
                if (Check_Full_Progression(inputNums))
                {                   
                    Set_fields (inputNums);
                } 
                
                
            }

            public void Read()
            {
               Console.WriteLine(string.Join(" ", nums));
            }



            public bool Check_Full_Progression(double[] inputNums)
            {
                if (inputNums == null || inputNums.Length <= 1)
                {
                    throw new ArgumentException("Для дійсності роботи,передайте прогресію щоанайменше з 2 елемнетів");
                }

                double difference = inputNums[1] - inputNums[0];

                for (int i = 1; i < inputNums.Length - 1; i++)
                {
                    if (inputNums[i + 1] - inputNums[i] != difference)
                    {
                        return false;
                    }
                }

                return true;
            }

            public double CountProgression()
            {
                double sum = ((2 * a1 + d * (n - 1)) / 2) * n;
                return sum;
            }
        }
    }
}
