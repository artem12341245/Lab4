namespace Lab4
{
    internal class Program
    {
        static void testAPlusBSquare<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + "===");
            T aPlusB = a.Add(b);
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("(a + b) = " + aPlusB);
            Console.WriteLine("(a+b)^2 = " + aPlusB.Multiply(aPlusB));
            Console.WriteLine("===");
            T curr = a.Multiply(a);
            Console.WriteLine("a^2 = " + curr);
            T wholeRightPart = curr;
            curr = a.Multiply(b);
            curr = curr.Add(curr);
            Console.WriteLine("2*a*b = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            curr = b.Multiply(b);
            Console.WriteLine("b^2 = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);
            Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + "===");
        }

        static void testSquaresDifference<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a-b)^2 and (a^2-b^2)/(a+b) with a = " + a + ", b = " + b + "===");
            T diff = a.Subtract(b);
            T leftPart = diff.Multiply(diff);
            T aSq = a.Multiply(a);
            T bSq = b.Multiply(b);
            T num = aSq.Subtract(bSq);
            T den = a.Add(b);
            T rightPart = num.Divide(den);
            Console.WriteLine("(a-b)^2 = " + leftPart);
            Console.WriteLine("(a^2-b^2)/(a+b) = " + rightPart);
            Console.WriteLine("=== Finishing testing ===");
        }

        static void Main(string[] args)
        {
            testAPlusBSquare(new MyFrac(1, 3), new MyFrac(1, 6));
            testAPlusBSquare(new MyComplex(1, 3), new MyComplex(1, 6));

            testSquaresDifference(new MyFrac(1, 2), new MyFrac(1, 4));
            testSquaresDifference(new MyComplex(2, 1), new MyComplex(1, 1));

            try
            {
                new MyFrac(1, 2).Divide(new MyFrac(0, 1));
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Caught DivideByZeroException for MyFrac");
            }

            try
            {
                new MyComplex(1, 2).Divide(new MyComplex(0, 0));
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Caught DivideByZeroException for MyComplex");
            }

            List<MyFrac> fracs = new List<MyFrac>
            {
                new MyFrac(1, 2),
                new MyFrac(1, 3),
                new MyFrac(3, 4),
                new MyFrac(-1, 2)
            };
            fracs.Sort();
            Console.WriteLine("Sorted fracs: " + string.Join(", ", fracs));
        }
    }
}
