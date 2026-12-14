using System;
using System.Runtime.InteropServices;

namespace Test
{
    public class ExpressionResults
    {
        public void ExpressionResult(NFloat number)
        {
            var result11 = number.Equals(null);
        }

        public void NoDetection(NFloat number)
        {
            number.Equals(null);
        }
    }
}