using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridMove
{
    public class RowSortTreeModel : PageBase
    {
        public void OnGet()
        {
            ViewBag.Grid1DataSource = DirectorySortState.Load(HttpContext.Session, DirectorySortMode.SameParent);
        }

        public IActionResult OnPostSaveDirectory(string rows)
        {
            bool saved = DirectorySortState.TrySave(HttpContext.Session, DirectorySortMode.SameParent, DirectorySortState.Parse(rows));
            FineUI.Core.PageContext.InvokeFunction("completeDirectorySave", saved);
            return UIHelper.Result();
        }
    }
}
