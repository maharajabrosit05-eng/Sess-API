using Amazon.S3.Transfer;
using Amazon.S3;
using CommonModels;
using CommonServices;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using procurement_management_sys.Models.MASTERS;
using procurement_management_sys.Models;
using System.Data;
using System.Text;
using WIN_BOT;
using Amazon;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Route("api/lead")]
    [ApiController]
    public class LeadMasterController : Controller
    {
        #region Save LeadMaster & Bank Details & Contact Masters
        [HttpPost]
        [Route("save")]
        public async Task<IActionResult> Save(LeadMaster customer)
        {
            JObject jobject = new JObject();
            // check emp_id if alredy exist or not
            string checkEmpIdQuery = "SELECT COUNT(*) FROM M_LEDGER_MASTER WHERE Primary_Contact='" + customer.Primary_Contact + "'";
            int EmpIdCount = SQLService.ExecuteScalarQuery(checkEmpIdQuery);
            if (EmpIdCount > 0)
            {
                jobject.Add("status", false);
                jobject.Add("message", "This Contact Number Is Already Exist");
            }
            else
            {
                //upload image in aws
                string orgb64String = customer?.Ledger_ImageUrl?.ToString()?.Replace("data:image/jpeg;base64,", "");
                orgb64String = orgb64String.Replace("data:image/jpg;base64,", "");
                orgb64String = orgb64String.Replace("data:image/png;base64,", "");

                var accessKeyId = AWSFolderName.AccessKeyId;
                var secretAccessKey = AWSFolderName.SecretAccessKey;
                var bucketName = AWSFolderName.BucketName;

                // Specify the AWS region and S3 bucket name
                var region = RegionEndpoint.APSouth1; // Change this to your desired region

                // Create an S3 clientn
                var credentials = new Amazon.Runtime.BasicAWSCredentials(accessKeyId, secretAccessKey);
                var s3Client = new AmazonS3Client(credentials, region);

                var fileData = Convert.FromBase64String(orgb64String);
                // Specify a unique key for the object in S3 (e.g., filename)
                var folderName = "employee";
                Random random = new Random();
                // Generate a random integer
                int randomNumber = random.Next(100000, 1000000); // Random number between 100000 and 999999
                var keyName = $"{folderName}/{customer.Ledger_Code}_{randomNumber}.png"; // Ensure the file has a .pdf extension

                // Upload the base 64 to S3
                await UploadBytesAsync(s3Client, bucketName, keyName, fileData);

                customer = await LoadLedgerMaxCode(customer);
                var LeadMaster = new LeadMaster
                {
                    Customer_Type = customer?.Customer_Type?.ToString().ToUpper() ?? "",
                    Primary_Contact = customer?.Primary_Contact?.ToString().ToUpper() ?? "",
                    Ledger_Code = customer?.Ledger_Code?.ToString() ?? "",
                    Ledger_Code_Integer = customer?.Ledger_Code_Integer,
                    Ledger_Group_Code = customer?.Ledger_Group_Code?.ToString() ?? "",
                    Ledger_Name = customer?.Ledger_Name?.ToString().ToUpper() ?? "",
                    Ledger_Display_Name = customer?.Ledger_Display_Name?.ToString().ToUpper() ?? "",
                    Email_Id = customer?.Email_Id?.ToString() ?? "",
                    Mobile_No = customer?.Mobile_No?.ToString() ?? "",
                    Landline_no = customer?.Landline_no?.ToString() ?? "",
                    Website = customer?.Website?.ToString() ?? "",
                    GSTIN_Treatment = customer?.GSTIN_Treatment?.ToString() ?? "",
                    GSTIN_Number = customer?.GSTIN_Number?.ToString() ?? "",
                    Business_Legal_Name = customer?.Business_Legal_Name?.ToString().ToUpper() ?? "",
                    Business_Trade_Name = customer?.Business_Trade_Name?.ToString().ToUpper() ?? "",
                    PAN_Number = customer?.PAN_Number?.ToString().ToUpper() ?? "",
                    Place_Of_Supply = customer?.Place_Of_Supply?.ToString().ToUpper() ?? "",
                    Place_Of_Supply_Code = customer?.Place_Of_Supply_Code?.ToString() ?? "",
                    Tax_Preference = customer?.Tax_Preference?.ToString().ToUpper() ?? "",
                    Currency = customer?.Tax_Preference?.ToString() ?? "",
                    Opening_Balance = customer?.Opening_Balance ?? 0,
                    Credit_Limit = customer?.Credit_Limit ?? 0,
                    Payment_Terms = customer?.Payment_Terms?.ToString() ?? "",
                    Enable_Portal = null,
                    Billing_Address_Attention = customer?.Billing_Address_Attention?.ToString() ?? "",
                    Billing_Address_Country = customer?.Billing_Address_Country?.ToString() ?? "",
                    Billing_Address_Address_One = customer?.Billing_Address_Address_One?.ToString() ?? "",
                    Billing_Address_Address_Two = customer?.Billing_Address_Address_Two?.ToString() ?? "",
                    Billing_Address_Address_City = customer?.Billing_Address_Address_City?.ToString() ?? "",
                    Billing_Address_Address_State = customer?.Billing_Address_Address_State?.ToString() ?? "",
                    Billing_Address_Address_Zipcode = customer?.Billing_Address_Address_Zipcode?.ToString() ?? "",
                    Billing_Address_Address_Phone = customer?.Billing_Address_Address_Phone?.ToString() ?? "",
                    Billing_Address_Address_Fax = customer?.Billing_Address_Address_Fax?.ToString() ?? "",
                    Shipping_Address_Attention = customer?.Shipping_Address_Attention?.ToString() ?? "",
                    Shipping_Address_Country = customer?.Shipping_Address_Country?.ToString() ?? "",
                    Shipping_Address_Address_One = customer?.Shipping_Address_Address_One?.ToString() ?? "",
                    Shipping_Address_Address_Two = customer?.Shipping_Address_Address_Two?.ToString() ?? "",
                    Shipping_Address_Address_City = customer?.Shipping_Address_Address_City?.ToString() ?? "",
                    Shipping_Address_Address_State = customer?.Shipping_Address_Address_State?.ToString() ?? "",
                    Shipping_Address_Address_Zipcode = customer?.Shipping_Address_Address_Zipcode?.ToString() ?? "",
                    Shipping_Address_Address_Phone = customer?.Shipping_Address_Address_Phone?.ToString() ?? "",
                    Shipping_Address_Address_Fax = customer?.Shipping_Address_Address_Fax?.ToString() ?? "",
                    Ledger_Image = null,
                    Ledger_ImageUrl = keyName ?? DBNull.Value.ToString(),
                    Membership_Card = customer?.Membership_Card?.ToString() ?? "",
                    Payment_Mode = customer?.Created_By?.ToString() ?? "",
                    Created_By = customer?.Payment_Mode?.ToString() ?? "",
                    Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                    Updated_By = null,
                    Updated_On = null,
                    Is_Active = customer?.Is_Active ?? "A",
                    Remarks = customer?.Remarks ?? "",
                    Branch_Code = customer?.Branch_Code ?? "",
                    Company_Code = customer?.Company_Code ?? "",
                    M_LEDGER_CONTACTPERSON_MASTER = null,
                    M_LEDGER_BANK_MASTER = null,

                    Due_Date = customer?.Due_Date ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                    Opening_Voucher_No = customer?.Opening_Voucher_No ?? "",
                };
                //*** Important *** //
                var ignoredColumns = new List<string> { "Enable_Portal", "app_password", "app_customer_type", "app_email", "app_mobile", "Ledger_Image", "Updated_By", "Updated_On", "M_LEDGER_BANK_MASTER", "M_LEDGER_CONTACTPERSON_MASTER", };
                var InsertQuery = SQLHelper.BuildInsertQuery(LeadMaster, "M_LEDGER_MASTER", ignoredColumns);
                int result = SQLService.ExecuteNonQuery(InsertQuery);
                if (result > 0)
                {
                    var bankDetails = await SaveBankDetails(customer);
                    var conatct = await SaveContactDetails(customer);
                    if (customer.Opening_Balance > 0)
                    {
                        var account_entry = await save_account_entry(customer, "Save");
                    }

                    jobject.Add("status", true);
                    jobject.Add("message", "Saved Successfully");
                }
                else
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Cannot Saved!");
                }
            }
            return Ok(jobject.ToString());
        }
        private async Task<SqlResponse> SaveBankDetails(LeadMaster customer)
        {
            var res = 0;
            JObject jobject = new JObject();
            foreach (var item in customer.M_LEDGER_BANK_MASTER)
            {
                if (customer.M_LEDGER_BANK_MASTER.Count > 0)
                {
                    Guid guid = Guid.NewGuid();
                    var BankDetails = new LEDGER_BANK_MASTER
                    {
                        U_Id = guid,
                        Ledger_Code = customer.Branch_Code,
                        Acc_Holder_Name = item.Acc_Holder_Name,
                        Bank_AccNo = item.Bank_AccNo,
                        IFSC_Code = item.IFSC_Code,
                        Bank_Name = item.Bank_Name,
                        Bank_Branch_Name = item.Bank_Branch_Name,
                        Is_Active = "A",
                        Created_By = item.Acc_Holder_Name,
                        Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                        Updated_By = null,
                        Updated_On = null

                    };

                    //*** Important *** //
                    var ignoredColumns = new List<string> { "Updated_By", "Updated_On" };

                    var InsertQuery = SQLHelper.BuildInsertQuery(BankDetails, "M_LEDGER_BANK_MASTER", ignoredColumns);
                    res = SQLService.ExecuteNonQuery(InsertQuery);
                }
            }
            if (res > 0)
            {
                return new SqlResponse { message = "Saved Sucessfully", status = true, count = res };
            }
            else
            {
                return new SqlResponse { message = "Cannot Saved ", status = false, count = res };

            }
        }
        private async Task<SqlResponse> SaveContactDetails(LeadMaster customer)
        {
            var res = 0;
            JObject jobject = new JObject();
            foreach (var item in customer.M_LEDGER_CONTACTPERSON_MASTER)
            {
                if (customer.M_LEDGER_CONTACTPERSON_MASTER.Count > 0)
                {
                    Guid guid = Guid.NewGuid();
                    var ContactDetails = new LEDGER_CONTACTPERSON_MASTER
                    {
                        U_Id = guid,
                        Ledger_Code = customer.Ledger_Code,
                        Contact_Person_Name = item.Contact_Person_Name,
                        Designation = item.Designation,
                        Contact_Phone = item.Contact_Phone,
                        Contact_Mobile = item.Contact_Mobile,
                        Is_Active = "A",
                        Created_By = customer.Ledger_Code,
                        Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                        Updated_By = null,
                        Updated_On = null
                    };

                    //*** Important *** //
                    var ignoredColumns = new List<string> { "Updated_By", "Updated_On" };

                    var InsertQuery = SQLHelper.BuildInsertQuery(ContactDetails, "M_LEDGER_CONTACTPERSON_MASTER", ignoredColumns);
                    res = SQLService.ExecuteNonQuery(InsertQuery);
                }
            }
            if (res > 0)
            {
                return new SqlResponse { message = "Saved Sucessfully", status = true, count = res };
            }
            else
            {
                return new SqlResponse { message = "Cannot Saved ", status = false, count = res };

            }
        }
        #endregion LeadMaster & Bank Details & Contact Masters


        //#region Save Account Entry
        //private async Task<SqlResponse> save_account_entry(LeadMaster customer, string mode)
        //{
        //    var res = 0;
        //    JObject jobject = new JObject();
        //    StringBuilder sb = new StringBuilder();

        //    var vch_type = "OPENING_BALANCE";
        //    if (mode == "Update")
        //    {
        //        StringBuilder sb1 = new StringBuilder();
        //        sb1.Append($"delete from V_GST_DATA where voucher_no='{customer.Opening_Voucher_No}' and Voucher_Type='{vch_type}' and Branch_Code='{customer.Branch_Code}'");
        //        sb1.Append($"delete from V_ACCOUNT_ENTRY where voucher_no='{customer.Opening_Voucher_No}' and Voucher_Type='{vch_type}' and Branch_Code='{customer.Branch_Code}';");
        //        sb1.Append($"delete from V_OVERDUE_CUSTOMER where Voucher_No='{customer.Opening_Voucher_No}' and Voucher_Type='{vch_type}' and Branch_Code='{customer.Branch_Code}';");

        //        int result1 = SQLService.ExecuteNonQuery(sb1.ToString());
        //    }

        //    string Acc_Code = "", Voucher_No1 = "", Voucher_Date1 = "", Voucher_Time = "", Voucher_Type1 = "", Supplier_Bill_No = "", Supplier_Bill_Date = "", Sales_Bill_No = "",
        //            Sales_Bill_Date = "", Transaction_Type = "", CR = "", DR = "", R_Status = "", Remarks = "", Acc_Entry_Status = "";

        //    if (customer.Payment_Mode == "CREDIT" && customer.Opening_Balance > 0)
        //    {
        //        //Acc_Code = (customer.V_ACCOUNT_ENTRY[i].Acc_Code).ToString();
        //        //Voucher_No1 = (customer.V_ACCOUNT_ENTRY[i].Voucher_No).ToString();
        //        //Voucher_Date1 = (customer.V_ACCOUNT_ENTRY[i].Voucher_Date).ToString();
        //        //Voucher_Time = (customer.V_ACCOUNT_ENTRY[i].Voucher_Time).ToString();
        //        //Voucher_Type1 = (customer.Vch_type).ToString();
        //        //Sales_Bill_No = (customer.V_ACCOUNT_ENTRY[i].Voucher_No).ToString() ?? "0";
        //        //Sales_Bill_Date = (customer.V_ACCOUNT_ENTRY[i].Voucher_Date).ToString() ?? "0";
        //        //Transaction_Type = (customer.V_ACCOUNT_ENTRY[i].Transaction_Type).ToString() ?? "0";
        //        //CR = (customer.V_ACCOUNT_ENTRY[i].CR).ToString() ?? "0";
        //        //DR = (customer.V_ACCOUNT_ENTRY[i].DR).ToString() ?? "0";
        //        //R_Status = (R_Status).ToString() ?? "0";
        //        //Remarks = (Remarks).ToString() ?? "0";
        //        //Acc_Entry_Status = (customer.V_ACCOUNT_ENTRY[i].Acc_Entry_Status).ToString() ?? "0";

        //        //CR Section
        //        //For Bill Value 
        //        {
        //            sb.Append("exec post_Account_Entry ");
        //            string guid1 = Guid.NewGuid().ToString();
        //            sb.Append(SQLService.AddStringSQLParameter(guid1, true, "G"));  //U_Id
        //            sb.Append(SQLService.AddStringSQLParameter(Acc_Code ?? "", true, null)); //Acc Code                
        //            sb.Append(SQLService.AddStringSQLParameter(Voucher_No1 ?? "", true, null));  //Voucher_No
        //            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));  //Voucher_Date
        //            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));   //VoucherTime
        //            sb.Append(SQLService.AddStringSQLParameter(vch_type ?? "", true, null));   //VoucherType
        //            sb.Append(SQLService.AddStringSQLParameter("" ?? "", true, null));   //Supplier_Bill_No
        //            sb.Append(SQLService.AddStringSQLParameter("", true, null)); //Supplier_Bill_Date
        //            sb.Append(SQLService.AddStringSQLParameter(Sales_Bill_No, true, null)); //Sale_Bill_No
        //            sb.Append(SQLService.AddStringSQLParameter(Sales_Bill_Date, true, null)); //Sale_Bill_Date               
        //            sb.Append(SQLService.AddStringSQLParameter(Transaction_Type, true, null));   //Transaction Type
        //            sb.Append(SQLService.AddStringSQLParameter(CR ?? "", true, "0"));  //CR
        //            sb.Append(SQLService.AddStringSQLParameter(DR ?? "", true, "0"));  // DR
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Branch_Code, true, null));  //Branch Code
        //            sb.Append(SQLService.AddStringSQLParameter("001", true, null));  //Financial Code
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Company_Code, true, null));  //Company Code
        //            sb.Append(SQLService.AddStringSQLParameter(Remarks ?? "", true, null));   //Remarks
        //            sb.Append(SQLService.AddStringSQLParameter("", true, null));   //Shift Reg No
        //            sb.Append(SQLService.AddStringSQLParameter("", true, null));   //Cashier Reg No
        //            sb.Append(SQLService.AddStringSQLParameter("A", true, null));   //Acc Entry Status
        //            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));  //Created Date
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Created_By, true, null));   //Billed_By
        //            sb.Append(SQLService.AddStringSQLParameter("", false, null));   //Billed_Counter
        //            sb.Append(";");
        //            sb.AppendLine();

        //        }


        //        #region Save LeadMaster Overdue

        //        {
        //            sb.Append("exec post_Overdue_LeadMaster ");
        //            string guidValue = Guid.NewGuid().ToString();
        //            sb.Append(SQLService.AddStringSQLParameter(guidValue, true, "G"));  //U_Id
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Opening_Voucher_No?.ToString() ?? "", true, null)); //Voucher_No
        //            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));   //VoucherDate
        //            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));   //VoucherTime
        //            sb.Append(SQLService.AddStringSQLParameter(vch_type ?? "", true, null));   //VoucherType
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Opening_Voucher_No?.ToString() ?? "", true, null)); //Voucher_Date
        //            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null)); //Ref_Voucher_Date
        //                                                                                                                      //sb.Append(SQLService.AddStringSQLParameter(customer.Branch_Code ?? "", true, null));   //Supplier_Code               
        //            sb.Append(SQLService.AddStringSQLParameter(Acc_Code, true, null)); //acc code
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Due_Date?.ToString(), true, null)); //Ref_Voucher_Date
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Opening_Balance?.ToString() ?? "", true, null)); //Bill_Amount
        //            sb.Append(SQLService.AddStringSQLParameter(Convert.ToString(0) ?? "0", true, "0"));  //Received Amount
        //            sb.Append(SQLService.AddStringSQLParameter("0", true, "0"));   //Adjusted Amount
        //            sb.Append(SQLService.AddStringSQLParameter("0", true, "0"));   //Return Amount
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Branch_Code ?? "", true, null));  //Branch Code
        //            sb.Append(SQLService.AddStringSQLParameter("001", true, null));  //Financial Code
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Company_Code ?? "", true, null));  //Company Code
        //            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));  //Created Date
        //            sb.Append(SQLService.AddStringSQLParameter("A", true, null));   //Record Status
        //            sb.Append(SQLService.AddStringSQLParameter("", true, null));   //Remarks
        //            sb.Append(SQLService.AddStringSQLParameter(customer.Created_By ?? "", true, null));   //Billed_By
        //            sb.Append(SQLService.AddStringSQLParameter("", false, null));   //Billed_Counter

        //            sb.Append(";");
        //            sb.AppendLine();
        //        }

        //        #endregion
        //    }

        //        int result = SQLService.ExecuteNonQuery(sb.ToString());
        //        if (result > 0)
        //        {

        //            jobject.Add("status", true);
        //            jobject.Add("message", "Saved Successfully");

        //        }
        //        else
        //        {
        //            jobject.Add("status", false);
        //            jobject.Add("message", "Cannot Save Accounts.");
        //        }
        //        return Ok(jobject.ToString());



        //}

        //#endregion

        #region Save Account Entry
        private async Task<IActionResult> save_account_entry(LeadMaster customer, string mode)
        {
            var res = 0;
            JObject jobject = new JObject();
            StringBuilder sb = new StringBuilder();
            var vch_type = "Opening_Balance";
            var voucher_No = $"{customer.Ledger_Code}/Opening_Balance";

            if (mode == "Update")
            {
                StringBuilder sb1 = new StringBuilder();
                sb1.Append($"delete from V_ACCOUNT_ENTRY where voucher_no='{voucher_No}' and Voucher_Type='{vch_type}' ");
                sb1.Append($"delete from V_OVERDUE_CUSTOMER where Voucher_No='{voucher_No}' and Voucher_Type='{vch_type}'");

                int result1 = SQLService.ExecuteNonQuery(sb1.ToString());
            }


            var Opening_balance1 = customer?.Opening_Balance ?? 0;
            var Opening_balance = Opening_balance1.ToString();
            if (customer.Opening_Balance > 0)
            {
                //CR Section
                //For Bill Value 
                sb.Append("exec post_Account_Entry ");
                string guid1 = Guid.NewGuid().ToString();
                sb.Append(SQLService.AddStringSQLParameter(guid1, true, "G"));  //U_Id
                sb.Append(SQLService.AddStringSQLParameter(customer.Ledger_Code ?? "", true, null)); //Acc Code                
                sb.Append(SQLService.AddStringSQLParameter(voucher_No ?? "", true, null));  //Voucher_No
                sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));  //Voucher_Date
                sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));   //VoucherTime
                sb.Append(SQLService.AddStringSQLParameter(vch_type ?? "", true, null));   //VoucherType
                sb.Append(SQLService.AddStringSQLParameter("" ?? "", true, null));   //Supplier_Bill_No
                sb.Append(SQLService.AddStringSQLParameter("", true, null)); //Supplier_Bill_Date
                sb.Append(SQLService.AddStringSQLParameter(customer.Opening_Voucher_No, true, null)); //Sale_Bill_No
                sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null)); //Sale_Bill_Date               
                sb.Append(SQLService.AddStringSQLParameter("DR", true, null));   //Transaction Type
                sb.Append(SQLService.AddStringSQLParameter("0"));  //CR
                sb.Append(SQLService.AddStringSQLParameter(Opening_balance, true, null));  // DR
                sb.Append(SQLService.AddStringSQLParameter(customer.Branch_Code, true, null));  //Branch Code
                sb.Append(SQLService.AddStringSQLParameter("001", true, null));  //Financial Code
                sb.Append(SQLService.AddStringSQLParameter(customer.Company_Code, true, null));  //Company Code
                sb.Append(SQLService.AddStringSQLParameter(customer.Remarks ?? "", true, null));   //Remarks
                sb.Append(SQLService.AddStringSQLParameter("", true, null));   //Shift Reg No
                sb.Append(SQLService.AddStringSQLParameter("", true, null));   //Cashier Reg No
                sb.Append(SQLService.AddStringSQLParameter("A", true, null));   //Acc Entry Status
                sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));  //Created Date
                sb.Append(SQLService.AddStringSQLParameter(customer.Created_By, true, null));   //Billed_By
                sb.Append(SQLService.AddStringSQLParameter("", false, null));   //Billed_Counter
                sb.Append(";");
                sb.AppendLine();


                sb.Append("exec post_Account_Entry ");
                string guid2 = Guid.NewGuid().ToString();
                sb.Append(SQLService.AddStringSQLParameter(guid2, true, "G"));  //U_Id
                sb.Append(SQLService.AddStringSQLParameter("L000051", true, null)); //Acc Code  for opening balance              
                sb.Append(SQLService.AddStringSQLParameter(voucher_No ?? "", true, null));  //Voucher_No
                sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));  //Voucher_Date
                sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));   //VoucherTime
                sb.Append(SQLService.AddStringSQLParameter(vch_type ?? "", true, null));   //VoucherType
                sb.Append(SQLService.AddStringSQLParameter("" ?? "", true, null));   //Supplier_Bill_No
                sb.Append(SQLService.AddStringSQLParameter("", true, null)); //Supplier_Bill_Date
                sb.Append(SQLService.AddStringSQLParameter(customer.Opening_Voucher_No, true, null)); //Sale_Bill_No
                sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null)); //Sale_Bill_Date               
                sb.Append(SQLService.AddStringSQLParameter("CR", true, null));   //Transaction Type
                sb.Append(SQLService.AddStringSQLParameter(Opening_balance, true, null));  // CR
                sb.Append(SQLService.AddStringSQLParameter("0"));  //DR
                sb.Append(SQLService.AddStringSQLParameter(customer.Branch_Code, true, null));  //Branch Code
                sb.Append(SQLService.AddStringSQLParameter("001", true, null));  //Financial Code
                sb.Append(SQLService.AddStringSQLParameter(customer.Company_Code, true, null));  //Company Code
                sb.Append(SQLService.AddStringSQLParameter(customer.Remarks ?? "", true, null));   //Remarks
                sb.Append(SQLService.AddStringSQLParameter("", true, null));   //Shift Reg No
                sb.Append(SQLService.AddStringSQLParameter("", true, null));   //Cashier Reg No
                sb.Append(SQLService.AddStringSQLParameter("A", true, null));   //Acc Entry Status
                sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));  //Created Date
                sb.Append(SQLService.AddStringSQLParameter(customer.Created_By, true, null));   //Billed_By
                sb.Append(SQLService.AddStringSQLParameter("", false, null));   //Billed_Counter
                sb.Append(";");
                sb.AppendLine();

            }

            #region Save LeadMaster Overdue

            //Acc_Code = (franchiseinward.V_OVERDUE_CUSTOMER[0].Acc_Code).ToString();

            sb.Append("exec post_Overdue_LeadMaster ");
            string guidValue = Guid.NewGuid().ToString();
            sb.Append(SQLService.AddStringSQLParameter(guidValue, true, "G"));  //U_Id
            sb.Append(SQLService.AddStringSQLParameter(voucher_No?.ToString() ?? "", true, null)); //Voucher_No
            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));   //VoucherDate
            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));   //VoucherTime
            sb.Append(SQLService.AddStringSQLParameter(vch_type ?? "", true, null));   //VoucherType
            sb.Append(SQLService.AddStringSQLParameter(customer.Opening_Voucher_No?.ToString() ?? "", true, null)); //Voucher_Date
            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null)); //Ref_Voucher_Date
                                                                                                                      //sb.Append(SQLService.AddStringSQLParameter(customer.Branch_Code ?? "", true, null));   //Supplier_Code               
            sb.Append(SQLService.AddStringSQLParameter(customer.Ledger_Code, true, null)); //acc code
            sb.Append(SQLService.AddStringSQLParameter(customer.Due_Date?.ToString(), true, null)); //Ref_Voucher_Date
            sb.Append(SQLService.AddStringSQLParameter(customer.Opening_Balance?.ToString() ?? "", true, null)); //Bill_Amount
            sb.Append(SQLService.AddStringSQLParameter(Convert.ToString(0) ?? "0", true, "0"));  //Received Amount
            sb.Append(SQLService.AddStringSQLParameter("0", true, "0"));   //Adjusted Amount
            sb.Append(SQLService.AddStringSQLParameter("0", true, "0"));   //Return Amount
            sb.Append(SQLService.AddStringSQLParameter(customer.Branch_Code ?? "", true, null));  //Branch Code
            sb.Append(SQLService.AddStringSQLParameter("001", true, null));  //Financial Code
            sb.Append(SQLService.AddStringSQLParameter(customer.Company_Code ?? "", true, null));  //Company Code
            sb.Append(SQLService.AddStringSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"), true, null));  //Created Date
            sb.Append(SQLService.AddStringSQLParameter("A", true, null));   //Record Status
            sb.Append(SQLService.AddStringSQLParameter("", true, null));   //Remarks
            sb.Append(SQLService.AddStringSQLParameter(customer.Created_By ?? "", true, null));   //Billed_By
            sb.Append(SQLService.AddStringSQLParameter("", false, null));   //Billed_Counter

            sb.Append(";");
            sb.AppendLine();


            #endregion

            int result = SQLService.ExecuteNonQuery(sb.ToString());
            if (result > 0)
            {

                jobject.Add("status", true);
                jobject.Add("message", "Saved Successfully");

            }
            else
            {
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Save Accounts.");
            }
            return Ok(jobject.ToString());
        }
        #endregion


        #region Update LeadMaster & Bank Details & Contact Masters
        [HttpPost]
        [Route("update/{ledgerCode}")]
        public async Task<IActionResult> Update(string ledgerCode, LeadMaster customer)
        {
            JObject jobject = new JObject();

            //upload image in aws
            string orgb64String = customer?.Ledger_ImageUrl?.ToString()?.Replace("data:image/jpeg;base64,", "");
            orgb64String = orgb64String.Replace("data:image/jpg;base64,", "");
            orgb64String = orgb64String.Replace("data:image/png;base64,", "");

            var accessKeyId = AWSFolderName.AccessKeyId;
            var secretAccessKey = AWSFolderName.SecretAccessKey;
            var bucketName = AWSFolderName.BucketName;

            // Specify the AWS region and S3 bucket name
            var region = RegionEndpoint.APSouth1; // Change this to your desired region

            // Create an S3 clientn
            var credentials = new Amazon.Runtime.BasicAWSCredentials(accessKeyId, secretAccessKey);
            var s3Client = new AmazonS3Client(credentials, region);

            var fileData = Convert.FromBase64String(orgb64String);
            // Specify a unique key for the object in S3 (e.g., filename)
            var folderName = "employee";
            Random random = new Random();
            // Generate a random integer
            int randomNumber = random.Next(100000, 1000000); // Random number between 100000 and 999999
            var keyName = $"{folderName}/{customer?.Ledger_Code}_{randomNumber}.png"; // Ensure the file has a .pdf extension

            // Upload the base 64 to S3
            await UploadBytesAsync(s3Client, bucketName, keyName, fileData);


            customer.Ledger_Code = ledgerCode;
            var LeadMasters = new LeadMaster
            {
                Customer_Type = customer?.Customer_Type?.ToString().ToUpper() ?? "",
                Primary_Contact = customer?.Primary_Contact?.ToString().ToUpper() ?? "",
                Ledger_Code = customer?.Ledger_Code?.ToString() ?? "",
                Ledger_Code_Integer = customer?.Ledger_Code_Integer,
                Ledger_Group_Code = customer?.Ledger_Group_Code?.ToString() ?? "",
                Ledger_Name = customer?.Ledger_Name?.ToString().ToUpper() ?? "",
                Ledger_Display_Name = customer?.Ledger_Display_Name?.ToString().ToUpper() ?? "",
                Email_Id = customer?.Email_Id?.ToString() ?? "",
                Mobile_No = customer?.Mobile_No?.ToString() ?? "",
                Landline_no = customer?.Landline_no?.ToString() ?? "",
                Website = customer?.Website?.ToString() ?? "",
                GSTIN_Treatment = customer?.GSTIN_Treatment?.ToString() ?? "",
                GSTIN_Number = customer?.GSTIN_Number?.ToString() ?? "",
                Business_Legal_Name = customer?.Business_Legal_Name?.ToString().ToUpper() ?? "",
                Business_Trade_Name = customer?.Business_Trade_Name?.ToString().ToUpper() ?? "",
                PAN_Number = customer?.PAN_Number?.ToString() ?? "",
                Place_Of_Supply = customer?.Place_Of_Supply?.ToString() ?? "",
                Place_Of_Supply_Code = customer?.Place_Of_Supply_Code?.ToString() ?? "",
                Tax_Preference = customer?.Tax_Preference?.ToString() ?? "",
                Currency = customer?.Currency?.ToString() ?? "",
                Opening_Balance = customer?.Opening_Balance ?? 0,
                Credit_Limit = customer?.Credit_Limit ?? 0,
                Payment_Terms = customer?.Payment_Terms?.ToString() ?? "",
                Enable_Portal = null,
                Billing_Address_Attention = customer?.Billing_Address_Attention?.ToString() ?? "",
                Billing_Address_Country = customer?.Billing_Address_Country?.ToString() ?? "",
                Billing_Address_Address_One = customer?.Billing_Address_Address_One?.ToString() ?? "",
                Billing_Address_Address_Two = customer?.Billing_Address_Address_Two?.ToString() ?? "",
                Billing_Address_Address_City = customer?.Billing_Address_Address_City?.ToString() ?? "",
                Billing_Address_Address_State = customer?.Billing_Address_Address_State?.ToString() ?? "",
                Billing_Address_Address_Zipcode = customer?.Billing_Address_Address_Zipcode?.ToString() ?? "",
                Billing_Address_Address_Phone = customer?.Billing_Address_Address_Phone?.ToString() ?? "",
                Billing_Address_Address_Fax = customer?.Billing_Address_Address_Fax?.ToString() ?? "",
                Shipping_Address_Attention = customer?.Shipping_Address_Attention?.ToString() ?? "",
                Shipping_Address_Country = customer?.Shipping_Address_Country?.ToString() ?? "",
                Shipping_Address_Address_One = customer?.Shipping_Address_Address_One?.ToString() ?? "",
                Shipping_Address_Address_Two = customer?.Shipping_Address_Address_Two?.ToString() ?? "",
                Shipping_Address_Address_City = customer?.Shipping_Address_Address_City?.ToString() ?? "",
                Shipping_Address_Address_State = customer?.Shipping_Address_Address_State?.ToString() ?? "",
                Shipping_Address_Address_Zipcode = customer?.Shipping_Address_Address_Zipcode?.ToString() ?? "",
                Shipping_Address_Address_Phone = customer?.Shipping_Address_Address_Phone?.ToString() ?? "",
                Shipping_Address_Address_Fax = customer?.Shipping_Address_Address_Fax?.ToString() ?? "",
                Ledger_Image = null,
                Ledger_ImageUrl = keyName ?? DBNull.Value.ToString(),
                Membership_Card = customer?.Membership_Card?.ToString() ?? "",
                Payment_Mode = customer?.Payment_Mode?.ToString() ?? "",
                Created_By = "",
                Created_On = "",
                Updated_By = customer.Created_By,
                Updated_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                Is_Active = customer?.Is_Active ?? "A",
                Remarks = customer?.Remarks ?? "",
                Branch_Code = customer?.Branch_Code ?? "",
                Company_Code = customer?.Company_Code ?? "",
                M_LEDGER_CONTACTPERSON_MASTER = null,
                M_LEDGER_BANK_MASTER = null,

                Due_Date = customer?.Due_Date ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                Opening_Voucher_No = customer?.Opening_Voucher_No ?? "",
            };
            var listIgnored = string.IsNullOrEmpty(customer?.Ledger_ImageUrl) ? new List<string> { "Enable_Portal", "Ledger_Image", "app_password", "app_customer_type", "app_email", "app_mobile", "Ledger_Code", "Ledger_Code_Integer", "Updated_By", "Updated_On", "M_LEDGER_BANK_MASTER", "M_LEDGER_CONTACTPERSON_MASTER", "Ledger_ImageUrl" }
           : new List<string> { "Enable_Portal", "Ledger_Image", "app_password", "app_customer_type", "app_email", "app_mobile", "Ledger_Code", "Ledger_Code_Integer", "Created_By", "Created_On", "M_LEDGER_BANK_MASTER", "M_LEDGER_CONTACTPERSON_MASTER" };
            //*** Important *** //
            var ignoredColumns = listIgnored;
            var UpdateQuery = SQLHelper.BuildUpdateQuery(LeadMasters, "M_LEDGER_MASTER", "Ledger_Code", ledgerCode, ignoredColumns);
            int result = SQLService.ExecuteNonQuery(UpdateQuery);
            if (result > 0)
            {

                await DeleteBankDetails(customer);
                await DeleteContactetails(customer);
                var bankDetails = await UpdateBankDetails(customer);
                var conatct = await UpdateContactDetails(customer);

                if (customer.Opening_Balance > 0)
                {
                    var account_entry = await save_account_entry(customer, "Update");
                }

                jobject.Add("status", true);
                jobject.Add("message", "Updated Successfully");
            }
            else
            {
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Updated!");
            }
            return Ok(jobject.ToString());
        }
        private async Task<SqlResponse> UpdateBankDetails(LeadMaster customer)
        {
            var res = 0;
            JObject jobject = new JObject();
            if (customer.M_LEDGER_BANK_MASTER.Count > 0)
            {
                foreach (var item in customer.M_LEDGER_BANK_MASTER)
                {
                    if (customer.M_LEDGER_BANK_MASTER.Count > 0)
                    {
                        Guid guid = Guid.NewGuid();
                        var BankDetails = new LEDGER_BANK_MASTER
                        {
                            U_Id = guid,
                            Ledger_Code = customer.Ledger_Code,
                            Acc_Holder_Name = item.Acc_Holder_Name,
                            Bank_AccNo = item.Bank_AccNo,
                            IFSC_Code = item.IFSC_Code,
                            Bank_Name = item.Bank_Name,
                            Bank_Branch_Name = item.Bank_Branch_Name,
                            Is_Active = "A",
                            Created_By = item.Acc_Holder_Name,
                            Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                            Updated_By = null,
                            Updated_On = null
                        };

                        //*** Important *** //
                        var ignoredColumns = new List<string> { "Updated_By", "Updated_On" };

                        var InsertQuery = SQLHelper.BuildInsertQuery(BankDetails, "M_LEDGER_BANK_MASTER", ignoredColumns);
                        res = SQLService.ExecuteNonQuery(InsertQuery);
                    }
                }
            }
            if (res > 0)
            {
                return new SqlResponse { message = "Saved Sucessfully", status = true, count = res };
            }
            else
            {
                return new SqlResponse { message = "Cannot Saved ", status = false, count = res };

            }
        }
        private async Task<SqlResponse> UpdateContactDetails(LeadMaster customer)
        {
            var res = 0;
            JObject jobject = new JObject();
            foreach (var item in customer.M_LEDGER_CONTACTPERSON_MASTER)
            {
                if (customer.M_LEDGER_CONTACTPERSON_MASTER.Count > 0)
                {
                    Guid guid = Guid.NewGuid();
                    var ContactDetails = new LEDGER_CONTACTPERSON_MASTER
                    {
                        U_Id = guid,
                        Ledger_Code = customer.Ledger_Code,
                        Contact_Person_Name = item.Contact_Person_Name,
                        Designation = item.Designation,
                        Contact_Phone = item.Contact_Phone,
                        Contact_Mobile = item.Contact_Mobile,
                        Is_Active = "A",
                        Created_By = customer.Ledger_Code,
                        Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                        Updated_By = null,
                        Updated_On = null
                    };

                    //*** Important *** //
                    var ignoredColumns = new List<string> { "Updated_By", "Updated_On" };

                    var InsertQuery = SQLHelper.BuildInsertQuery(ContactDetails, "M_LEDGER_CONTACTPERSON_MASTER", ignoredColumns);
                    res = SQLService.ExecuteNonQuery(InsertQuery);
                }
            }
            if (res > 0)
            {
                return new SqlResponse { message = "Saved Sucessfully", status = true, count = res };
            }
            else
            {
                return new SqlResponse { message = "Cannot Saved ", status = false, count = res };

            }
        }
        private async Task DeleteBankDetails(LeadMaster customer)
        {
            string query = "Delete from M_LEDGER_BANK_MASTER where Ledger_Code='" + customer.Ledger_Code + "'  ";
            SQLService.ExecuteNonQuery(query);
        }
        private async Task DeleteContactetails(LeadMaster customer)
        {
            string query = "Delete from M_LEDGER_CONTACTPERSON_MASTER where Ledger_Code='" + customer.Ledger_Code + "'  ";
            SQLService.ExecuteNonQuery(query);
        }
        #endregion Update LeadMaster & Bank Details & Contact Masters

        private async Task<LeadMaster> LoadLedgerMaxCode(LeadMaster customer)
        {

            DataTable dtCode = SQLService.GetDataTable("SELECT ISNULL(MAX(Ledger_Code_Integer),0) + 1 from M_LEDGER_MASTER");
            if (dtCode.Rows.Count > 0)
            {
                customer.Ledger_Code_Integer = dtCode.Rows[0][0].ToString();
                if (customer.Ledger_Code_Integer == "1")
                {
                    customer.Ledger_Code = "L000001";
                }
                else
                {
                    customer.Ledger_Code = "L" + customer.Ledger_Code_Integer.PadLeft(6, '0');
                }
            }
            return customer;
        }

        private static async Task UploadBytesAsync(IAmazonS3 s3Client, string bucketName, string keyName, byte[] fileData)
        {
            try
            {
                var fileTransferUtility = new TransferUtility(s3Client);

                // Upload the byte array to S3
                using (var stream = new MemoryStream(fileData))
                {
                    var uploadRequest = new TransferUtilityUploadRequest
                    {
                        InputStream = stream,
                        BucketName = bucketName,
                        Key = keyName,
                        CannedACL = S3CannedACL.PublicRead // Set ACL to public-read
                    };

                    await fileTransferUtility.UploadAsync(uploadRequest);
                }
            }
            catch (AmazonS3Exception ex)
            {
                Console.WriteLine($"Error uploading file to S3: {ex.Message}");
            }
        }

        //Upload LeadMaster Image
        private static async Task<string> UploadEmployeeImage(IAmazonS3 s3Client, string bucketName, string image, string id)
        {
            try
            {
                //upload image in aws
                string orgb64String = image.ToString().Replace("data:image/jpeg;base64,", "");
                orgb64String = orgb64String.Replace("data:image/jpg;base64,", "");
                orgb64String = orgb64String.Replace("data:image/png;base64,", "");


                // Specify the AWS region and S3 bucket name
                var region = RegionEndpoint.APSouth1; // Change this to your desired region


                var imageData = Convert.FromBase64String(orgb64String);

                // Specify a unique key for the object in S3 (e.g., filename)
                var folderName = "employee";
                Random random = new Random();
                // Generate a random integer
                int randomNumber = random.Next(100000, 1000000); // Random number between 100000 and 999999
                var keyName = $"{folderName}/" + id + randomNumber + ".jpg";


                var fileTransferUtility = new TransferUtility(s3Client);

                // Upload the byte array to S3
                using (var stream = new MemoryStream(imageData))
                {
                    var uploadRequest = new TransferUtilityUploadRequest
                    {
                        InputStream = stream,
                        BucketName = bucketName,
                        Key = keyName,
                        CannedACL = S3CannedACL.PublicRead // Set ACL to public-read
                    };

                    await fileTransferUtility.UploadAsync(uploadRequest);
                }
                return keyName;

            }
            catch (AmazonS3Exception ex)
            {
                Console.WriteLine($"Error uploading file to S3: {ex.Message}");
                return null; // or return string.Empty;
            }
        }

        [HttpGet]
        [Route("leadlist")]
        public IActionResult LeadMasterList()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_LeadMaster");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        [HttpGet]
        [Route("supplierlist")]
        public IActionResult SupplierList()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_SupplierMaster");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        [HttpGet]
        [Route("{ledgerCode}")]
        public IActionResult Get(string ledgerCode)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Fetch the data from SQL database
            // Fetch the data from SQL database
            DataTable ledegerTable = SQLService.GetDataTable("select * from M_LEDGER_MASTER  where Ledger_Code ='" + ledgerCode + "'");
            DataTable bankTable = SQLService.GetDataTable("select * from [M_LEDGER_BANK_MASTER]  where Ledger_Code ='" + ledgerCode + "'");
            DataTable contactTable = SQLService.GetDataTable("select * from [M_LEDGER_CONTACTPERSON_MASTER]  where Ledger_Code ='" + ledgerCode + "'");

            DataSet dataSet = new DataSet();
            // Assign custom names to each DataTable before adding them
            ledegerTable.TableName = "Ledger";
            bankTable.TableName = "BankDetails";
            contactTable.TableName = "ContactDetails";
            dataSet.Tables.Add(ledegerTable);
            dataSet.Tables.Add(contactTable);
            dataSet.Tables.Add(bankTable);

            // Form the API return object
            JObject jObject = UtilityService.DataSetToJObject(dataSet);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jObject;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }


        [HttpGet]
        [Route("delete/{ledgerCode}")]
        public IActionResult Delete(string ledgerCode)
        {
            // Define API response object
            JObject jobject = new JObject();
            // Fetch the data from SQL database
            string query = "UPDATE M_LEDGER_MASTER set Is_Active='D' where Ledger_Code='" + ledgerCode + "'";
            int result = SQLService.ExecuteNonQuery(query);

            // Form the API return object
            if (result > 0)
            {
                jobject.Add("status", true);
                jobject.Add("message", "Deleted Successfully");
            }
            else
            {
                // Add the return data in response object
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Delete!");
            }

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(jobject));
        }


    }
}
