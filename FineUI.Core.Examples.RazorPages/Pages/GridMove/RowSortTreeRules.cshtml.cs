using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridMove
{
    public class RowSortTreeRulesModel : PageBase
    {
        public void OnGet()
        {
            ViewBag.Grid1DataSource = DirectorySortState.Load(HttpContext.Session, DirectorySortMode.ProtectCommon);
        }

        public IActionResult OnPostSaveDirectory(string rows)
        {
            bool saved = DirectorySortState.TrySave(HttpContext.Session, DirectorySortMode.ProtectCommon, DirectorySortState.Parse(rows));
            FineUI.Core.PageContext.InvokeFunction("completeDirectorySave", saved);
            return UIHelper.Result();
        }
    }
}
