using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FineUI.Core.Examples.RazorPages.Pages.GridFind
{
    public class PageItemsModel : PageBase
    {
        private const int StudentPageSize = 16;

        public void OnGet()
        {
            var students = FindStudents.Query(null);
            ViewBag.StudentCount = students.Count();
            ViewBag.StudentPageSize = StudentPageSize;
            ViewBag.Students = students.Take(StudentPageSize).ToList();
        }

        public IActionResult OnPostGrid1_PageIndexChanged(string[] Grid1_fields, int Grid1_pageIndex, string hfYear)
        {
            return BindPage(Grid1_fields, Grid1_pageIndex, hfYear);
        }

        public IActionResult OnPostTbxYear_Search(string[] Grid1_fields, string tbxYear)
        {
            var year = (tbxYear ?? string.Empty).Trim();
            UIHelper.HiddenField("hfYear").Text(year);
            UIHelper.Grid("Grid1").PageIndex(0);
            return BindPage(Grid1_fields, 0, year);
        }

        private IActionResult BindPage(string[] fields, int pageIndex, string year)
        {
            var students = FindStudents.Query(year);
            var grid = UIHelper.Grid("Grid1");
            grid.RecordCount(students.Count());
            grid.DataSource(students.Skip(pageIndex * StudentPageSize).Take(StudentPageSize).ToList(), fields);
            return UIHelper.Result();
        }
    }
}
