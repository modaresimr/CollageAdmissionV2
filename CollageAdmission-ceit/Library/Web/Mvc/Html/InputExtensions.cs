using System;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Web.Routing;
using System.Collections;
using System.Web.Script.Serialization;
using System.Web;
using System.Web.Caching;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Mehr.Reflection;
using Mehr.DataAnnotations;

namespace Mehr.Web.Mvc.Html
{
    public static class InputExtensions
    {
        //public static class AutoCompleteListOptions
        //{
        //    public static string InputClassName = "acList";
        //    public static string InputPostfix = ".Text";
        //    public static string IdPostfix = "Id";
        //    public static string OptionsPostfix = ".Op";
        //    public static string FindActionName = "Find";
        //}

        public static MvcHtmlString DateFor<TModel>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, long>> expression)
        {
            long value = (long)(ModelMetadata.FromLambdaExpression(expression, htmlHelper.ViewData).Model);
            var inputName = ExpressionHelper.GetExpressionText(expression);

            return htmlHelper.DateFor(inputName, value);
        }

        public static MvcHtmlString DateFor<TModel>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, long?>> expression)
        {
            long? value = (long?)(ModelMetadata.FromLambdaExpression(expression, htmlHelper.ViewData).Model);
            var inputName = ExpressionHelper.GetExpressionText(expression);

            return htmlHelper.DateFor(inputName, value ?? 0);
        }

        public static MvcHtmlString DateFor(this HtmlHelper htmlHelper, string inputName, long value)
        {
            var attrs = new { @class = "pdate" };
            if (value != 0)
            {
                string formattedValue = PersianDateTime.FromLong(value).ToStringNonLocalized("d");
                return htmlHelper.TextBox(inputName, formattedValue, attrs);
            }
            else
                return htmlHelper.TextBox(inputName, null, htmlAttributes: attrs);
        }

        public static MvcHtmlString GridData(this HtmlHelper htmlHelper, string name, IEnumerable value)
        {
            return htmlHelper.Hidden(name, new JavaScriptSerializer().Serialize(value));
        }

        public const string captchaHtmlTemplate = @"<span class=""_dpart captcha"">" +
            "<input type=\"hidden\" name=\"captcha-guid\" value=\"{0}\"  />" +
            @"<img src=""{1}"" alt=""CAPTCHA"" width=""{2}""  height=""{3}"" class=""captcha"" />" +
            @"<a class=""_dpartLoader captchaReload"" href=""{4}"" title=""جهت تغییر تصویر اینجا را کلیک کنید""><img src=""{5}""/></a>" +
            "</span>";

        public static string CaptchaImageHtml(int height, int width, string refreshImageRelativeUrl)
        {
            CaptchaImage image = new CaptchaImage { Height = height, Width = width, };
            HttpRuntime.Cache.Add(image.UniqueId, image, null, DateTime.Now.AddSeconds(Mehr.Web.Mvc.CaptchaImage.CacheTimeOut),
                Cache.NoSlidingExpiration, CacheItemPriority.Default, null);

            string captchaUrl = "/captcha/Image/" + image.UniqueId;
            string renewUrl = "/captcha/renew/" + image.UniqueId; ;

            return string.Format(captchaHtmlTemplate, image.UniqueId, captchaUrl, width, height, renewUrl, refreshImageRelativeUrl);
        }

        public static MvcHtmlString CaptchaTextBox(this HtmlHelper htmlHelper, string name)
        {
            return htmlHelper.TextBox(name, "", new
            {
                maxlength = Mehr.Web.Mvc.CaptchaImage.TextLength,
                autocomplete = "off",
                @class = "Captcha required"
            });
        }

        public static MvcHtmlString EnhancedLabelFor<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression)
        {
            ModelMetadata metadata = ModelMetadata.FromLambdaExpression(expression, htmlHelper.ViewData);
            var htmlFieldName = ExpressionHelper.GetExpressionText(expression);

            string labelText = metadata.DisplayName ?? metadata.PropertyName ?? htmlFieldName.Split('.').Last();

            TagBuilder tag = new TagBuilder("label");
            tag.SetInnerText(labelText);

            bool isRequired = metadata.ContainerType.GetProperty(metadata.PropertyName).IsDefined(typeof(RequiredAttribute), true);
            if (isRequired)
                tag.AddCssClass("reqLabel");
            tag.AddCssClass("fieldLabel");
            tag.Attributes.Add("for", htmlFieldName.Replace(".", "_"));
            tag.InnerHtml = string.Concat(tag.InnerHtml);
            return MvcHtmlString.Create(tag.ToString(TagRenderMode.Normal));
        }

        public const string submitTemplate = @"<tr> <td colspan=""2"">{0}</td> </tr>";
        public static MvcHtmlString EnhancedSubmit<TModel>(this HtmlHelper<TModel> htmlHelper, string caption = "ثبت",
           object htmlAttributes = null)
        {
            TagBuilder tagBuilder = new TagBuilder("input");
            if (htmlAttributes != null)
                tagBuilder.MergeAttributes(new RouteValueDictionary(htmlAttributes));
            tagBuilder.MergeAttribute("type", "submit");
            tagBuilder.MergeAttribute("value", caption);
            tagBuilder.MergeAttribute("class", "default action_special");
            return MvcHtmlString.Create(string.Format(submitTemplate, tagBuilder.ToString(TagRenderMode.SelfClosing)));
        }

        public static MvcHtmlString EnhancedTextBoxField<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression,
            object htmlAttributes = null, string note = null)
        { return htmlHelper.EnhancedField(expression, htmlHelper.TextBoxFor(expression, htmlAttributes), note); }

        public static MvcHtmlString EnhancedFileUpload<TModel, TValue>(this HtmlHelper<TModel> htmlHelper,
                                                                       Expression<Func<TModel, TValue>> expression,
                                                                       object htmlAttributes = null, string note = null)
        {
            
            //IDictionary<string, object> 
            var htmlAttributes2 = (Dictionary<string, object>)htmlAttributes ?? new Dictionary<string, object>();
            htmlAttributes2.Add("type","file");
            return htmlHelper.EnhancedField(expression, htmlHelper.TextBoxFor(expression, htmlAttributes2), note);
        }

        public static MvcHtmlString EnhancedCheckBoxField<TModel>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, bool>> expression,
            object htmlAttributes = null, string note = null)
        { return htmlHelper.EnhancedField(expression, htmlHelper.CheckBoxFor(expression, htmlAttributes), note); }

        public static MvcHtmlString EnhancedTextAreaField<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression,
            object htmlAttributes = null, string note = null)
        { return htmlHelper.EnhancedField(expression, htmlHelper.TextAreaFor(expression, htmlAttributes), note); }

        public static MvcHtmlString EnhancedDropDownListField<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression,
            IEnumerable<SelectListItem> selectList, object htmlAttributes = null, string note = null)
        {
            Guard.ArgumentNotNull(selectList, "selectList");
            return htmlHelper.EnhancedField(expression, htmlHelper.DropDownListFor(expression, selectList, htmlAttributes), note);
        }

        public static MvcHtmlString EnhancedRadioButtonListField<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression,
           IEnumerable<SelectListItem> selectList, object htmlAttributes = null, string note = null)
        {
            Guard.ArgumentNotNull(selectList, "selectList");
            var inputName = ExpressionHelper.GetExpressionText(expression);
            return htmlHelper.EnhancedField(expression,
                htmlHelper.RadioButtonListFor(expression, selectList, htmlAttributes),
                note);
        }

        public static MvcHtmlString EnhanceEnumListField<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression,
            object htmlAttributes = null, string note = null)
        {
            var inputName = ExpressionHelper.GetExpressionText(expression);
            var enumMetaData = EnumMetadataFactory.Get<TValue>();
            var modelMetadata = ModelMetadata.FromLambdaExpression(expression, htmlHelper.ViewData);
            var propertyInfo = modelMetadata.ContainerType.GetProperty(modelMetadata.PropertyName);
            var enumFilterAttribute = Attribute.GetCustomAttribute(propertyInfo, typeof(EnumFilterAttribute)) as EnumFilterAttribute;

            var selectList = (enumFilterAttribute != null) ?
                enumMetaData.ToSelectListAsTringFiltered<TValue>(enumMetaData.Items.Keys.Where(enumFilterAttribute.IsFiltered).ToArray()) :
                enumMetaData.ToSelectListAsString();
            return htmlHelper.EnhancedField(expression, htmlHelper.DropDownListFor(expression, selectList, htmlAttributes), note);
        }

        public static MvcHtmlString EnhancedCapthaField(this HtmlHelper htmlHelper, string refreshImageRelativeUrl, string name = "captcha")
        {
            if (!Mehr.Web.Mvc.Validation.CaptchaValidationAttribute.IsTryCountReached())
                return MvcHtmlString.Empty;
            return CreateField(
                inputString: "حروف و اعداد موجود در تصویر زیر را در جعبه زیرین تایپ نمایید." +
                @"<a href=""#captcha"" class=""helpLink""  style=""font-weight:normal""></a>" +
                    Mehr.Web.Mvc.Html.InputExtensions.CaptchaImageHtml(50, 180, refreshImageRelativeUrl).ToString() +
                    htmlHelper.CaptchaTextBox(name),
                note: @"حروف به کوچک و بزرگ بودن حساس نیستند.",
                labelString: @"شناسایی تصویری:",
                validationMessageString: (htmlHelper.ValidationMessage("captcha") ?? MvcHtmlString.Empty).ToString());
        }
        //<tr>
        //    <td class="labelWrp">
        //        شناسایی تصویری:
        //    </td>
        //    <td class="inputWrp">
        //        حروف و اعداد موجود در تصویر زیر را در جعبه زیرین تایپ نمایید.
        //        <%= Mehr.Web.Mvc.Html.InputExtensions.CaptchaImageHtml(50, 180, Sepanta.Crm.WebUI.Controllers.CaptchaController.RefreshImageRelativeUrl)%>
        //        <%= Html.CaptchaTextBox("captcha")%>
        //        <%: Html.ValidationMessage("captcha")%>
        //        <span class="inputNote">حروف به کوچک و بزرگ بودن حساس نیستند.</span>
        //    </td>
        //</tr>

        public static MvcHtmlString EnhancedDateField<TModel>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, long>> expression, string note = null)
        { return htmlHelper.EnhancedField(expression, htmlHelper.DateFor(expression), note); }

        public static MvcHtmlString EnhancedDateField<TModel>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, long?>> expression, string note = null)
        { return htmlHelper.EnhancedField(expression, htmlHelper.DateFor(expression), note); }

        public static MvcHtmlString EnhancedPasswordField<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression,
         object htmlAttributes = null, string note = null)
        { return htmlHelper.EnhancedField(expression, htmlHelper.PasswordFor(expression, htmlAttributes), note); }

        public const string fieldOpenning = @"<tr>";
        public const string fieldContent = @"<td class=""labelWrp""> {0} </td>     <td class=""inputWrp"">	{1}  {2} {3} <br /></td>";
        public const string fieldClosing = @"</tr>";

        public const string noteTemplate = @"<span class=""inputNote"">{0}</span>";

        static MvcHtmlString EnhancedField<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression, MvcHtmlString inputString,
            string note = null, FieldGroupingSetting fieldGroupingSetting = FieldGroupingSetting.CloseBoth)
        {
            MvcHtmlString labelString = htmlHelper.EnhancedLabelFor(expression);
            MvcHtmlString validationMessageString = htmlHelper.ValidationMessageFor(expression);

            return CreateField(inputString.ToString(), note, labelString.ToString(), validationMessageString.ToString(), fieldGroupingSetting);
        }

        public static IEnumMetadataFactory EnumMetadataFactory
        {
            get
            {
                return new Mehr.Reflection.EnumMetadataFactory(new HttpContextCacheProvider());
            }
        }

        public static MvcHtmlString EnhancedReadnlyField<TModel, TValue>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression, string note = "",
          bool isRequired = false, FieldGroupingSetting fieldGroupingSetting = FieldGroupingSetting.CloseBoth)
        {
            ModelMetadata metadata = ModelMetadata.FromLambdaExpression(expression, htmlHelper.ViewData);
            var htmlFieldName = ExpressionHelper.GetExpressionText(expression);

            string labelText = metadata.DisplayName ?? metadata.PropertyName ?? htmlFieldName.Split('.').Last();

            return htmlHelper.EnhancedField<TValue>(
               labelText,
               (TValue)metadata.Model,
               note,
               isRequired,
               fieldGroupingSetting);
        }

        public static MvcHtmlString EnhancedFieldHeader(this HtmlHelper htmlHelper)
        {
            return MvcHtmlString.Create(@"
<tr style=""visibility: collapse"">
				<td class=""lbl"">
				</td>
				<td class=""val"">
				</td>
				<td class=""lbl"">
				</td>
				<td class=""val"">
				</td>
			</tr>");
        }

        public static MvcHtmlString EnhancedField<TValue>(this HtmlHelper htmlHelper, string caption, TValue value, string note = "",
      bool isRequired = false, FieldGroupingSetting fieldGroupingSetting = FieldGroupingSetting.CloseBoth)
        {
            Type valueType = typeof(TValue);
            string stringValue = null;
            if (valueType.IsGenericType &&
                valueType.GetGenericTypeDefinition() == typeof(Nullable<>) && 
                Nullable.GetUnderlyingType(valueType).IsEnum &&
                value != null)
                stringValue = EnumMetadataFactory.GetCaption(value);
            else if (valueType.IsEnum)
                stringValue = EnumMetadataFactory.GetCaption(value);
            else
                stringValue = value == null ? string.Empty : value.ToString();
            return htmlHelper.EnhancedField(
                caption,
                stringValue,
                note,
                string.Empty,
                isRequired,
                fieldGroupingSetting);
        }

        private static MvcHtmlString EnhancedField(this HtmlHelper htmlHelper, string caption, string inputString = "", string note = "", string validationMessageString = "",
            bool isRequired = false, FieldGroupingSetting fieldGroupingSetting = FieldGroupingSetting.CloseBoth)
        {
            TagBuilder tag = new TagBuilder("label");
            tag.SetInnerText(caption);

            if (isRequired)
                tag.AddCssClass("reqLabel");
            tag.AddCssClass("fieldLabel");
            tag.InnerHtml = string.Concat(tag.InnerHtml);

            return CreateField(inputString, note, tag.ToString(), validationMessageString, fieldGroupingSetting);
        }

        private static MvcHtmlString CreateField(string inputString, string note, string labelString, string validationMessageString,
            FieldGroupingSetting fieldGroupingSetting = FieldGroupingSetting.CloseBoth)
        {
            string noteString = string.Empty;
            if (!string.IsNullOrWhiteSpace(note))
                noteString = string.Format(noteTemplate, note);

            string fieldTemplate =
                (fieldGroupingSetting.HasFlag(FieldGroupingSetting.CloseStart) ? fieldOpenning : string.Empty) +
                fieldContent +
                (fieldGroupingSetting.HasFlag(FieldGroupingSetting.CloseEnd) ? fieldClosing : string.Empty);

            string htmlString = string.Format(fieldTemplate, labelString, inputString, validationMessageString, noteString);
            return MvcHtmlString.Create(htmlString);
        }

        public const string spriteImageTemplate = @"<img src=""{0}"" height=""1px"" width=""1px"" class=""{1}""/>";
        public static MvcHtmlString SpriteImage(this HtmlHelper htmlHelper, string imageUrl, string className)
        {
            return MvcHtmlString.Create(string.Format(spriteImageTemplate, imageUrl ?? "", className ?? ""));
        }

        public static MvcHtmlString ImageFor<TModel>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, HttpPostedFileBase>> expression)
        {
            var inputName = ExpressionHelper.GetExpressionText(expression);
            return htmlHelper.ImageFor(inputName);
        }

        public static MvcHtmlString ImageFor(this HtmlHelper htmlHelper, string inputName, IDictionary<string, object> htmlAttributes = null)
        {
            TagBuilder tag = new TagBuilder("input");
            tag.MergeAttributes(htmlAttributes);
            tag.MergeAttribute("type", "file", true);
            tag.MergeAttribute("name", inputName, true);
            tag.GenerateId(inputName);
            return MvcHtmlString.Create(tag.ToString(TagRenderMode.SelfClosing));
        }

        public static MvcHtmlString EnhancedImageField<TModel>(this HtmlHelper<TModel> htmlHelper, Expression<Func<TModel, HttpPostedFileBase>> expression, string note = null)
        { return htmlHelper.EnhancedField(expression, htmlHelper.ImageFor(expression), note); }

        //public static MvcHtmlString AutoCompleteListFor<TModel>(this HtmlHelper<TModel> htmlHelper,
        //    Expression<Func<TModel, int>> expression,
        //    object options = null,
        //    string controllerName = null)
        //{
        //    var hiddenField = htmlHelper.HiddenFor(expression, null);

        //    var textFieldAttrs = new { @class = AutoCompleteListOptions.InputClassName };
        //    //var inputValue = ModelMetadata.FromLambdaExpression(expression, htmlHelper.ViewData).Model;
        //    var inputName = ExpressionHelper.GetExpressionText(expression).Replace(AutoCompleteListOptions.IdPostfix, AutoCompleteListOptions.InputPostfix);
        //    var textField = htmlHelper.TextBox(inputName, null, textFieldAttrs);

        //    var optionsDictionary = new RouteValueDictionary(options);
        //    if (!optionsDictionary.ContainsKey("Url") && !string.IsNullOrWhiteSpace(controllerName))
        //    {
        //        var urlHelper = new UrlHelper(htmlHelper.ViewContext.RequestContext, htmlHelper.RouteCollection);
        //        optionsDictionary.Add("Url", urlHelper.Action(AutoCompleteListOptions.FindActionName, controllerName));
        //    }

        //    StringBuilder optionsFieldValueBuilder = new StringBuilder();
        //    foreach (var item in optionsDictionary)
        //        optionsFieldValueBuilder.Append(string.Concat(item.Key, ":\"", item.Value, "\","));
        //    string optionsFieldValue = string.Concat('{', optionsFieldValueBuilder.ToString().TrimEnd(','), '}');

        //    var optionsFieldName = ExpressionHelper.GetExpressionText(expression).Replace(AutoCompleteListOptions.IdPostfix, AutoCompleteListOptions.OptionsPostfix);
        //    var optionsField = htmlHelper.Hidden(optionsFieldName, optionsFieldValue);

        //    return MvcHtmlString.Create(optionsField.ToString() + hiddenField.ToString() + textField.ToString());
        //}


        public const string fieldGroupStart = @"<table class=""form"">";
        public const string fieldGroupEnd = @"</table>";

        class FieldGroup : IDisposable
        {
            public static FieldGroup Instance;
            HtmlHelper htmlHelper;

            public FieldGroup(HtmlHelper htmlHelper)
            {
                this.htmlHelper = htmlHelper;

                htmlHelper.ViewContext.RequestContext.HttpContext.Response.Write(fieldGroupStart);
                Instance = this;
            }

            public void Dispose()
            {
                htmlHelper.ViewContext.RequestContext.HttpContext.Response.Write(fieldGroupEnd);
                Instance = null;
            }
        }
    }

    [Flags]
    public enum FieldGroupingSetting
    {
        OpenBoth = 0,
        CloseEnd = 1,
        CloseStart = 2,
        CloseBoth = CloseStart | CloseEnd,
    }
}
