using System;

namespace _9
{
    public static class MathFunctions
    {
        private const double Epsilon = 1e-12;
        private const double Tolerance = 1e-10;

        private static double ReduceAngle(double x)
        {
            double twoPi = 2 * Math.PI;
            x %= twoPi;
            if (x < 0) x += twoPi;
            return x;
        }

        public static double Sin(double x)
        {
            x = ReduceAngle(x);
            double term = x;
            double sum = term;
            int n = 1;
            while (Math.Abs(term) > Epsilon)
            {
                term *= -x * x / ((2 * n) * (2 * n + 1));
                sum += term;
                n++;
            }
            return sum;
        }

        public static double Cos(double x)
        {
            x = ReduceAngle(x);
            double term = 1;
            double sum = term;
            int n = 1;
            while (Math.Abs(term) > Epsilon)
            {
                term *= -x * x / ((2 * n - 1) * (2 * n));
                sum += term;
                n++;
            }
            return sum;
        }

        public static double Tan(double x)
        {
            double cos = Cos(x);
            if (Math.Abs(cos) < Tolerance)
                return double.PositiveInfinity * Math.Sign(Sin(x));
            return Sin(x) / cos;
        }

        public static double Csc(double x)
        {
            double sin = Sin(x);
            if (Math.Abs(sin) < Tolerance)
                return double.PositiveInfinity * Math.Sign(sin);
            return 1.0 / sin;
        }

        public static double Sec(double x)
        {
            double cos = Cos(x);
            if (Math.Abs(cos) < Tolerance)
                return double.PositiveInfinity * Math.Sign(cos);
            return 1.0 / cos;
        }

        public static double Cot(double x)
        {
            double sin = Sin(x);
            if (Math.Abs(sin) < Tolerance)
                return double.PositiveInfinity * Math.Sign(Cos(x));
            return Cos(x) / sin;
        }
    }
}