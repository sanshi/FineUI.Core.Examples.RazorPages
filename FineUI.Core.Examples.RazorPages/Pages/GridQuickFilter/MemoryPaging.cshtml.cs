using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridQuickFilter
{
    public class MemoryPagingModel : PageBase
    {
        public void OnGet()
        {
            ViewBag.Rows = Student.GetStudents();
        }
    }
}
