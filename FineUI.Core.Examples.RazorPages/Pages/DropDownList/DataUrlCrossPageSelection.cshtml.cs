using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.RazorPages.Code;

namespace FineUI.Core.Examples.RazorPages.Pages.DropDownList
{
    public class DataUrlCrossPageSelectionModel : PageBase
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

        public IActionResult OnPostBtnReadInitial_Click(string[] ddlInitialCustomers)
        {
            UIHelper.Label("labInitialResult").Text(DataUrlCustomers.ReadSelection(ddlInitialCustomers));
            return UIHelper.Result();
        }
    }
}
