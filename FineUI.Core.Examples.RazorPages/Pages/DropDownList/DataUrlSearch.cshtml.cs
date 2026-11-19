using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.RazorPages.Code;

namespace FineUI.Core.Examples.RazorPages.Pages.DropDownList
{
    public class DataUrlSearchModel : PageBase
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
    }
}
