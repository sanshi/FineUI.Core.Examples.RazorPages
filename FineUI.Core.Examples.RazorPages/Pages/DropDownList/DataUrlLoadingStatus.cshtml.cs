using System;
using Microsoft.AspNetCore.Mvc;
using FineUI.Core.Examples.RazorPages.Code;

namespace FineUI.Core.Examples.RazorPages.Pages.DropDownList
{
    public class DataUrlLoadingStatusModel : PageBase
    {
        public void OnGet()
        {
        }

        public IActionResult OnPostBtnSlow_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?scenario=slow"));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnEmpty_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?scenario=empty"));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnFailure_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData?scenario=retry&caseId=") + Guid.NewGuid().ToString("N"));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnInvalidSelection_Click()
        {
            UIHelper.DropDownList("ddlCustomer").ClearSelection();
            UIHelper.DropDownList("ddlCustomer").DataUrl(Url.Content("~/DropDownList/DataUrlData"));
            UIHelper.DropDownList("ddlCustomer").SelectedValue("C99999");
            return UIHelper.Result();
        }
    }
}
