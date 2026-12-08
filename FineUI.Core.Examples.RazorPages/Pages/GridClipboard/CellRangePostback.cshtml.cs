using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridClipboard
{
    public class CellRangePostbackModel : PageBase
    {
        public IActionResult OnPostBtnReadSelection_Click(GridCellRange[] Grid1_selectedCellRanges, string[] Grid1_selectedCell)
        {
            var ranges = Grid1_selectedCellRanges;
            var current = Grid1_selectedCell;
            string result = "尚未选择单元格。";
            if (ranges != null && current != null && current.Length == 2 && ranges.Length > 0)
            {
                // 连续选区示例只读活动块，使起选格和下列行列标识始终对应同一块。
                var range = ranges[ranges.Length - 1];
                result = "起选格：" + string.Join(" / ", current)
                    + "。行：" + string.Join("、", range.RowIDs)
                    + "。列：" + string.Join("、", range.ColumnIDs) + "。";
                if (ranges.Length > 1)
                {
                    result += "另有 " + (ranges.Length - 1) + " 个选区，可在“后台读取复核选区”查看全部位置。";
                }
            }

            UIHelper.Label("labResult").Text("读取结果：" + result);
            return UIHelper.Result();
        }
    }
}
