using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mehr.Web.Mvc.JqGrid.FilterTranslation
{
    public class LongDateTimeExpressionBuilder : ISelfFactoryExpressionBuilder
    {
        public LongDateTimeExpressionBuilder()
        {

        }

        FilterItemMetadata filterItemMetadata;
        private LongDateTimeExpressionBuilder(FilterItemMetadata filterItemMetadata)
        {
            this.filterItemMetadata = filterItemMetadata;
        }

        string IExpressionBuilder.BuildExpression(out object value)
        {
            value = PersianDateTime.Parse(filterItemMetadata.FilterItem.data).ToLong();
            string expression = string.Format("({0}>=@{1} && {0}<(@{1}+1000000))", filterItemMetadata.FilterItem.FieldName, filterItemMetadata.FilterIndex);
            return expression;
        }

        IExpressionBuilder IExpressionBuilderFactory.Build(FilterItemMetadata filterItemMetadata)
        {
            if (IsTargeted(filterItemMetadata))
                return new LongDateTimeExpressionBuilder(filterItemMetadata);
            return null;
        }

        public static bool IsTargeted(FilterItemMetadata filterItemMetadata)
        {
            Type columnType = Nullable.GetUnderlyingType(filterItemMetadata.PropertyInfo.PropertyType) ?? filterItemMetadata.PropertyInfo.PropertyType;
            return columnType == typeof(long) &&
                filterItemMetadata.PropertyInfo.Name.EndsWith("DateTime");
        }
    }
}
