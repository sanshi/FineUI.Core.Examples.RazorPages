using System.Data;

namespace FineUI.Core.Examples.RazorPages.Pages.GridExport
{
    public sealed class StudentImagesModel : ExcelExampleModel
    {
        public StudentImagesModel() : base("StudentImages", "Number", "Name", "Gender", "EntranceYear", "AtSchool", "Major", "Group", "LogTime")
        {
        }

        public DataTable Students => DataSourceUtil.GetDataTable();
    }
}
