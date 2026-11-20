namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed partial class DataTableModel : ExcelExampleModel
    {
        public DataTableModel() : base("DataTable", "Name", "Amount", "CreatedAt")
        {
        }

        public System.Data.DataTable Table => ExcelExportExamples.ExcelExportDemo.CreateTable(false);
    }
}
