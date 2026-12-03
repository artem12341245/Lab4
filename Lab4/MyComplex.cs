using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    public class MyComplex : IMyNumber<MyComplex>
    {
        private double re;
        private double im;
        public MyComplex(double real, double im)
        {
            this.re = real;
            this.im = im;
        }
        public MyComplex Add(MyComplex other)
        {
            return new MyComplex(this.re + other.re, this.im + other.im);
        }

        public MyComplex Subtract(MyComplex other)
        {
            return new MyComplex(this.re - other.re, this.im - other.im);
        }

        public MyComplex Multiply(MyComplex other)
        {
            double newRe = this.re * other.re - this.im * other.im;
            double newIm = this.re * other.im + this.im * other.re;
            return new MyComplex(newRe, newIm);
        }

        public MyComplex Divide(MyComplex other)
        {
            double denominator = other.re * other.re + other.im * other.im;
            if (denominator == 0)
            {
                throw new DivideByZeroException();
            }

            double newRe = (this.re * other.re + this.im * other.im) / denominator;
            double newIm = (this.im * other.re - this.re * other.im) / denominator;
            return new MyComplex(newRe, newIm);
        }
        public override string ToString()
        {
            if (im >= 0)
            {
                return re + "+" + im + "i";
            }
            return re + "" + im + "i";
        }
    }
}
