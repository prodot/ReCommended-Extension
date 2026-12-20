using System;

namespace Test
{
    public class Arguments
    {
        public void RedundantArgument(Random r)
        {
            var result = r.NextInteger(0{caret}, short.MaxValue);
        }
    }
}