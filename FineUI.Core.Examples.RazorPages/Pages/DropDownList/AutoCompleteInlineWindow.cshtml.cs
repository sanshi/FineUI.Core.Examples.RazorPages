using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.RazorPages.Pages.DropDownList
{
    public class AutoCompleteInlineWindowModel : PageBase
    {
        public void OnGet()
        {

        }




        public IActionResult OnPostButton1_Click(string ddlLanguage_text)
        {
            ShowNotify(String.Format("用户输入值：{0}", HtmlEncode(ddlLanguage_text)));

            return UIHelper.Result();
        }

    }
}