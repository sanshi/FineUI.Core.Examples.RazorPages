using System.Collections.Generic;
using System.Data;

namespace FineUI.Core.Examples.RazorPages.Pages.DataList
{
    public class DataListItemButtonModel : PageBase
    {
        public List<DataListItem> Countries { get; } = new List<DataListItem>();

        public void OnGet()
        {
            foreach (DataRow row in DataSourceUtil.GetCountryTable().Rows)
            {
                var item = new DataListItem(row["Name"].ToString(), row["Id"].ToString());
                item.Attributes["description"] = row["Desc"].ToString();
                Countries.Add(item);
            }
        }
    }
}
