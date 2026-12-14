using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Form
{
    public class TwinTriggerBoxBlurModel : PageBase
    {
        public IActionResult OnPostSearch(string TwinTriggerBox1)
        {
            var keyword = TwinTriggerBox1?.Trim();
            // 删除全部文字后失焦也会执行第二个按钮，此时应取消上次搜索。
            if (string.IsNullOrEmpty(keyword))
            {
                return OnPostCancelSearch();
            }

            UIHelper.TwinTriggerBox("TwinTriggerBox1").ShowTrigger1(true);
            ShowNotify("在关键词“" + keyword + "”中搜索");
            return UIHelper.Result();
        }

        public IActionResult OnPostCancelSearch()
        {
            var field = UIHelper.TwinTriggerBox("TwinTriggerBox1");
            field.Text("");
            field.ShowTrigger1(false);
            ShowNotify("取消搜索！");
            return UIHelper.Result();
        }
    }
}
