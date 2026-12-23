using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Tree
{
    public class TreeFilterTextModel : PageBase
    {
        public IActionResult OnPostBtnRead_Click(string keyword)
        {
            UIHelper.Label("labResult").Text("当前关键词：" + (string.IsNullOrEmpty(keyword) ? "（空）" : keyword));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSet_Click()
        {
            UIHelper.Tree("Tree1").FilterText("陈庄");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnClear_Click()
        {
            UIHelper.Tree("Tree1").FilterText(string.Empty);
            return UIHelper.Result();
        }
    }
}
