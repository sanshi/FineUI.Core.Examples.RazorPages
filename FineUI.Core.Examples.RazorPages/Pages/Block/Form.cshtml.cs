using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Block
{
    public class FormModel : PageBase
    {
        public void OnGet()
        {
        }

        public IActionResult OnPostBtnSubmitForm1_Click()
        {
            ShowNotify("表单 1 验证并提交成功！");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSubmitForm2_Click()
        {
            ShowNotify("表单 2 验证并提交成功！");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSubmitForm3_Click()
        {
            ShowNotify("表单 3 验证并提交成功！");
            return UIHelper.Result();
        }
    }
}
