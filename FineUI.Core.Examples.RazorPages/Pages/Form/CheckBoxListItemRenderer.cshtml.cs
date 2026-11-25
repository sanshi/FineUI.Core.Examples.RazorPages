using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Form
{
    public class CheckBoxListItemRendererModel : PageBase
    {
        public IActionResult OnPostBtnReadSelection_Click(string[] selected)
        {
            string value = string.Join(", ", selected ?? System.Array.Empty<string>());
            UIHelper.Label("labResult").Text("选中值：" + (string.IsNullOrEmpty(value) ? "无" : value));
            return UIHelper.Result();
        }
    }
}
