using System;
using System.Numerics;

namespace ValidationCheck
{
    // Звичайний дріб: чисельник / знаменник (обидва BigInteger).
    // Окрім IMyNumber реалізує ще й IComparable<MyFrac>, щоб дроби можна було сортувати.
    public class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
    {
        private readonly BigInteger nom;
        private readonly BigInteger denom;

        public BigInteger Nom { get { return nom; } }
        public BigInteger Denom { get { return denom; } }

        // Основний конструктор. Дріб одразу скорочується, а знаменник робиться додатнім.
        public MyFrac(BigInteger nom, BigInteger denom)
        {
            if (denom.IsZero)
                throw new DivideByZeroException("Знаменник дробу не може дорівнювати нулю.");

            if (denom.Sign < 0)
            {
                nom = -nom;
                denom = -denom;
            }

            BigInteger gcd = BigInteger.GreatestCommonDivisor(nom, denom);
            if (!gcd.IsOne && !gcd.IsZero)
            {
                nom = nom / gcd;
                denom = denom / gcd;
            }

            this.nom = nom;
            this.denom = denom;
        }

        // Зручний конструктор для маленьких чисел.
        public MyFrac(int nom, int denom) : this(new BigInteger(nom), new BigInteger(denom))
        {
        }

        // Ціле число як дріб n/1.
        public MyFrac(int whole) : this(new BigInteger(whole), BigInteger.One)
        {
        }

        // Приблизне дійсне значення (як радив викладач - read-only property).
        public double DoubleValue
        {
            get { return (double)nom / (double)denom; }
        }

        // a/b + c/d = (ad + bc) / bd
        public MyFrac Add(MyFrac that)
        {
            return new MyFrac(this.nom * that.denom + this.denom * that.nom,
                              this.denom * that.denom);
        }

        // a/b - c/d = (ad - bc) / bd
        public MyFrac Subtract(MyFrac that)
        {
            return new MyFrac(this.nom * that.denom - this.denom * that.nom,
                              this.denom * that.denom);
        }

        // a/b * c/d = ac / bd
        public MyFrac Multiply(MyFrac that)
        {
            return new MyFrac(this.nom * that.nom, this.denom * that.denom);
        }

        // (a/b) / (c/d) = ad / bc
        public MyFrac Divide(MyFrac that)
        {
            if (that.nom.IsZero)
                throw new DivideByZeroException("Ділення на дріб, що дорівнює нулю.");

            return new MyFrac(this.nom * that.denom, this.denom * that.nom);
        }

        // Знаменники завжди додатні, тому можна порівнювати навхрест.
        public int CompareTo(MyFrac that)
        {
            if (that == null) return 1;
            return (this.nom * that.denom).CompareTo(that.nom * this.denom);
        }

        public override string ToString()
        {
            return nom + "/" + denom;
        }

        public override bool Equals(object obj)
        {
            MyFrac other = obj as MyFrac;
            return other != null && this.nom == other.nom && this.denom == other.denom;
        }

        public override int GetHashCode()
        {
            return nom.GetHashCode() ^ denom.GetHashCode();
        }

        // Перевантаження операторів - для зручного синтаксису (в інтерфейсі їх не можна).
        public static MyFrac operator +(MyFrac f1, MyFrac f2) { return f1.Add(f2); }
        public static MyFrac operator -(MyFrac f1, MyFrac f2) { return f1.Subtract(f2); }
        public static MyFrac operator *(MyFrac f1, MyFrac f2) { return f1.Multiply(f2); }
        public static MyFrac operator /(MyFrac f1, MyFrac f2) { return f1.Divide(f2); }
    }
}
