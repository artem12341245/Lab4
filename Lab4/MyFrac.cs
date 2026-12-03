using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    public class MyFrac : IMyNumber<MyFrac> , IComparable<MyFrac>
    {
        private BigInteger nom;
        private BigInteger denom;
        public MyFrac (BigInteger nom, BigInteger denom)
        {
            if(denom == 0)
            {
                throw new DivideByZeroException();
            }
            if(denom < 0)
            {
                nom = -nom;
                denom = -denom;
            }
            BigInteger gcd = BigInteger.GreatestCommonDivisor(BigInteger.Abs(nom), denom);
            this.nom = nom / gcd;
            this.denom = denom / gcd;
        }
        public MyFrac(int nom, int denom) : this(new BigInteger(nom), new BigInteger(denom))
        {
        }
        public MyFrac Add(MyFrac other)
        {
            BigInteger newNom = this.nom * other.denom + other.nom * this.denom;
            BigInteger newDenom = this.denom * other.denom;
            return new MyFrac(newNom, newDenom);
        }
        public MyFrac Subtract(MyFrac other)
        {
            BigInteger newNom = this.nom * other.denom - other.nom * this.denom;
            BigInteger newDenom = this.denom * other.denom;
            return new MyFrac(newNom, newDenom);
        }
        public MyFrac Multiply(MyFrac other)
        {
            return new MyFrac(this.nom * other.nom, this.denom * other.denom);
        }
        public MyFrac Divide(MyFrac other)
        {
            if (other.nom == 0)
            {
                throw new DivideByZeroException();
            }
            return new MyFrac(this.nom * other.denom, this.denom * other.nom);
        }
        public int CompareTo(MyFrac other)
        {
            if (other == null)
            {
                return 1;
            }

            BigInteger left = this.nom * other.denom;
            BigInteger right = other.nom * this.denom;
            return left.CompareTo(right);
        }
        public override string ToString()
        {
            return nom + "/" + denom;
        }
    }
}
