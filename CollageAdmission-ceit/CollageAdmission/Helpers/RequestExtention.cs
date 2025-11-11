using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CollageAdmission.Helpers
{

    public static class RequestExtention
    {
        public static void Shuffle<T>(this IList<T> list)
        {
            var rng = new Random((int) DateTime.Now.Ticks);
            var n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
        public static DataModel.User GetUser(this HttpRequestBase request, bool forceRefresh = false)
        {

            var username = HttpContext.Current.User.Identity.Name;
            if (request.IsAuthenticated)
            {
                if (forceRefresh)
                    Cache.Instance().Remove("Login_" + username);
                return Cache.Instance().Get("Login_" + username, p => GetUser(username), null);
            }
            return null;
        }
        public static DataModel.User GetUser(this HttpRequest request, bool forceRefresh = false)
        {
            var username = HttpContext.Current.User.Identity.Name;
            if (request.IsAuthenticated)
            {
                if (forceRefresh)
                    Cache.Instance().Remove("Login_" + username);
                return Cache.Instance().Get("Login_" + username, p => GetUser(username), null);
            }
            return null;

        }
        private static DataModel.User GetUser(string username)
        {
            return new DataModel.Entities().Users.FirstOrDefault(p => p.UserName == username);
        }

    }
}