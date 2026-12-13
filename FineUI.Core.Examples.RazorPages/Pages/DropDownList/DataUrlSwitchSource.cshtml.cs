using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.RazorPages.Code;

namespace FineUI.Core.Examples.RazorPages.Pages.DropDownList
{
    public class DataUrlSwitchSourceModel : PageBase
    {
        public void OnGet()
        {
        }

        public IActionResult OnPostBtnChangeSource_Click()
        {
            // 先要求从候选项选择，再让新数据源按当前客户编号回显名称。
            var customer = UIHelper.DropDownList("ddlCustomer");
            customer.ForceSelection(true);
            customer.DataUrl(Url.Content("~/DropDownList/DataUrlData?source=second"));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnRestoreSource_Click()
        {
            var customer = UIHelper.DropDownList("ddlCustomer");
            customer.ForceSelection(true);
            customer.DataUrl(Url.Content("~/DropDownList/DataUrlData?source=first"));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnReadRegion_Click(string ddlRegion, string[] ddlRegionCustomer)
        {
            string region = ddlRegion == "shenzhen" ? "shenzhen" : "shanghai";
            UIHelper.Label("labRegionResult").Text(DataUrlCustomers.ReadSelection(ddlRegionCustomer, null, region));
            return UIHelper.Result();
        }

        public IActionResult OnPostDdlRegion_SelectedIndexChanged(string ddlRegion)
        {
            string region = ddlRegion == "shenzhen" ? "shenzhen" : "shanghai";
            UIHelper.DropDownList("ddlRegionCustomer").ClearSelection();
            UIHelper.DropDownList("ddlRegionCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?region=") + region);
            return UIHelper.Result();
        }
    }
}
