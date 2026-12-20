using System;

namespace Test
{
    public class Arguments
    {
        public void RedundantArgument(Random r)
        {
            var result = r.NextInteger(byte{caret}.MaxValue);
        }
    }
}