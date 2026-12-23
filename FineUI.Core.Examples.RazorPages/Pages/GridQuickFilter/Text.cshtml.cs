using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridQuickFilter
{
    public class TextModel : PageBase
    {
        public void OnGet()
        {
            ViewBag.Rows = Student.GetStudents();
        }

        public IActionResult OnPostBtnRead_Click(string keyword)
        {
            UIHelper.Label("labResult").Text("当前关键词：" + (string.IsNullOrEmpty(keyword) ? "（空）" : keyword));
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSet_Click()
        {
            UIHelper.Grid("Grid1").QuickFilterText("物理");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnClear_Click()
        {
            UIHelper.Grid("Grid1").QuickFilterText(string.Empty);
            return UIHelper.Result();
        }
    }
}
