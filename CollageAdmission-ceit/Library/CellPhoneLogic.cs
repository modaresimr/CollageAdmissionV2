using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mehr;

namespace Mehr
{
    public static class CellPhoneLogic
    {
        public static string UnifyCellPhoneFormat(string cellPhone)
        {
            cellPhone = cellPhone.TrimSignleWord();
            if (cellPhone != null)
                if (cellPhone.Length == 10)
                    cellPhone = "98" + cellPhone;
                else if (cellPhone.Length == 11 && cellPhone[0] == '0')
                    cellPhone = "98" + cellPhone.Substring(1);
                else if (cellPhone.Length > 12)
                    if (cellPhone.StartsWith("00"))
                        cellPhone = cellPhone.Substring(2);
                    else if (cellPhone[0] == '+')
                        cellPhone = cellPhone.Substring(1);
            return cellPhone;
        }

        public static bool IsValid(string cellPhone)
        {
            long val;
            return cellPhone != null && cellPhone.Length == 12 && long.TryParse(cellPhone, out val);
        }

        public static bool IsIrCellPhone(string cellPhone)
        {
            return cellPhone.StartsWith("989");
        }

        public static long? ConvertToUnifiedIrCellPhone(string cellPhone, long? defaultValue = null, bool inludeIranAreeaCode = true)
        {
            var shaped = UnifyCellPhoneFormat(cellPhone);
            if (IsValid(shaped) && IsIrCellPhone(shaped))
            {
                if (inludeIranAreeaCode)
                    return long.Parse(shaped);
                else
                    return long.Parse(shaped.Substring(2));
            }

            return defaultValue;
        }
    }
}
