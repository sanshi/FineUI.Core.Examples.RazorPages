using System;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Form
{
    public class TriggerClickModel : PageBase
    {
        public void OnGet()
        {
        }

        public IActionResult OnPostTbxBill_Verify_Click(string tbxBill)
        {
            Alert.Show(tbxBill?.Trim() == "BX101" ? "校验通过" : "无权查看");
            return UIHelper.Result();
        }

        public IActionResult OnPostTbxBill_Details_Click(string tbxBill)
        {
            Alert.Show(tbxBill?.Trim() == "BX101" ? "交通费 80 元" : "无权查看");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnSubmit_Click(string tbxBill)
        {
            Alert.Show("当前单号 " + System.Net.WebUtility.HtmlEncode(tbxBill));
            return UIHelper.Result();
        }
    }
}
