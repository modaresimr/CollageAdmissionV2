using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mehr.Web.Mvc.ScriptSeperation
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class InlineScriptSeperatorFilterAttribute : ScriptSeperatorFilterAttribute
    {
        public const string ScriptIdTagValue = "seperated";
        public InlineScriptSeperatorFilterAttribute()
        {
            NotAddLoadedScript = true;
            LinkAppendStrategy = new ReplaceLinkAppendStrategy()
            {
                ReplaceOldValue = "<script id=\"seperated\"></script>",
                ReplaceNewValueFormat = "<script id=\"seperated\" src=\"{0}\"></script>",
            };
        }
    }
}
