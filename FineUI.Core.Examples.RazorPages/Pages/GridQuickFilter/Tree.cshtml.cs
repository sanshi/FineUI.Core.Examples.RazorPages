using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridQuickFilter
{
    public class TreeModel : PageBase
    {
        public void OnGet()
        {
            ViewBag.Rows = DataSourceUtil.GetTreeDataTable();
        }
    }
}
