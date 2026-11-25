using System;
using System.Web;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.RazorPages.Pages.Mobile.DataList
{
    public class DataListSelectedValueArrayKeepCurrentSelectionModel : MobilePageBase
    {
        public void OnGet()
        {
            LoadData();


        }


        
        private void LoadData()
        {
            DataTable source = DataSourceUtil.GetCountryTable();

            List<DataListItem> items = new List<DataListItem>();
            foreach (DataRow row in source.Rows)
            {
                DataListItem listItem = new DataListItem();
                listItem.Text = row["Name"].ToString();
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                listItem.Display = String.Format(DATALIST_SIMPLE_ITEM_TEMPLATE,
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(listItem.Text));
                listItem.Value = row["Id"].ToString();

                items.Add(listItem);
            }

            ViewBag.DataList1Items = items.ToArray();
        }


        public IActionResult OnPostBtnSubmit_Click(string[] selected)
        {
            Alert.Show("选中项：" + String.Join(", ", selected));

            return UIHelper.Result();
        }

    }
}