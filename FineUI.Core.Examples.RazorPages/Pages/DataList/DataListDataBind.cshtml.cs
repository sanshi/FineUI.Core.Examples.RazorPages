using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.RazorPages.Pages.DataList
{
    public class DataListDataBindModel : PageBase
    {
        public DataListItem[] DataListItems { get; private set; }

        public void OnGet()
        {
            DataListItems = CreateCityItems(false);
        }

        private static DataListItem[] CreateCityItems(bool reverse)
        {
            var cities = new[]
            {
                new { Id = "beijing", Name = "北京" },
                new { Id = "shanghai", Name = "上海" },
                new { Id = "guangzhou", Name = "广州" }
            };

            if (reverse)
            {
                Array.Reverse(cities);
            }

            var dataList = new global::FineUI.Core.DataList
            {
                DataTextField = "Name",
                DataValueField = "Id",
                DataSource = cities
            };
            dataList.DataBind();
            return dataList.Items.ToArray();
        }

        public IActionResult OnPostBtnReload_Click()
        {
            UIHelper.DataList("DataList1").LoadData(CreateCityItems(true));
            UIHelper.HiddenField("hfLoadedCount").Text("0");
            UIHelper.Button("btnAppend").Text("加载更多");
            UIHelper.Button("btnAppend").Enabled(true);
            UIHelper.Label("labResult").Text("数据数量：3");
            return UIHelper.Result();
        }

        public IActionResult OnPostBtnAppend_Click(int loadedCount)
        {
            var remainingCities = new[]
            {
                new DataListItem("深圳", "shenzhen"),
                new DataListItem("杭州", "hangzhou"),
                new DataListItem("南京", "nanjing")
            };
            if (loadedCount < 0 || loadedCount >= remainingCities.Length)
            {
                return UIHelper.Result();
            }

            // 每次最多取两个城市，最后一批只剩南京，按实际追加的数量推进。
            var nextCities = remainingCities.Skip(loadedCount).Take(2).ToArray();
            loadedCount += nextCities.Length;
            UIHelper.DataList("DataList1").AppendData(nextCities);
            UIHelper.HiddenField("hfLoadedCount").Text(loadedCount.ToString());
            UIHelper.Label("labResult").Text("数据数量：" + (3 + loadedCount));
            if (loadedCount == remainingCities.Length)
            {
                UIHelper.Button("btnAppend").Text("全部加载完毕");
                UIHelper.Button("btnAppend").Enabled(false);
            }
            return UIHelper.Result();
        }
    }
}
