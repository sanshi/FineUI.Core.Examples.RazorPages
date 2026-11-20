namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed partial class EngineComparisonModel : ExcelExampleModel
    {
        public EngineComparisonModel() : base("EngineComparison", "OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }
    }
}
