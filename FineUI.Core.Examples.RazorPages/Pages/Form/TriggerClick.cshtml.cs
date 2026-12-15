using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Form
{
    public class TriggerClickModel : PageBase
    {
        public void OnGet()
        {
        }

        public IActionResult OnPostTbxProduct_Search_Click(string productCode)
        {
            Alert.Show("查询：" + productCode);
            return UIHelper.Result();
        }

        public IActionResult OnPostTbxProduct_Details_Click(string productCode)
        {
            Alert.Show("详情：" + productCode);
            return UIHelper.Result();
        }
    }
}
