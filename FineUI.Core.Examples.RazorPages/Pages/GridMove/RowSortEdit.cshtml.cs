using System.Collections.Generic;
using System.Data;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.GridMove
{
    public class RowSortEditModel : PageBase
    {
        private const string SavedRowsKey = "GridMove.RowSortEdit";

        public void OnGet()
        {
            ViewBag.Grid1DataSource = LoadStudents();
        }

        private DataTable LoadStudents()
        {
            var students = DataSourceUtil.GetDataTable();
            var savedRows = HttpContext.Session.GetObject<string>(SavedRowsKey);
            if (savedRows != null && TryApplyRows(students, JArray.Parse(savedRows), out var sorted))
            {
                return sorted;
            }
            return students;
        }

        // 每个原有学生必须恰好出现一次。只接受本页可编辑的姓名，其他字段仍从原数据源读取。
        private static bool TryApplyRows(DataTable original, JArray savedRows, out DataTable sorted)
        {
            sorted = original.Clone();
            if (savedRows == null || savedRows.Count != original.Rows.Count)
            {
                return false;
            }

            var source = original.Rows.Cast<DataRow>().ToDictionary(row => row["Id"].ToString());
            var seen = new HashSet<string>();
            foreach (var item in savedRows)
            {
                var saved = item as JObject;
                if (saved == null || saved.Count != 2 || saved["id"]?.Type != JTokenType.String
                    || saved["name"]?.Type != JTokenType.String)
                {
                    return false;
                }
                string id = (string)saved["id"];
                string name = (string)saved["name"];
                if (!source.TryGetValue(id, out var row) || !seen.Add(id)
                    || string.IsNullOrWhiteSpace(name) || name.Length > 80)
                {
                    return false;
                }
                var values = row.ItemArray;
                values[original.Columns["Name"].Ordinal] = name;
                sorted.Rows.Add(values);
            }
            return true;
        }

        public IActionResult OnPostBtnSaveToDB_Click(JArray students)
        {
            if (TryApplyRows(DataSourceUtil.GetDataTable(), students, out _))
            {
                string json = students.ToString(Formatting.None);
                HttpContext.Session.SetObject(SavedRowsKey, json);
                ShowNotify("数据保存成功！");
            }
            else
            {
                ShowNotify("学生顺序或姓名无效，请检查后再保存。");
            }
            return UIHelper.Result();
        }
    }
}
