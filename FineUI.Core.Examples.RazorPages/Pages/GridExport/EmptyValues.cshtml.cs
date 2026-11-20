namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed partial class EmptyValuesModel : ExcelExampleModel
    {
        public EmptyValuesModel() : base("EmptyValues", "Amount", "CreatedAt")
        {
        }

        public override string Variant => Request.Query["variant"] == "empty" ? "empty" : string.Empty;
    }
}
