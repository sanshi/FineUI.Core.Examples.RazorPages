using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.RazorPages.Pages.Mobile.DataList
{
    public class DataListImageTitleButtonModel : MobilePageBase
    {
        public void OnGet()
        {
            LoadData();


        }


        
        protected static readonly string DATALIST_ITEM_TEMPLATE_ACTIONS = "<table class=\"item-table\"><tr><td><img class=\"item-img\" src=\"{0}\"><div class=\"item-text\">{1}</div><div class=\"item-desc\">{2}</div></td><td class=\"actions\"></td></tr></table>";

        private void LoadData()
        {
            DataTable source = DataSourceUtil.GetCountryTable();

            List<DataListItem> items = new List<DataListItem>();
            foreach (DataRow row in source.Rows)
            {
                DataListItem listItem = new DataListItem();
                listItem.Value = row["Id"].ToString();
                listItem.Text = row["Name"].ToString();
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                string description = row["Desc"].ToString();
                listItem.Display = String.Format(DATALIST_ITEM_TEMPLATE_ACTIONS,
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(listItem.Text),
                    HttpUtility.HtmlEncode(description));

                listItem.Attributes["imageUrl"] = imageUrl;
                listItem.Attributes["description"] = description;

                items.Add(listItem);
            }

            ViewBag.DataList1Items = items.ToArray();
        }

    }
}