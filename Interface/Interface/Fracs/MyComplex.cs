using System;

namespace LabInterfaces
{
    public class MyComplex : IMyNumber<MyComplex>
    {
        private double re;
        private double im;

        public MyComplex(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public MyComplex(double re) : this(re, 0.0)
        {
        }

        public MyComplex Add(MyComplex that)
        {
            return new MyComplex(this.re + that.re, this.im + that.im);
        }

        public MyComplex Subtract(MyComplex that)
        {
            return new MyComplex(this.re - that.re, this.im - that.im);
        }

        public MyComplex Multiply(MyComplex that)
        {
            double newRe = this.re * that.re - this.im * that.im;
            double newIm = this.re * that.im + this.im * that.re;
            return new MyComplex(newRe, newIm);
        }

        public MyComplex Divide(MyComplex that)
        {
            double denominator = that.re * that.re + that.im * that.im;
            if (denominator == 0)
            {
                throw new DivideByZeroException("Спроба ділення на нульове комплексне число.");
            }

            double newRe = (this.re * that.re + this.im * that.im) / denominator;
            double newIm = (this.im * that.re - this.re * that.im) / denominator;
            return new MyComplex(newRe, newIm);
        }

        public override string ToString()
        {
            if (im >= 0)
                return $"{re}+{im}i";
            else
                return $"{re}{im}i"; // мінус підставиться автоматично
        }
    }
}
