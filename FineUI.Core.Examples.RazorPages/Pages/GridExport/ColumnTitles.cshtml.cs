namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed partial class ColumnTitlesModel : ExcelExampleModel
    {
        public ColumnTitlesModel() : base("ColumnTitles", "OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }

        public override string Variant => Request.Query["variant"] == "tax" ? "tax" : string.Empty;
    }
}
