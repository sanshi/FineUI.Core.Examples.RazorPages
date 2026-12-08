using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.Tree
{
    public class AutoHideExpandersModel : PageBase
    {
        public IActionResult OnPostCbxAutoHide_CheckedChanged(bool enabled)
        {
            UIHelper.Tree("Tree1").AutoHideExpanders(enabled);
            return UIHelper.Result();
        }
    }
}
