using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Form
{
    public class TriggerBoxBlurModel : PageBase
    {
        public IActionResult OnPostSearch(string TriggerBox1)
        {
            return ShowSearchResult(TriggerBox1);
        }

        public IActionResult OnPostTbxNamed_Search(string tbxNamed)
        {
            return ShowSearchResult(tbxNamed);
        }

        private IActionResult ShowSearchResult(string text)
        {
            var keyword = text?.Trim();
            ShowNotify(string.IsNullOrEmpty(keyword) ? "取消搜索！" : "在关键词“" + keyword + "”中搜索");
            return UIHelper.Result();
        }
    }
}
