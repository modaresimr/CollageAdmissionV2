using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.Mvc.Ajax;
using System.Web.Mvc.Html;

namespace Mehr.Web.Mvc.Html
{
    public static class AjaxExtensions
    {
        public static MvcForm EnhancedForm(this AjaxHelper ajaxHelper, ActionResult result, string formId, bool replace, AjaxOptions ajaxOptions = null, IDictionary<string, object> htmlAttributes = null)
        {
            if (ajaxOptions == null)
                ajaxOptions = new AjaxOptions();
            if (htmlAttributes == null)
                htmlAttributes = new Dictionary<string, object>();

            if (htmlAttributes.ContainsKey("id"))
                htmlAttributes["id"] = formId;
            else
                htmlAttributes.Add("id", formId);
            if (replace)
                ajaxOptions.UpdateTargetId = formId;

            ajaxOptions.OnBegin = "showAjaxLoader('" + formId + "');" + ajaxOptions.OnBegin;
            ajaxOptions.OnComplete = "hideAjaxLoader('" + formId + "');" + ajaxOptions.OnComplete;

            return ajaxHelper.BeginForm(result, ajaxOptions, htmlAttributes);
        }
        //
        // Summary:
        //     Returns an anchor element that contains the URL to the specified action method;
        //     when the action link is clicked, the action method is invoked asynchronously
        //     by using JavaScript.
        //
        // Parameters:
        //   ajaxHelper:
        //     The AJAX helper.
        //
        //   linkText:
        //     The inner text of the anchor element.
        //
        //   actionName:
        //     The name of the action method.
        //
        //   controllerName:
        //     The name of the controller.
        //
        //   routeValues:
        //     An object that contains the parameters for a route. The parameters are retrieved
        //     through reflection by examining the properties of the object. This object
        //     is typically created by using object initializer syntax.
        //
        //   ajaxOptions:
        //     An object that provides options for the asynchronous request.
        //
        // Returns:
        //     An anchor element.
        //
        // Exceptions:
        //   System.ArgumentException:
        //     The linkText parameter is null or empty.
        public static MvcHtmlString EnhancedActionLink(this AjaxHelper ajaxHelper, string linkText, string actionName,
                                               string controllerName, object routeValues, string id, AjaxOptions ajaxOptions = null, IDictionary<string, object> htmlAttributes = null)
        {
            if (ajaxOptions == null)
                ajaxOptions = new AjaxOptions();


            ajaxOptions.UpdateTargetId = id;

            ajaxOptions.OnBegin = "showAjaxLoader('" + id + "');" + ajaxOptions.OnBegin;
            ajaxOptions.OnComplete = "hideAjaxLoader('" + id + "');" + ajaxOptions.OnComplete;

            
            var link = ajaxHelper.ActionLink(linkText, actionName, controllerName, routeValues, ajaxOptions);
            var wrapper = "<div id='" + id + "'>" + link.ToHtmlString() + "</div>";
            return new MvcHtmlString(wrapper);
        }
    }
}
