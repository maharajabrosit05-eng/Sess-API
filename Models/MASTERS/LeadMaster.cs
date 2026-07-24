namespace procurement_management_sys.Models.MASTERS
{
    public class LeadMaster
    {
        public string? Customer_Type { get; set; } //Only For Customer
        public string? Primary_Contact { get; set; }
        public string? Ledger_Code { get; set; }
        public string? Ledger_Code_Integer { get; set; }
        public string? Ledger_Group_Code { get; set; }
        public string? Ledger_Name { get; set; }
        public string? Ledger_Display_Name { get; set; }
        public string? Email_Id { get; set; }
        public string? Mobile_No { get; set; }
        public string? Landline_no { get; set; }
        public string? Website { get; set; }
        public string? GSTIN_Treatment { get; set; }
        public string? GSTIN_Number { get; set; }
        public string? Business_Legal_Name { get; set; }
        public string? Business_Trade_Name { get; set; }
        public string? PAN_Number { get; set; }
        public string? Place_Of_Supply { get; set; }
        public string? Place_Of_Supply_Code { get; set; }
        public string? Tax_Preference { get; set; }
        public string? Currency { get; set; }
        public int? Opening_Balance { get; set; }
        public int? Credit_Limit { get; set; }
        public string? Payment_Terms { get; set; }
        public string? Enable_Portal { get; set; }
        public string? Billing_Address_Attention { get; set; }
        public string? Billing_Address_Country { get; set; }
        public string? Billing_Address_Address_One { get; set; }
        public string? Billing_Address_Address_Two { get; set; }
        public string? Billing_Address_Address_City { get; set; }
        public string? Billing_Address_Address_State { get; set; }
        public string? Billing_Address_Address_Zipcode { get; set; }
        public string? Billing_Address_Address_Phone { get; set; }
        public string? Billing_Address_Address_Fax { get; set; }
        public string? Shipping_Address_Attention { get; set; }
        public string? Shipping_Address_Country { get; set; }
        public string? Shipping_Address_Address_One { get; set; }
        public string? Shipping_Address_Address_Two { get; set; }
        public string? Shipping_Address_Address_City { get; set; }
        public string? Shipping_Address_Address_State { get; set; }
        public string? Shipping_Address_Address_Zipcode { get; set; }
        public string? Shipping_Address_Address_Phone { get; set; }
        public string? Shipping_Address_Address_Fax { get; set; }
        public string? Ledger_Image { get; set; }
        public string? Ledger_ImageUrl { get; set; }
        public string? Membership_Card { get; set; }
        public string? Payment_Mode { get; set; }
        public string? Created_By { get; set; }
        public string? Created_On { get; set; }
        public string? Updated_By { get; set; }
        public string? Updated_On { get; set; }
        public string? Is_Active { get; set; }
        public string? Remarks { get; set; }
        public string? Company_Code { get; set; }
        public string? Branch_Code { get; set; }
        public string? app_mobile { get; set; }
        public string? app_email { get; set; }
        public string? app_password { get; set; }
        public string? app_customer_type { get; set; }


        public string? Due_Date { get; set; }
        public string? Opening_Voucher_No { get; set; }

        public List<LEDGER_BANK_MASTER>? M_LEDGER_BANK_MASTER { get; set; }
        public List<LEDGER_CONTACTPERSON_MASTER>? M_LEDGER_CONTACTPERSON_MASTER { get; set; }

    }

    public class LEDGER_BANK_MASTER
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


    public class LEDGER_CONTACTPERSON_MASTER
    {
        public Guid? U_Id { get; set; }
        public string? Ledger_Code { get; set; }
        public string? Contact_Person_Name { get; set; }
        public string? Designation { get; set; }
        public string? Contact_Phone { get; set; }
        public string? Contact_Mobile { get; set; }
        public string? Is_Active { get; set; }
        public string? Created_On { get; set; }
        public string? Updated_On { get; set; }
        public string? Updated_By { get; set; }
        public string? Created_By { get; set; }
    }
}
