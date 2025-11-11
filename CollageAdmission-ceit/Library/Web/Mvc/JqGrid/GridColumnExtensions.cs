using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using Mehr.Web.Mvc.JqGrid.ClientModel.ColumnPropertyModel;
using Mehr.Web.Mvc.ClientModel;
using System.Linq.Expressions;
using System.Web.Mvc;

namespace Mehr.Web.Mvc.JqGrid.ClientModel
{
    public static class GridColumnExtensions
    {
        public static GridColumn AddTo(this GridColumn column,Grid grid)
        {
            grid.Columns.Add(column);
            return column;
        }

        public static GridColumn For<TRecord, TProperty>(this GridColumn column, Expression<Func<TRecord, TProperty>> expression)
        {
            column.Name = ExpressionHelper.GetExpressionText(expression);
            return column;
        }

        public static GridColumn AddEnumProperty(this GridColumn column, IEnumerable<KeyValuePair<string, string>> dataList)
        {
            column.Add(new EnumColumnGridProperty(dataList));
            return column;
        }

        public static GridColumn AddEnumProperty<EnumT>(this GridColumn column)
        {
            column.Add(new EnumColumnGridProperty<EnumT>());
            return column;
        }

        public static GridColumn AddDateTimeProperty(this GridColumn column)
        {
            column.Add(new DateTimeColumnGridProperty());
            return column;
        }

        public static GridColumn ExportEmpty(this GridColumn column)
        {
            column.Add(new EmptyExportableColumnGridProperty());
            return column;
        }

        public static GridColumn AddTimeProperty(this GridColumn column)
        {
            column.Width = 50;
            column.IsSearchable = false;
            column.Add(new TimeColumnGridProperty());
            return column;
        }
    }
}
