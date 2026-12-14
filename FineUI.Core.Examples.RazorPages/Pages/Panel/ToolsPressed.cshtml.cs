using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Panel
{
    public class ToolsPressedModel : PageBase
    {
        public IActionResult OnPostToolPreview_Click(bool pressed)
        {
            UIHelper.Label("labResult").Text(pressed ? "预览已开启" : "预览已关闭");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnRead_Click(bool pressed)
        {
            UIHelper.Label("labResult").Text(pressed ? "读取结果：已按下" : "读取结果：未按下");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnReset_Click()
        {
            UIHelper.Tool("toolPreview").Pressed(false);
            UIHelper.Label("labResult").Text("预览已关闭");
            return UIHelper.Result();
        }
    }
}
