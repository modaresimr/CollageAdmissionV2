using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mehr.Setting
{
    public static class SettingReader
    {
        public static string Get(string settingKey, string defaultValue)
        {
            return Get(settingKey) ?? defaultValue;
        }

        public static TValue Get<TValue>(string settingKey, TValue defaultValueOnNotFound = default(TValue), bool throwExceptionOnNotFound = false)
        {
            var valueString = Get(settingKey);
            if (valueString != null)
            {
                if (typeof(TValue) == typeof(Guid))
                    return (TValue)Convert.ChangeType(Guid.Parse(valueString), typeof(Guid));
                else if (typeof(TValue) == typeof(Type))
                    return (TValue)(object)Type.GetType(valueString, throwExceptionOnNotFound);
                else
                    return (TValue)Convert.ChangeType(valueString, typeof(TValue));
            }
            else if (throwExceptionOnNotFound)
                throw new InvalidOperationException("Setting key '" + settingKey + "' value not found!");
            else
                return defaultValueOnNotFound;
        }

        private static string Get(string settingKey)
        {
            ISettingProvider settingProvider = null;
            if (ServiceLocator.Current != null)
            {
                settingProvider = ServiceLocator.ResolveOnCurrentInstance<ISettingProvider, ConfigurationSettingProvider>();
            }
            if (settingProvider != null)
                return settingProvider[settingKey];
            return null;
        }
    }
}
