using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mehr.Web.Mvc.JqGrid
{
    public class SearchFilter
    {
        public string Operator
        {
            get
            {
                if (groupOp == "AND") return "&&";
                if (groupOp == "OR") return "||";
                throw new InvalidOperationException();
            }
        }

        public string groupOp;
        public SearchFilterItem[] rules;
        public class SearchFilterItem
        {
            [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
            public string field;
            [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
            public string op;
            [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
            public string data;

            public string FieldName { get { return field.Replace('_', '.'); } }

            public string GetExpression(int index, string shapedFieldNameFormat = null)
            {

                var shapedFieldName = string.Format(shapedFieldNameFormat ?? "{0}", FieldName);

                if (op == "eq") return string.Format("{0}==@{1}", shapedFieldName, index);
                if (op == "ne") return string.Format("{0}!=@{1}", shapedFieldName, index);
                if (op == "lt") return string.Format("{0}<@{1}", shapedFieldName, index);
                if (op == "le") return string.Format("{0}<=@{1}", shapedFieldName, index);
                if (op == "gt") return string.Format("{0}>@{1}", shapedFieldName, index);
                if (op == "ge") return string.Format("{0}>=@{1}", shapedFieldName, index);
                if (op == "bw") return string.Format("{0}.StartsWith(@{1})", shapedFieldName, index);
                if (op == "ew") return string.Format("{0}.EndsWith(@{1})", shapedFieldName, index);
                if (op == "cn") return string.Format("{0}.Contains(@{1})", shapedFieldName, index);
                if (op == "bn") return string.Format("!{0}.StartsWith(@{1})", shapedFieldName, index);
                if (op == "en") return string.Format("!{0}.EndsWith(@{1})", shapedFieldName, index);
                if (op == "nc") return string.Format("!{0}.Contains(@{1})", shapedFieldName, index);
                //if (op == "in") return string.Format("!{0}.Contains(@{1})", FieldName, index);
                //if (op == "ni") return string.Format("!{0}.Contains(@{1})", FieldName, index);
                throw new InvalidOperationException();
            }

            public SearchFilterItemOperator Operator
            {
                get
                {
                    switch (op)
                    {
                        case "eq": return SearchFilterItemOperator.Equal;
                        case "ne": return SearchFilterItemOperator.NotEqual;
                        case "lt": return SearchFilterItemOperator.Less;
                        case "le": return SearchFilterItemOperator.LessOrEqual;
                        case "gt": return SearchFilterItemOperator.Greater;
                        case "ge": return SearchFilterItemOperator.GreaterOrEqual;
                        case "bw": return SearchFilterItemOperator.BeginWith;
                        case "bn": return SearchFilterItemOperator.NotBeginWith;
                        case "in": return SearchFilterItemOperator.In;
                        case "ni": return SearchFilterItemOperator.NotIn;
                        case "ew": return SearchFilterItemOperator.EndWith;
                        case "en": return SearchFilterItemOperator.NotEndWith;
                        case "cn": return SearchFilterItemOperator.Contain;
                        case "nc": return SearchFilterItemOperator.NotContain;
                    }
                    throw new NotSupportedException();
                }
            }

        }

        public enum SearchFilterItemOperator
        {
            Equal, NotEqual, Less, LessOrEqual, Greater, GreaterOrEqual,
            BeginWith, NotBeginWith, In, NotIn, EndWith, NotEndWith,
            Contain, NotContain
        }
    }
}
