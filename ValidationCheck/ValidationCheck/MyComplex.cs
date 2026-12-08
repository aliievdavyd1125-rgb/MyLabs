using System;
using System.Globalization;

namespace ValidationCheck
{
    // Комплексне число re + im*i (обидві частини double).
    // IComparable тут навмисно НЕ реалізуємо - для комплексних чисел немає природного порядку.
    public class MyComplex : IMyNumber<MyComplex>
    {
        private readonly double re;
        private readonly double im;

        public double Re { get { return re; } }
        public double Im { get { return im; } }

        public MyComplex(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        // Лише дійсна частина, уявна = 0.
        public MyComplex(double re) : this(re, 0.0)
        {
        }

        // (a + c) + (b + d)i
        public MyComplex Add(MyComplex that)
        {
            return new MyComplex(this.re + that.re, this.im + that.im);
        }

        // (a - c) + (b - d)i
        public MyComplex Subtract(MyComplex that)
        {
            return new MyComplex(this.re - that.re, this.im - that.im);
        }

        // (ac - bd) + (ad + bc)i
        public MyComplex Multiply(MyComplex that)
        {
            return new MyComplex(this.re * that.re - this.im * that.im,
                                 this.re * that.im + this.im * that.re);
        }

        // (ac + bd)/(c^2 + d^2) + (bc - ad)/(c^2 + d^2) i
        public MyComplex Divide(MyComplex that)
        {
            double denominator = that.re * that.re + that.im * that.im;
            if (denominator == 0.0)
                throw new DivideByZeroException("Ділення на комплексний нуль.");

            return new MyComplex((this.re * that.re + this.im * that.im) / denominator,
                                 (this.im * that.re - this.re * that.im) / denominator);
        }

        // Формат: 1+3i, -8+6i, 2-5i
        public override string ToString()
        {
            string reStr = re.ToString(CultureInfo.InvariantCulture);
            string imStr = Math.Abs(im).ToString(CultureInfo.InvariantCulture);
            string sign = (im < 0) ? "-" : "+";
            return reStr + sign + imStr + "i";
        }

        public override bool Equals(object obj)
        {
            MyComplex other = obj as MyComplex;
            return other != null && this.re == other.re && this.im == other.im;
        }

        public override int GetHashCode()
        {
            return re.GetHashCode() ^ im.GetHashCode();
        }

        public static MyComplex operator +(MyComplex c1, MyComplex c2) { return c1.Add(c2); }
        public static MyComplex operator -(MyComplex c1, MyComplex c2) { return c1.Subtract(c2); }
        public static MyComplex operator *(MyComplex c1, MyComplex c2) { return c1.Multiply(c2); }
        public static MyComplex operator /(MyComplex c1, MyComplex c2) { return c1.Divide(c2); }
    }
}
