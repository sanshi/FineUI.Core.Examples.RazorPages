using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Form
{
    public class TriggerBoxBlurModel : PageBase
    {
        public IActionResult OnPostSearch(string TriggerBox1)
        {
            var keyword = TriggerBox1?.Trim();
            ShowNotify(string.IsNullOrEmpty(keyword) ? "取消搜索！" : "在关键词“" + keyword + "”中搜索");
            return UIHelper.Result();
        }
    }
}
