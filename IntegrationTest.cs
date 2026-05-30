using _9;
using System;
using System.Collections.Generic;

namespace _9
{
    public class IntegrationTest
    {
        public struct TestResult
        {
            public string TestName { get; set; }
            public double X { get; set; }
            public double Expected { get; set; }
            public double Actual { get; set; }
            public double Error { get; set; }
            public bool Passed { get; set; }
        }

        public static List<TestResult> RunAllTests(double[] xValues)
        {
            var results = new List<TestResult>();
            foreach (double x in xValues)
            {
                results.Add(TestIdentity("csc(x) * sin(x) = 1", x,
                    () => MathFunctions.Csc(x) * MathFunctions.Sin(x), 1.0));

                results.Add(TestIdentity("sec(x) * cos(x) = 1", x,
                    () => MathFunctions.Sec(x) * MathFunctions.Cos(x), 1.0));

                results.Add(TestIdentity("tan(x) * cot(x) = 1", x,
                    () => MathFunctions.Tan(x) * MathFunctions.Cot(x), 1.0));

                results.Add(TestIdentity("sin²(x) + cos²(x) = 1", x,
                    () => Math.Pow(MathFunctions.Sin(x), 2) + Math.Pow(MathFunctions.Cos(x), 2), 1.0));
            }
            return results;
        }

        private static TestResult TestIdentity(string name, double x, Func<double> actualFunc, double expected)
        {
            double actual;
            try
            {
                actual = actualFunc();
            }
            catch
            {
                actual = double.NaN;
            }

            bool isInfinity = double.IsInfinity(actual) || double.IsInfinity(expected);
            double error = isInfinity ? (actual == expected ? 0.0 : double.NaN) : Math.Abs(actual - expected);
            bool passed = isInfinity ? actual == expected : error < 1e-9;

            return new TestResult
            {
                TestName = name,
                X = x,
                Expected = expected,
                Actual = actual,
                Error = error,
                Passed = passed
            };
        }
    }
}