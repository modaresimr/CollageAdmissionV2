using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mehr.Setting
{
    public interface ISettingProvider
    {
        string this[string key] { get; }
    }
}
