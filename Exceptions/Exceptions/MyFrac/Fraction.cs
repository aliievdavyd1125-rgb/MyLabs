using System;
using System.Text;

namespace Exceptions.MyFrac
{
    public class Work_with_fraction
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
            if (!Check_Denom(denom))
            {
                throw new DenomDivideByZeroException("Ділити на нуль неможливо.");
            }

            this.nom = nom;
            this.denom = denom;

            Normalize();
        }

        public Work_with_fraction(string nom, string denom)
        {
            if (string.IsNullOrWhiteSpace(nom))
            {
                throw new EmptyNumException("Рядок чисельника не може бути порожнім.");
            }

            if (string.IsNullOrWhiteSpace(denom))
            {
                throw new EmptyNumException("Рядок знаменника не може бути порожнім.");
            }

            long testnom = Format_Row(nom);
            long testdenom = Format_Row(denom);

            if (!Check_Denom(testdenom))
            {
                throw new DenomDivideByZeroException("Ділити на нуль не можна.");
            }

            this.nom = testnom;
            this.denom = testdenom;

            Normalize();
        }

        public Work_with_fraction(string frac)
        {
            if (string.IsNullOrWhiteSpace(frac))
            {
                throw new EmptyNumException("Рядок дробу не може бути порожнім.");
            }

            string[] two_parts = frac.Split('/');

            if (two_parts.Length != 2)
            {
                throw new EmptyNumException("Дріб має бути записаний у форматі 'чисельник/знаменник'.");
            }

            if (string.IsNullOrWhiteSpace(two_parts[0]))
            {
                throw new EmptyNumException("Чисельник у рядку не може бути порожнім.");
            }

            if (string.IsNullOrWhiteSpace(two_parts[1]))
            {
                throw new EmptyNumException("Знаменник у рядку не може бути порожнім.");
            }

            long testnom = Format_Row(two_parts[0]);
            long testdenom = Format_Row(two_parts[1]);

            if (!Check_Denom(testdenom))
            {
                throw new DenomDivideByZeroException("Ділити на нуль не можна.");
            }

            nom = testnom;
            denom = testdenom;

            Normalize();
        }

        public long Format_Row(string num)
        {
            if (string.IsNullOrWhiteSpace(num))
            {
                throw new EmptyNumException("Число не може бути порожнім рядком.");
            }

            string original = num;
            num = num.Trim();
            int mark = 1;

            if (num[0] == '-')
            {
                mark *= -1;
                num = num.Substring(1);
            }

            if (num.Length == 0)
            {
                throw new EmptyNumException("Після знаку мінус відсутні цифри.");
            }

            StringBuilder formated = new StringBuilder();

            foreach (char c in num)
            {
                if (!char.IsDigit(c))
                {
                    throw new InvalidFracValueException($"Рядок містить недопустимий символ: '{c}'.");
                }

                formated.Append(c);
            }

            try
            {
                return long.Parse(formated.ToString()) * mark;
            }
            catch (OverflowException)
            {
                throw new FracOverflowException($"Число '{original}' виходить за межі типу long.");
            }
        }

        public bool Check_Denom(double denom)
        {
            return denom != 0;
        }

        public override string ToString()
        {
            Normalize();

            if (nom == 0)
            {
                return "0";
            }

            if (nom == denom)
            {
                return "1";
            }

            bool negative = false;
            long copy_nom = nom;
            long copy_denom = denom;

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
            long max = Math.Max(Math.Abs(nom), Math.Abs(denom));
            long min = Math.Min(Math.Abs(nom), Math.Abs(denom));

            while (min != 0)
            {
                long temp = min;
                min = max % min;
                max = temp;
            }

            return max == 0 ? 1 : max;
        }

        public long Least_Common_Denominator()
        {
            try
            {
                checked
                {
                    long GCD = Algoruthm_Evclid();
                    return (nom * denom) / GCD;
                }
            }
            catch (OverflowException)
            {
                throw new FracOverflowException("Переповнення під час обчислення найменшого спільного знаменника.");
            }
        }

        public void Normalize()
        {
            long Biggest_common = Algoruthm_Evclid();

            nom /= Biggest_common;
            denom /= Biggest_common;

            if (denom < 0)
            {
                nom *= -1;
                denom *= -1;
            }
        }

        public double DoubleValue()
        {
            return (double)nom / denom;
        }

        public static Work_with_fraction Plus(Work_with_fraction first_frac, Work_with_fraction second_frac)
        {
            if (first_frac == null || second_frac == null)
            {
                throw new InvalidFracValueException("Дроби для додавання не можуть бути null.");
            }

            try
            {
                checked
                {
                    long newNom = first_frac.nom * second_frac.denom + second_frac.nom * first_frac.denom;
                    long newDenom = first_frac.denom * second_frac.denom;
                    return new Work_with_fraction(newNom, newDenom);
                }
            }
            catch (OverflowException)
            {
                throw new FracOverflowException("Переповнення типу long під час додавання дробів.");
            }
        }

        public static Work_with_fraction Minus(Work_with_fraction first_frac, Work_with_fraction second_frac)
        {
            if (first_frac == null || second_frac == null)
            {
                throw new InvalidFracValueException("Дроби для віднімання не можуть бути null.");
            }

            try
            {
                checked
                {
                    long newNom = first_frac.nom * second_frac.denom - second_frac.nom * first_frac.denom;
                    long newDenom = first_frac.denom * second_frac.denom;
                    return new Work_with_fraction(newNom, newDenom);
                }
            }
            catch (OverflowException)
            {
                throw new FracOverflowException("Переповнення типу long під час віднімання дробів.");
            }
        }

        public static Work_with_fraction Multiply(Work_with_fraction first_frac, Work_with_fraction second_frac)
        {
            if (first_frac == null || second_frac == null)
            {
                throw new InvalidFracValueException("Дроби для множення не можуть бути null.");
            }

            try
            {
                checked
                {
                    long newNom = first_frac.nom * second_frac.nom;
                    long newDenom = first_frac.denom * second_frac.denom;
                    return new Work_with_fraction(newNom, newDenom);
                }
            }
            catch (OverflowException)
            {
                throw new FracOverflowException("Переповнення типу long під час множення дробів.");
            }
        }

        public static Work_with_fraction Divide(Work_with_fraction first_frac, Work_with_fraction second_frac)
        {
            if (first_frac == null || second_frac == null)
            {
                throw new InvalidFracValueException("Дроби для ділення не можуть бути null.");
            }

            if (second_frac.nom == 0)
            {
                throw new DenomDivideByZeroException("Неможливо поділити на нульовий дріб.");
            }

            try
            {
                checked
                {
                    long newNom = first_frac.nom * second_frac.denom;
                    long newDenom = first_frac.denom * second_frac.nom;
                    return new Work_with_fraction(newNom, newDenom);
                }
            }
            catch (OverflowException)
            {
                throw new FracOverflowException("Переповнення типу long під час ділення дробів.");
            }
        }

        public static Work_with_fraction CalcSum1(int n)
        {
            if (n < 1)
            {
                throw new InvalidFracValueException("Для CalcSum1 значення n має бути більше або дорівнювати 1.");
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
                throw new InvalidFracValueException("Для CalcSum2 значення n має бути більше або дорівнювати 2.");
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