using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridClipboard
{
    public class CellRangePostbackModel : PageBase
    {
        public IActionResult OnPostBtnReadSelection_Click(GridCellRange[] Grid1_selectedCellRanges, string[] Grid1_selectedCell)
        {
            var ranges = Grid1_selectedCellRanges ?? Array.Empty<GridCellRange>();
            var current = Grid1_selectedCell;
            string startCell = current != null && current.Length == 2 ? string.Join(" / ", current) : "无";
            var lines = new List<string>
            {
                "起始单元格：" + startCell,
                "选区数量：" + ranges.Length
            };

            // 例如行 105、118 与列 Quantity、Amount 组成四格，按行列顺序列出位置即可。
            for (int i = 0; i < ranges.Length; i++)
            {
                var range = ranges[i];
                var cells = new List<string>();
                foreach (string rowId in range.RowIDs)
                {
                    foreach (string columnId in range.ColumnIDs)
                    {
                        cells.Add(rowId + " / " + columnId);
                    }
                }

                lines.Add($"选区 {i + 1}（{cells.Count} 格）：{string.Join("、", cells)}");
            }

            UIHelper.Label("labResult").Text(string.Join("\n", lines));
            return UIHelper.Result();
        }
    }
}
