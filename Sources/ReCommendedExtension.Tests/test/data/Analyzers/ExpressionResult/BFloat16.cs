using System;
using System.Numerics;

namespace Test
{
    public class ExpressionResults
    {
        public void ExpressionResult(BFloat16 number)
        {
            var result11 = number.Equals(null);
        }

        public void NoDetection(BFloat16 number)
        {
            number.Equals(null);
        }
    }
}