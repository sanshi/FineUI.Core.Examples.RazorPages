namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed partial class CurrentPageAndAllModel : ExcelExampleModel
    {
        public CurrentPageAndAllModel() : base("CurrentPageAndAll", "OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }

        public override int PageIndex => ReadPageIndex();
    }
}
