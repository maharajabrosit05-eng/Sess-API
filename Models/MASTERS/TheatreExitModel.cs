namespace procurement_management_sys.Models.MASTERS
{
    public class TheatreExitModel
    {
        public string Category_Code { get; set; }
        public string Vehicle_Type { get; set; }
        public string Vehicle_No { get; set; }
        public string Updated_By { get; set; } // optional, defaults to ADMIN
    }
}
