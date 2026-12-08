using LabInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

namespace Interface.Fracs
{
    public class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
    {
        private BigInteger nom;
        private BigInteger denom;

        // базовий конструктор
        public MyFrac(BigInteger nom,BigInteger denom)
        {
            if (denom==0)
            {
                throw new DivideByZeroException("Знаменник не може дорівнювати нулю.");
            }

            if (denom < 0)
            {
                nom = -nom;
                denom = -denom;
            }

            BigInteger gd = FindGreatestCommonDenominator(nom, denom);
            this.nom = nom / gd;
            this.denom = denom / gd;
        }

        public MyFrac(int nom, int denom) : this((BigInteger)nom, (BigInteger)denom)
        {
        }

        // створюєм дріб для тестів
        public MyFrac(int nom) : this((BigInteger)nom, BigInteger.One)
        {
        }

        public MyFrac Add(MyFrac that)
        {
            return new MyFrac(this.nom * that.denom + that.nom * this.denom, this.denom * that.denom);
        }

        public MyFrac Subtract(MyFrac that)
        {
            return new MyFrac(this.nom * that.denom - that.nom * this.denom, this.denom * that.denom);
        }

        public MyFrac Multiply(MyFrac that)
        {
            return new MyFrac(this.nom * that.nom, this.denom * that.denom);
        }

        public MyFrac Divide(MyFrac that)
        {
            if (that.nom == 0)
            {
                throw new DivideByZeroException("Спроба ділення на нульовий дріб.");
            }
            return new MyFrac(this.nom * that.denom, this.denom * that.nom);
        }

        private BigInteger FindGreatestCommonDenominator(BigInteger a, BigInteger b)
        {
            a = BigInteger.Abs(a);
            b = BigInteger.Abs(b);
            while (b != 0)
            {
                BigInteger temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public int CompareTo(MyFrac that)
        {
            if (that == null) return 1;
            // Порівнюємо a/b та c/d через a*d та c*b (знаменники завжди > 0)
            BigInteger left = this.nom * that.denom;
            BigInteger right = that.nom * this.denom;

            if (left < right) return -1;
            if (left > right) return 1;
            return 0;
        }
        public override string ToString()
        {
            return $"{nom}/{denom}";
        }
    }
}
