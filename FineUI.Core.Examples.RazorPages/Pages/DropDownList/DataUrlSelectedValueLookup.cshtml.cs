using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.RazorPages.Code;

namespace FineUI.Core.Examples.RazorPages.Pages.DropDownList
{
    public class DataUrlSelectedValueLookupModel : PageBase
    {
        public void OnGet()
        {
        }

        public IActionResult OnPostBtnSelectPreset_Click()
        {
            UIHelper.DropDownList("ddlCustomer").SelectedValue("C00308");
            return UIHelper.Result();
        }
    }
}
