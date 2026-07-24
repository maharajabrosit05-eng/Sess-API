namespace procurement_management_sys.Models.MASTERS
{
    public class M_BRANCH_MASTER
    {
        public Guid? Branch_Master_Id { get; set; }
        public string? Branch_Code { get; set; }
        public string? Branch_Name { get; set; }
        public string? Trade_Name { get; set; }
        public string? Branch_Image_Url { get; set; }

        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }

        public string? Website { get; set; }
        public string? Address_Line_1 { get; set; }
        public string? Address_Line_2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Pincode { get; set; }
        public string? GPS_Location { get; set; }
        public string? Business_Hours { get; set; }
        public string? GST_Type { get; set; }
        public string? GST_Number { get; set; }
        public string? PAN_Number { get; set; }
        public string? MSME_Number { get; set; }
        public string? Bank_Name { get; set; }
        public string? Bank_Branch { get; set; }
        public string? IFSC_Code { get; set; }
        public string? AC_Holder_Name { get; set; }
        public string? AC_Number { get; set; }
        public string? Head_Branch_Code { get; set; }
        public string? FSS_Name { get; set; }
        public string? FSS_Number { get; set; }
        public string? Branch_Image { get; set; }
        public string? Is_Active { get; set; }
        public string? Is_Deleted { get; set; }
        public string? Created_On { get; set; }
        public string? Updated_On { get; set; }
        public string? Updated_By { get; set; }
        public string? Created_By { get; set; }
        public string? Pbl_No { get; set; }
        public string? Branch_Code_Int { get; set; }
        public string? Pre_Fix { get; set; }
        public string? Branch_Type { get; set; }
        public string? Invoice_Type { get; set; }
        public string? Ledger_Code { get; set; }

        public List<M_LEDGER_BANK_MASTER>? M_LEDGER_BANK_MASTER { get; set; }
    }

    public class M_LEDGER_BANK_MASTER
    {
        public Guid? U_Id { get; set; }
        public string? Ledger_Code { get; set; }
        public string? Bank_Name { get; set; }
        public string? Bank_Branch_Name { get; set; }
        public string? IFSC_Code { get; set; }
        public string? Acc_Holder_Name { get; set; }
        public string? Bank_AccNo { get; set; }
        public string? Is_Active { get; set; }
        public string? Created_On { get; set; }
        public string? Updated_On { get; set; }
        public string? Updated_By { get; set; }
        public string? Created_By { get; set; }
    }
 }
