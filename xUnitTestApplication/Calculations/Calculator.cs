using System;
using System.Collections.Generic;
using System.Text;

namespace Calculations
{
    public class Calculator
    {
        public int Add(int num_1,int num_2)
        {
            return num_1 + num_2;
        }

        public decimal sumDecimalNumber(decimal num_1,decimal num_2)
        {
            var sum = num_1 + num_2;
            return Math.Round(sum, 2);
        }

    }
}
