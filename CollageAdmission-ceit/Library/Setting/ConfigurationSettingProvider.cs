using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace Mehr.Setting
{
    public class ConfigurationSettingProvider : ISettingProvider
    {
        public virtual string this[string key]
        {
            get
            {
                return ConfigurationManager.AppSettings[key];
            }
        }
    }
}
