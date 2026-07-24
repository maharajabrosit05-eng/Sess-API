namespace procurement_management_sys.Models.MASTERS
{
    public class TheatreEntryModel
    {

        // Entry Details 
        public string Category_Code { get; set; }
        public string Vehicle_Type { get; set; }
        public string Vehicle_No { get; set; }

        // Payment Details
        // Pay_Mode values: CASH, UPI, SPLIT
        public string Pay_Mode { get; set; }

        public decimal Cash_Amt { get; set; }
        public decimal UPI_Amt { get; set; }

        // Audit
        public string Created_By { get; set; }
    }
}
