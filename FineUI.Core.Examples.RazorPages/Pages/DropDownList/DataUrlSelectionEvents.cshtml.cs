using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.RazorPages.Code;

namespace FineUI.Core.Examples.RazorPages.Pages.DropDownList
{
    public class DataUrlSelectionEventsModel : PageBase
    {
        public void OnGet()
        {
        }

        public IActionResult OnPostBtnRead_Click(string[] ddlCustomer)
        {
            UIHelper.Label("labResult").Text(DataUrlCustomers.ReadSelection(ddlCustomer));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnClear_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            return UIHelper.Result();
        }

        public IActionResult OnPostDdlCustomer_SelectedIndexChanged(string[] ddlCustomer)
        {
            UIHelper.Label("labEventResult").Text("用户选择变化：" + DataUrlCustomers.ReadSelection(ddlCustomer));
            return UIHelper.Result();
        }
    }
}
