using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridMove
{
    public class RowSortTreeReparentModel : PageBase
    {
        public void OnGet()
        {
            ViewBag.Grid1DataSource = DirectorySortState.Load(HttpContext.Session, DirectorySortMode.Reparent);
        }

        public IActionResult OnPostSaveDirectory(string rows)
        {
            bool saved = DirectorySortState.TrySave(HttpContext.Session, DirectorySortMode.Reparent, DirectorySortState.Parse(rows));
            FineUI.Core.PageContext.InvokeFunction("completeDirectorySave", saved);
            return UIHelper.Result();
        }
    }
}
