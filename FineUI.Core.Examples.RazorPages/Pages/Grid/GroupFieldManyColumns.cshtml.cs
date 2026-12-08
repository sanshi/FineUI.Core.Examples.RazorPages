using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.RazorPages.Pages.Grid
{
    public class GroupFieldManyColumnsModel : PageBase
    {
        public void OnGet()
        {
            var columns = MonthlyReport.CreateColumns();
            columns.Insert(0, new RowNumberField());
            ViewBag.Grid1Columns = columns.ToArray();
            ViewBag.Grid1DataSource = MonthlyReport.CreateRows();
        }
    }
}
