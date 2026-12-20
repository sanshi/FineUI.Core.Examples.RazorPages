using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Tree
{
    public class TreeSearchTextModel : PageBase
    {
        public IActionResult OnPostBtnRead_Click(string keyword)
        {
            UIHelper.Label("labResult").Text("当前关键词：" + (string.IsNullOrEmpty(keyword) ? "（空）" : keyword));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSet_Click()
        {
            UIHelper.Tree("Tree1").SearchText("陈庄");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnClear_Click()
        {
            UIHelper.Tree("Tree1").SearchText(string.Empty);
            return UIHelper.Result();
        }
    }
}
