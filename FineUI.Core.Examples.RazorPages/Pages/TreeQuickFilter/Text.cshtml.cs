using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.TreeQuickFilter
{
    public class TextModel : PageBase
    {
        public IActionResult OnPostBtnRead_Click(string keyword)
        {
            UIHelper.Label("labResult").Text("当前关键词：" + (string.IsNullOrEmpty(keyword) ? "（空）" : keyword));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSet_Click()
        {
            UIHelper.Tree("Tree1").QuickFilterText("陈庄");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnClear_Click()
        {
            UIHelper.Tree("Tree1").QuickFilterText(string.Empty);
            return UIHelper.Result();
        }
    }
}
