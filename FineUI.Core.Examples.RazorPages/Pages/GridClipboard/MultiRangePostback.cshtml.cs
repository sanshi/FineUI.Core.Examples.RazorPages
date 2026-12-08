using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridClipboard
{
    public class MultiRangePostbackModel : PageBase
    {
        public IActionResult OnPostBtnReadSelection_Click(GridCellRange[] Grid1_selectedCellRanges, string[] Grid1_selectedCell)
        {
            var ranges = Grid1_selectedCellRanges;
            var current = Grid1_selectedCell;
            var result = new StringBuilder();
            if (ranges == null || ranges.Length == 0 || current == null || current.Length != 2)
            {
                result.Append("尚未选择单元格。");
            }
            else
            {
                // 每块的行数和列数可以不同，例如先复核两笔订单的数量和金额，再单独复核第三笔的备注。
                result.Append("活动格：").Append(string.Join(" / ", current)).Append("。");
                for (int i = 0; i < ranges.Length; i++)
                {
                    var range = ranges[i];
                    result.Append("第 ").Append(i + 1).Append(" 块：行 ").Append(string.Join("、", range.RowIDs))
                        .Append("；列 ").Append(string.Join("、", range.ColumnIDs)).Append("。");
                }
            }

            UIHelper.Label("labResult").Text("读取结果：" + result);
            return UIHelper.Result();
        }
    }
}
