namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed partial class RowNumbersModel : ExcelExampleModel
    {
        public RowNumbersModel() : base("RowNumbers", "Sequence", "OrderNo")
        {
        }

        public override int PageIndex => ReadPageIndex();
    }
}
