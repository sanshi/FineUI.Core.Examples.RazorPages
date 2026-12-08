using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.RazorPages.Pages.FormTable
{
    public class TableStyleMultiSectionModel : PageBase
    {
        public void OnGet()
        {

        }


        
        public IActionResult OnPostBtnSubmit_Click(Microsoft.AspNetCore.Http.IFormCollection values)
        {
            

            ShowNotify(values);

            return UIHelper.Result();
        }

    }
}