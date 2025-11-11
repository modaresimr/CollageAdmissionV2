using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mehr.Http{
    public static class HttpUtils {

        public static HttpWebResponse Post(string url, string postData, CookieContainer cookie, string contentType = "application/x-www-form-urlencoded") {
            System.Net.ServicePointManager.Expect100Continue = false;
            var wreq = (HttpWebRequest)WebRequest.Create(url);
            wreq.Method = "POST";
            wreq.ContentType = contentType;
            var data = new ASCIIEncoding().GetBytes(postData);
            wreq.ContentLength = data.Length;
            wreq.CookieContainer = cookie;
            wreq.AllowWriteStreamBuffering = true;
            var myStream = wreq.GetRequestStream();
            myStream.Write(data, 0, data.Length);
            myStream.Close();
            return wreq.GetResponse() as HttpWebResponse;
        }

        public static HttpWebResponse Get(string url, CookieContainer cookie) {
            System.Net.ServicePointManager.Expect100Continue = false;
            var wreq = (HttpWebRequest)WebRequest.Create(url);
            wreq.AllowWriteStreamBuffering = true;
            wreq.CookieContainer = cookie;
            return wreq.GetResponse() as HttpWebResponse;
        }
        public static WebResponse Get(string url)
        {
            System.Net.ServicePointManager.Expect100Continue = false;
            var wreq = WebRequest.Create(url);
            
            if(wreq is HttpWebRequest)
                ((HttpWebRequest)wreq).UserAgent = "Mozilla/5.0 (compatible; MSIE 9.0; Windows NT 6.1; WOW64; Trident/5.0)";
            return wreq.GetResponse();
        }
        public static string GetHtml(this WebResponse response)
        {
            return new StreamReader(response.GetResponseStream()).ReadToEnd();
        }
        public static string GetResponseHtml(string url)
        {
            System.Net.ServicePointManager.Expect100Continue = false;
            var wreq = WebRequest.Create(url);
            return new StreamReader(wreq.GetResponse().GetResponseStream()).ReadToEnd();
        }
    }
}
