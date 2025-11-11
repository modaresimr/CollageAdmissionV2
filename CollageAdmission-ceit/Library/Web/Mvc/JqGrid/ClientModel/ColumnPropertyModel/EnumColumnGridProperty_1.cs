using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mehr.Web.Mvc.ClientModel;
using Mehr.Reflection;

namespace Mehr.Web.Mvc.JqGrid.ClientModel.ColumnPropertyModel
{
    public class EnumColumnGridProperty<EnumT> : EnumColumnGridProperty
    {
        public EnumColumnGridProperty()
        {
            var enumMetadataFactory = ServiceLocator.Current.Resolve<IEnumMetadataFactory>();
            var dataList = enumMetadataFactory.Get<EnumT>().Items.Select((item) =>
                new KeyValuePair<string, string>(
                Convert.ToInt32(item.Key).ToString(), item.Value));
            Values = new ClientList<KeyValuePair<string, string>>(dataList);
        }
    }
}
