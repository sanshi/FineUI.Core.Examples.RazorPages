using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridQuickFilter
{
    public class DatabasePagingModel : PageBase
    {
        private const int StudentPageSize = 3;

        public void OnGet()
        {
            var students = Student.GetStudents();
            ViewBag.StudentPageSize = StudentPageSize;
            ViewBag.StudentCount = students.Count;
            ViewBag.Students = students.Take(StudentPageSize).ToList();
        }

        public IActionResult OnPostGrid1_PageIndexChanged(string[] Grid1_fields, int Grid1_pageIndex)
        {
            // 服务端按原始数据分页，浏览器收到新的一页后继续应用关键词。
            var students = Student.GetStudents();
            var page = students.Skip(Grid1_pageIndex * StudentPageSize).Take(StudentPageSize).ToList();
            var grid = UIHelper.Grid("Grid1");
            grid.RecordCount(students.Count);
            grid.DataSource(page, Grid1_fields);
            return UIHelper.Result();
        }
    }
}
