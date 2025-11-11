using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Caching;

namespace CollageAdmission.Helpers
{
    public class Cache
    {

        private Cache()
        {

        }
        private static Cache cache = new Cache();

        public static Cache Instance()
        {
            return cache;
        }
        public T Get<T>(string key, Func<string, T> builder, DateTime? absoluteExpiration = null, TimeSpan? slidingExpiration = null, CacheItemRemovedCallback onRemoveCallback = null)
        {
            return Get(HttpRuntime.Cache, key, () => builder(key), absoluteExpiration, slidingExpiration, onRemoveCallback);
        }
        public bool Remove(string key)
        {
            return HttpRuntime.Cache.Remove(key) != null;
        }

        private static T Get<T>(System.Web.Caching.Cache cache, string key, Func<T> builder, DateTime? absoluteExpiration = null, TimeSpan? slidingExpiration = null, CacheItemRemovedCallback onRemoveCallback = null)
        {
            lock (cache)
            {
                object value = cache[key];
                if (value == null)
                {
                    value = builder();
                    cache.Remove(key);
                    //  if (value != null)

                    cache.Add(
                        key,
                        value,
                        null,
                        absoluteExpiration ?? System.Web.Caching.Cache.NoAbsoluteExpiration,
                        slidingExpiration ?? System.Web.Caching.Cache.NoSlidingExpiration,
                        System.Web.Caching.CacheItemPriority.Normal, onRemoveCallback
                        );
                }

                return (T)(value ?? default(T));
            }
        }
    }
}