using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.AutoColumn
{
    public class NestedResponsiveFormModel : PageBase
    {
        public IActionResult OnPostBtnSubmitForm1_Click()
        {
            ShowNotify("表单 1 验证通过。");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSubmitForm2_Click()
        {
            ShowNotify("表单 2 验证通过。");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSubmitForm3_Click()
        {
            ShowNotify("表单 3 验证通过。");
            return UIHelper.Result();
        }
    }
}
