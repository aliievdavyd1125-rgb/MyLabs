using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static System.Net.Mime.MediaTypeNames;

namespace Lab2.MyFrac
{
    public  class Work_with_fraction
    {
        public long nom;
        public long denom;


        public Work_with_fraction()
        {
            nom = 1;
            denom = 2;
        }

        public Work_with_fraction(long nom, long denom)
        {
            bool result = Check_Denom(denom);

            if (result)
            {
                this.nom = nom;
                this.denom = denom;

                Normalize();
            }
            else
            {
                throw new ArgumentException("Ділити на нуль неможливо");
            }
        }

        public Work_with_fraction(string nom,string denom)
        {
            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(denom))
            {
                throw new ArgumentException("Рядок не може бути порожнім");
            }

            long testnom = Format_Row(nom);
            long testdenom = Format_Row(denom);

            if (!Check_Denom(testdenom))
            {
               throw new ArgumentException("Ділити на нуль неможна\"");
            }

            this.nom = testnom;
            this.denom = testdenom;

            Normalize();     
        }

        public Work_with_fraction(string frac)
        {
            string[] two_parts = frac.Split('/');

            if (string.IsNullOrWhiteSpace(two_parts[0]) || string.IsNullOrWhiteSpace(two_parts[1]))
            {
                throw new ArgumentException("Рядок не може бути порожнім");
            }

            long testnom = Format_Row(two_parts[0]);
            long testdenom = Format_Row(two_parts[1]);

            if (!Check_Denom(testdenom))
            {
                throw new ArgumentException("Ділити на нуль неможна\"");
            }

            nom = testnom;
            denom = testdenom;

            Normalize();
        }

        public long Format_Row(string num)
        {

            num = num.Trim();
            int mark = 1;

            if (num[0] == '-')
            {
                mark *= -1;
                num = num.Substring(1);
            }

            StringBuilder formated = new StringBuilder();


            foreach (char c in num)
            {
                if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
                {
                    throw new FormatException($"Рядок містить недопустимий символ: '{c}'");
                }

                formated.Append(c);
            }

            return long.Parse(string.Join("",formated))*mark;
        }

        public bool Check_Denom(double denom)
        {

            if(denom==0)
            {
                return false;
            }

            return true;
        }

        public override string ToString()
        {
            Normalize();

            bool negative = false;

            long copy_nom = nom;
            long copy_denom = denom;

            if (copy_nom == copy_denom)
            {
                return "1";
            }

            if (copy_nom < 0)
            {
                negative = true;
                copy_nom = Math.Abs(copy_nom);
            }

            long int_part = copy_nom / copy_denom;
            long left_part = copy_nom % copy_denom;

            string[] result = new string[5];
            string string_withintpart = "";


            if (negative)
            {
                result[0] = "-";
                result[1] = "(";
                result[4] = ")";
            }

            if (int_part >= 1)
            {
                result[2] = $"{int_part}+";
            }

            if (left_part > 0)
            {
                result[3] = $"{left_part}/{copy_denom}";
            }

            foreach (string s in result)
            {
                if (s != null)
                {
                    string_withintpart += s;
                }
            }

            return string_withintpart;
        }

        public long Algoruthm_Evclid()
        {
            long max = Math.Max(nom, denom);
            long min = Math.Min(nom, denom);

            while (min != 0)
            {
                long temp = min;
                min = max % min;
                max = temp;
            }

            long Lowest_common = Math.Abs(max);
            return Lowest_common;
        }

        public long Least_Common_Denominator()
        {
            long GCD = Algoruthm_Evclid();
            long LCD = (nom * denom) / GCD;

            return LCD;
        }

        public void Normalize()
        {
            long Biggest_common = Algoruthm_Evclid();

            nom /= Biggest_common;
            denom/= Biggest_common;

            if (denom < 0)
            {
                nom *= -1;
                denom *= -1;
            }
        }

        public double DoubleValue()
        {
            return (double)nom/denom;
        }

        public static Work_with_fraction Plus(Work_with_fraction first_frac, Work_with_fraction second_frac)
        {
            if (first_frac == null || second_frac == null)
            {
                throw new ArgumentNullException(
                    first_frac == null ? nameof(first_frac) : nameof(second_frac),
                    "Дроби не можуть бути null"
                );
            }

            long newNom = first_frac.nom * second_frac.denom + second_frac.nom * first_frac.denom;
            long newDenom = first_frac.denom * second_frac.denom;

            return new Work_with_fraction(newNom, newDenom);
        }

        public static Work_with_fraction Minus(Work_with_fraction first_frac, Work_with_fraction second_frac)
        {
            if (first_frac == null || second_frac == null)
            {
                throw new ArgumentNullException(
                    first_frac == null ? nameof(first_frac) : nameof(second_frac),
                    "Дроби не можуть бути null"
                );
            }

            long newNom = first_frac.nom * second_frac.denom - second_frac.nom * first_frac.denom;
            long newDenom = first_frac.denom * second_frac.denom;

            return new Work_with_fraction(newNom, newDenom);
        }

        public static Work_with_fraction Multiply(Work_with_fraction first_frac, Work_with_fraction second_frac)
        {
            if (first_frac == null || second_frac == null)
            {
                throw new ArgumentNullException(
                    first_frac == null ? nameof(first_frac) : nameof(second_frac),
                    "Дроби не можуть бути null"
                );
            }

            long newNom = first_frac.nom * second_frac.nom;
            long newDenom = first_frac.denom * second_frac.denom;

            return new Work_with_fraction(newNom, newDenom);
        }

        public static Work_with_fraction Divide(Work_with_fraction first_frac, Work_with_fraction second_frac)
        {
            if (first_frac == null || second_frac == null)
            {
                throw new ArgumentNullException(
                    first_frac == null ? nameof(first_frac) : nameof(second_frac),
                    "Дроби не можуть бути null"
                );
            }

            long newNom = first_frac.nom * second_frac.denom;
            long newDenom = first_frac.denom * second_frac.nom;

            return new Work_with_fraction(newNom, newDenom);
        }

        public static Work_with_fraction CalcSum1(int n)
        {
            if (n < 1)
            {
                throw new ArgumentException("n має бути більше або дорівнювати 1");
            }

            Work_with_fraction sum = new Work_with_fraction(0, 1);

            for (long i = 1; i <= n; i++)
            {
                Work_with_fraction term = new Work_with_fraction(1, i * (i + 1));
                sum = Plus(sum, term);
            }

            return sum;
        }

        public static Work_with_fraction CalcSum2(int n)
        {
            if (n < 2)
            {
                throw new ArgumentException("Для CalcSum2 n має бути більше або дорівнювати 2");
            }

            Work_with_fraction one = new Work_with_fraction(1, 1);
            Work_with_fraction product = new Work_with_fraction(1, 1);

            for (long i = 2; i <= n; i++)
            {
                Work_with_fraction termFrac = new Work_with_fraction(1, i * i);
                Work_with_fraction factor = Minus(one, termFrac);

                product = Multiply(product, factor);
            }

            return product;
        }
    }
}


