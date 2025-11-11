using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.IO;
using System.Web;
using System.Net;

namespace Mehr.Web.Mvc
{
    public static class ControllerExtensions
    {
        public static FileStreamResult CopyStream(this Controller controller, string url, string authCockieName)
        {

            WebClient client = new WebClient();
            if (HttpContext.Current.Request.Cookies.AllKeys.Contains(authCockieName))
            {
                string cockieValue = HttpContext.Current.Request.Cookies[authCockieName].Value;
                if (!string.IsNullOrWhiteSpace(cockieValue))
                    client.Headers.Add("Cookie: " + authCockieName + "=" + cockieValue);
            }

            Stream stream = null;
            try { stream = client.OpenRead(url); }
            catch
            {
                try { stream = client.OpenRead(url); }
                catch { stream = client.OpenRead(url); }
            }

            string contentType = client.ResponseHeaders["Content-Type"];
            if (string.IsNullOrWhiteSpace(contentType))
                contentType = "text/html";
            return new FileStreamResult(stream, contentType)
            {

            };
        }

        public static HtmlHelper GetHtmlHelper(this Controller controller)
        {
            var viewContext = new ViewContext(controller.ControllerContext, new FakeView(), controller.ViewData, controller.TempData, TextWriter.Null);
            return new HtmlHelper(viewContext, new ViewPage());
        }

        class FakeView : IView
        {
            public void Render(ViewContext viewContext, TextWriter writer)
            { throw new InvalidOperationException(); }
        }
    }

}
