using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Mehr.Web.Mvc.Validation
{
    public class NationalCodeAttribute : ValidationAttribute
    {
        const long fix10One = 1111111111;
        static long[] SameNums = new long[]{
            fix10One * 0,
            fix10One * 1,
            fix10One * 2,
            fix10One * 3,
            fix10One * 4,
            fix10One * 5,
            fix10One * 6,
            fix10One * 7,
            fix10One * 8,
            fix10One * 9,
        };

        const char ZeroChar = '0';

        public override bool IsValid(object value)
        {
            if (value == null) return true;

            string stringValue = Convert.ToString(value);
            long longValue;
            if (stringValue.Length != 10 ||
                !long.TryParse(stringValue, out longValue) ||
                SameNums.Contains(longValue))
                return false;

            long sum = (int)(stringValue[0] - ZeroChar) * 10 +
                (int)(stringValue[1] - ZeroChar) * 9 +
                (int)(stringValue[2] - ZeroChar) * 8 +
                (int)(stringValue[3] - ZeroChar) * 7 +
                (int)(stringValue[4] - ZeroChar) * 6 +
                (int)(stringValue[5] - ZeroChar) * 5 +
                (int)(stringValue[6] - ZeroChar) * 4 +
                (int)(stringValue[7] - ZeroChar) * 3 +
                (int)(stringValue[8] - ZeroChar) * 2;

            long c = (int)(stringValue[9] - ZeroChar);
            long r = sum % 11;

            if (r == 0 || r == 1)
                return c == r;
            else
                return c + r == 11;
        }
    }
}
