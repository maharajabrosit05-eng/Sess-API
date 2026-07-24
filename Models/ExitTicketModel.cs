namespace procurement_management_sys.Models
{
    public class ExitTicketModel
    {
        public string Vehicle_No { get; set; }
        public string Duration { get; set; }   // Change to string
        public decimal Amount { get; set; }        // From frontend
        public string Payment_Mode { get; set; }
        public string Created_By { get; set; }
    }
    public class EditExitPaymentModel
    {
        public string Voucher_No { get; set; }  // Use Voucher Number to identify
        public string Payment_Mode { get; set; }
        public string Updated_By { get; set; }
    }
}
