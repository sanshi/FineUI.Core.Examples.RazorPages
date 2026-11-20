namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed partial class SelectColumnsModel : ExcelExampleModel
    {
        public SelectColumnsModel() : base("SelectColumns", "OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }
    }
}
