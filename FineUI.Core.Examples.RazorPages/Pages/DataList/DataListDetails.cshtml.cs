using System.Collections.Generic;
using System.Data;

namespace FineUI.Core.Examples.RazorPages.Pages.DataList
{
    public class DataListDetailsModel : PageBase
    {
        public List<DataListItem> Countries { get; } = new List<DataListItem>();

        public void OnGet()
        {
            foreach (DataRow row in DataSourceUtil.GetCountryTable().Rows)
            {
                var item = new DataListItem(row["Name"].ToString(), row["Id"].ToString());
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                item.NavigateUrl = "#";
                item.ShowArrow = true;
                item.Attributes["imageUrl"] = imageUrl;
                item.Attributes["description"] = row["Desc"].ToString();
                Countries.Add(item);
            }
        }
    }
}
