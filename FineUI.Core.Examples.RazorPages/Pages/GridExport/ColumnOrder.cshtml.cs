namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed partial class ColumnOrderModel : ExcelExampleModel
    {
        public ColumnOrderModel() : base("ColumnOrder", "OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }
    }
}
