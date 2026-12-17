using System;
using System.Text;

namespace Test
{
    public class ExpressionResults
    {
        public void ExpressionResult()
        {
            var result11 = StringBuilder.MoveChunks(new StringBuilder());
            var result12 = StringBuilder.MoveChunks(new StringBuilder(10));
            var result13 = StringBuilder.MoveChunks(new StringBuilder(10, 100));
            var result14 = StringBuilder.MoveChunks(new StringBuilder("one"));
            var result15 = StringBuilder.MoveChunks(new StringBuilder("one", 1, 1, 10));
        }

        public void NoDetection(StringBuilder source)
        {
            var result11 = StringBuilder.MoveChunks(source);

            StringBuilder.MoveChunks(new StringBuilder());
            StringBuilder.MoveChunks(new StringBuilder(10));
            StringBuilder.MoveChunks(new StringBuilder(10, 100));
            StringBuilder.MoveChunks(new StringBuilder("one"));
            StringBuilder.MoveChunks(new StringBuilder("one", 1, 1, 10));
        }
    }
}