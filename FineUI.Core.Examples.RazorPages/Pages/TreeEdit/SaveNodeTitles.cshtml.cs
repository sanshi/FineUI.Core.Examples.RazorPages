using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

namespace FineUI.Core.Examples.RazorPages.Pages.TreeEdit
{
    public class SaveNodeTitlesModel : PageBase
    {
        private const string Topic = "TreeEdit.Changes";

        public string SavedStateJson => TreeDemoState.ForScript(TreeDemoStore.Read(HttpContext.Session, Topic, false));

        public IActionResult OnPostBtnSave_Click(string Tree1_modifiedData, int version)
        {
            JObject changes;
            try
            {
                if (string.IsNullOrEmpty(Tree1_modifiedData) || Tree1_modifiedData.Length > 16384)
                {
                    return BadRequest();
                }
                changes = JObject.Parse(Tree1_modifiedData);
            }
            catch (Newtonsoft.Json.JsonException)
            {
                return BadRequest();
            }
            var next = TreeDemoStore.Save(HttpContext.Session, Topic, false, changes, version);
            int confirmedVersion = next == null ? -1 : (int)next["version"];
            FineUI.Core.PageContext.InvokeFunction("completeTreeSave", confirmedVersion);
            return UIHelper.Result();
        }
    }
}
