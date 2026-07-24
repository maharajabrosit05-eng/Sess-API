namespace procurement_management_sys.Models.MASTERS
{
    public class M_RATE_MASTER
    {
        public int Rate_Id { get; set; }

        public string CategoryCode { get; set; }

        public decimal First_Hour_Amount { get; set; }
        public decimal Addon_Amount { get; set; }

        public string Is_Active { get; set; }

        public string Created_By { get; set; }

        public DateTime? Created_On { get; set; }
    }
}
