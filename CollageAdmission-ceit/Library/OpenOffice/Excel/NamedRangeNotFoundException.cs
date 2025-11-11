using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mehr.OpenOffice.Excel
{
    public class NamedRangeNotFoundException : ApplicationException
    {
        public NamedRangeNotFoundException(string message) : base(message)
        {
        }

        public NamedRangeNotFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
