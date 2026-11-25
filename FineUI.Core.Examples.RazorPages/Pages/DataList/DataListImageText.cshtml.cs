using System.Collections.Generic;
using System.Data;
using System.Web;

namespace FineUI.Core.Examples.RazorPages.Pages.DataList
{
    public class DataListImageTextModel : PageBase
    {
        public List<DataListItem> Countries { get; } = new List<DataListItem>();

        public void OnGet()
        {
            foreach (DataRow row in DataSourceUtil.GetCountryTable().Rows)
            {
                var item = new DataListItem(row["Name"].ToString(), row["Id"].ToString());
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                item.Display = string.Format(
                    "<span class='country-summary'><img src='{0}' alt=''><span><strong>{1}</strong><br>{2}</span></span>",
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(item.Text),
                    HttpUtility.HtmlEncode(row["Desc"].ToString()));
                Countries.Add(item);
            }
        }
    }
}
