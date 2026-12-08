using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FineUI.Core.Examples.RazorPages.Pages.GridFind
{
    public class PageItemsModel : PageBase
    {
        private const int StudentPageSize = 8;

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

        public IActionResult OnPostBtnSearch_Click(string[] Grid1_fields, string tbxYear)
        {
            return ApplyYear(Grid1_fields, (tbxYear ?? string.Empty).Trim());
        }

        public IActionResult OnPostBtnClear_Click(string[] Grid1_fields)
        {
            UIHelper.TextBox("tbxYear").Text(string.Empty);
            return ApplyYear(Grid1_fields, string.Empty);
        }

        private IActionResult ApplyYear(string[] fields, string year)
        {
            UIHelper.HiddenField("hfYear").Text(year);
            UIHelper.Grid("Grid1").PageIndex(0);
            return BindPage(fields, 0, year);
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
