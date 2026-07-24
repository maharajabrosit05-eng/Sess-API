using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
using CommonModels;
using CommonServices;
using procurement_management_sys.Models;
using procurement_management_sys.Models.MASTERS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using WIN_BOT;

namespace procurement_management_sys.Controllers.Masters
{
    [Authorize]
    [Route("api/branch")]
    [ApiController]
    public class BranchMasterController : ControllerBase
    {

        //only a status
        [AllowAnonymous]
        [HttpGet]
        [Route("list")]
        public IActionResult List()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_BranchMaster");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        //only A a status
        [AllowAnonymous]
        [HttpGet]
        [Route("branchlistforownandothers")]
        public IActionResult branchlistforownandothers()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_BranchMaster_For_Own_And_Others");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }


        //only A a status
        [AllowAnonymous]
        [HttpGet]
        [Route("branchlistforfranchiseandothers")]
        public IActionResult branchlistforfranchiseandothers()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_BranchMaster_For_Franchise_And_Others");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        //get list for all status of active
        [AllowAnonymous]
        [HttpGet]
        [Route("listall")]
        public IActionResult Listall()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_BranchMaster_all");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("listFy")]
        public IActionResult listFy()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("SELECT * FROM M_FINANCIALYEAR_TAB ORDER BY FinancialYear_id DESC;");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }


        #region branch max code
        [HttpGet]
        [Route("maxcode")]
        public async Task<M_BRANCH_MASTER> loadBranchMaxCode(M_BRANCH_MASTER M_BRANCH_MASTER)
        {
            DataTable dtCode = SQLService.GetDataTable("select isnull(max(Branch_Code_Int),0)+1 from M_BRANCH_MASTER");
            if (dtCode.Rows.Count > 0)
            {
                string code = dtCode.Rows[0][0].ToString();
                M_BRANCH_MASTER.Branch_Code_Int = code;
                code = "B" + code.ToString().PadLeft(5, '0');
                M_BRANCH_MASTER.Branch_Code = code;
            }
            return M_BRANCH_MASTER;
        }
        #endregion

        #region save
        [HttpPost]
        [Route("save")]
        public async Task<IActionResult> SaveBranch(M_BRANCH_MASTER M_BRANCH_MASTER)
        {

            JObject jobject = new JObject();
            Guid guid = Guid.NewGuid();

            var keyName = "";
            if (M_BRANCH_MASTER?.Branch_Image_Url != "")
            {

                //upload image in aws
                string orgb64String = M_BRANCH_MASTER?.Branch_Image_Url?.ToString()?.Replace("data:image/jpeg;base64,", "");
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
                var folderName = "branch";
                Random random = new Random();
                // Generate a random integer
                int randomNumber = random.Next(100000, 1000000); // Random number between 100000 and 999999
                keyName = $"{folderName}/{M_BRANCH_MASTER.Branch_Code}_{randomNumber}.png"; // Ensure the file has a .pdf extension

                // Upload the base 64 to S3
                await UploadBytesAsync(s3Client, bucketName, keyName, fileData);
            }

            M_BRANCH_MASTER branch = await loadBranchMaxCode(M_BRANCH_MASTER);
            M_BRANCH_MASTER.Pre_Fix = M_BRANCH_MASTER.Pre_Fix?.Trim();
            M_BRANCH_MASTER.Branch_Code_Int = branch.Branch_Code_Int;
            M_BRANCH_MASTER.Branch_Code = branch.Branch_Code;
            var branchmaster = new M_BRANCH_MASTER
            {
                Branch_Master_Id = guid,
                Branch_Code_Int = M_BRANCH_MASTER.Branch_Code_Int,
                Branch_Code = M_BRANCH_MASTER.Branch_Code,
                Branch_Name = M_BRANCH_MASTER.Branch_Name?.ToUpper() ?? "",
                Branch_Image_Url = keyName,
                Trade_Name = M_BRANCH_MASTER.Trade_Name?.ToUpper() ?? "",
                Phone = M_BRANCH_MASTER.Phone,
                Mobile = M_BRANCH_MASTER.Mobile,
                Email = M_BRANCH_MASTER.Email,
                Website = M_BRANCH_MASTER.Website,
                Address_Line_1 = M_BRANCH_MASTER.Address_Line_1,
                Address_Line_2 = M_BRANCH_MASTER.Address_Line_2,
                City = M_BRANCH_MASTER.City,
                State = M_BRANCH_MASTER.State,
                Country = M_BRANCH_MASTER.Country,
                Pincode = M_BRANCH_MASTER.Pincode,
                GPS_Location = M_BRANCH_MASTER.GPS_Location,
                Business_Hours = M_BRANCH_MASTER.Business_Hours,
                GST_Type = M_BRANCH_MASTER.GST_Type,
                GST_Number = M_BRANCH_MASTER.GST_Number?.ToUpper() ?? "",
                PAN_Number = M_BRANCH_MASTER.PAN_Number?.ToUpper() ?? "",
                MSME_Number = M_BRANCH_MASTER.MSME_Number?.ToUpper() ?? "",
                Bank_Name = null,
                Bank_Branch = null,
                IFSC_Code = null,
                AC_Holder_Name = null,
                AC_Number = null,
                Head_Branch_Code = null,
                FSS_Name = M_BRANCH_MASTER.FSS_Name?.ToUpper() ?? "",
                FSS_Number = M_BRANCH_MASTER.FSS_Number?.ToUpper() ?? "",
                Branch_Image = null,
                Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                Created_By = M_BRANCH_MASTER.Created_By,
                Updated_By = null,
                Updated_On = null,
                Is_Deleted = "",
                Is_Active = M_BRANCH_MASTER.Is_Active,
                Pre_Fix = M_BRANCH_MASTER.Pre_Fix?.ToUpper() ?? "",
                Pbl_No = null,
                M_LEDGER_BANK_MASTER = M_BRANCH_MASTER.M_LEDGER_BANK_MASTER,
                Branch_Type = M_BRANCH_MASTER.Branch_Type?.ToUpper() ?? "",

                Ledger_Code = M_BRANCH_MASTER.Ledger_Code?.ToUpper() ?? "",
                Invoice_Type = M_BRANCH_MASTER.Invoice_Type?.ToUpper() ?? ""
            };
            var ignoredColumns = new List<string> { "Updated_On", "M_LEDGER_BANK_MASTER", "Updated_By", "Branch_Image", "Bank_Name", "Bank_Branch", "IFSC_Code", "AC_Holder_Name", "AC_Number", "Head_Branch_Code", "Pbl_No" };
            var InsertQuery = SQLHelper.BuildInsertQuery(branchmaster, "M_BRANCH_MASTER", ignoredColumns);
            int result = CommonServices.SQLService.ExecuteNonQuery(InsertQuery);
            if (result > 0)
            {
               var res = await SaveBankDetails(M_BRANCH_MASTER);
               
                if (res.count > 0)
                {
                    jobject.Add("status", true);
                    jobject.Add("message", "Saved Successfully");
                }
                else
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Cannot Updated!");
                }
            }
            else
            {
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Updated!");
            }
            return Ok(jobject.ToString());
        }
        #endregion

        private async Task<SqlResponse> SaveBankDetails(M_BRANCH_MASTER M_BRANCH_MASTER)
        {
            var res = 0;
            JObject jobject = new JObject();
            foreach (var item in M_BRANCH_MASTER.M_LEDGER_BANK_MASTER)
            {
                if (M_BRANCH_MASTER.M_LEDGER_BANK_MASTER.Count > 0)
                {
                    Guid guid = Guid.NewGuid();
                    var BankDetails = new M_LEDGER_BANK_MASTER
                    {
                        U_Id = guid,
                        Ledger_Code = M_BRANCH_MASTER.Branch_Code,
                        Acc_Holder_Name = item.Acc_Holder_Name?.ToUpper() ?? "",
                        Bank_AccNo = item.Bank_AccNo,
                        IFSC_Code = item.IFSC_Code,
                        Bank_Name = item.Bank_Name?.ToUpper() ?? "",
                        Bank_Branch_Name = item.Bank_Branch_Name?.ToUpper() ?? "",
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

        #region STATE LIST
        [HttpGet]
        [Route("statelist")]
        public async Task<IActionResult> list()
        {

            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("select row_number() over (order by statecode) Sno,* from M_STATE_MASTER order by statecode");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion

        #region Edit Branch List
        [HttpGet]
        [Route("{Branch_Code}")]
        public IActionResult Get(string Branch_Code)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Identify the tenant & form the SQL connection string
            string ConStr = SqlService.GetTenantDatabaseConnectionStirng(HttpContext);

            // Fetch the data from SQL database
            DataTable branchTable = SQLService.GetDataTable("select * from M_BRANCH_MASTER a left outer join M_State_Master b on a.state=b.Statecode   where branch_code ='" + Branch_Code + "'");
            DataTable bankTable = SQLService.GetDataTable("select * from [M_LEDGER_BANK_MASTER]  where Ledger_Code ='" + Branch_Code + "'");

            DataSet dataSet = new DataSet();
            // Assign custom names to each DataTable before adding them
            branchTable.TableName = "Branch";
            bankTable.TableName = "BankDetails";
            dataSet.Tables.Add(branchTable);
            dataSet.Tables.Add(bankTable);

            
            // Form the API return object
            JObject jObject = UtilityService.DataSetToJObject(dataSet);

            
            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jObject;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }
        #endregion

        #region Update Branch
        [HttpPost]
        [Route("update/{Branch_Code}")]
        public async Task<IActionResult> UpdateBranch(string Branch_Code, M_BRANCH_MASTER M_BRANCH_MASTER)
        {
            JObject jobject = new JObject();
            M_BRANCH_MASTER.Branch_Code = Branch_Code;
            Guid guid = Guid.NewGuid();

            var keyName = "";
            if (M_BRANCH_MASTER?.Branch_Image_Url != "")
            {
                //upload image in aws
                string orgb64String = M_BRANCH_MASTER?.Branch_Image_Url?.ToString()?.Replace("data:image/jpeg;base64,", "");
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
                var folderName = "branch";
                Random random = new Random();
                // Generate a random integer
                int randomNumber = random.Next(100000, 1000000); // Random number between 100000 and 999999
                keyName = $"{folderName}/{M_BRANCH_MASTER?.Branch_Code}_{randomNumber}.png"; // Ensure the file has a .pdf extension

                // Upload the base 64 to S3
                await UploadBytesAsync(s3Client, bucketName, keyName, fileData);
            }
            M_BRANCH_MASTER.Pre_Fix = M_BRANCH_MASTER.Pre_Fix?.Trim();
            var branchmaster = new M_BRANCH_MASTER
            {
                Branch_Master_Id = guid,
                Branch_Code_Int = "",
                Branch_Code = M_BRANCH_MASTER.Branch_Code,
                Branch_Name = M_BRANCH_MASTER.Branch_Name?.ToUpper() ?? "",
                Trade_Name = M_BRANCH_MASTER.Trade_Name?.ToUpper() ?? "",
                Phone = M_BRANCH_MASTER.Phone,
                Mobile = M_BRANCH_MASTER.Mobile,
                Email = M_BRANCH_MASTER.Email,
                Website = M_BRANCH_MASTER.Website,
                Address_Line_1 = M_BRANCH_MASTER.Address_Line_1,
                Address_Line_2 = M_BRANCH_MASTER.Address_Line_2,
                City = M_BRANCH_MASTER.City,
                State = M_BRANCH_MASTER.State,
                Country = M_BRANCH_MASTER.Country,
                Pincode = M_BRANCH_MASTER.Pincode,
                GPS_Location = M_BRANCH_MASTER.GPS_Location,
                Business_Hours = M_BRANCH_MASTER.Business_Hours,
                GST_Type = M_BRANCH_MASTER.GST_Type,
                GST_Number = M_BRANCH_MASTER.GST_Number?.ToUpper() ?? "",
                PAN_Number = M_BRANCH_MASTER.PAN_Number?.ToUpper() ?? "",
                MSME_Number = M_BRANCH_MASTER.MSME_Number?.ToUpper() ?? "",
                Bank_Name = null,
                Bank_Branch = null,
                IFSC_Code = null,
                AC_Holder_Name = null,
                AC_Number = null,
                Head_Branch_Code = null,
                FSS_Name = M_BRANCH_MASTER.FSS_Name?.ToUpper() ?? "",
                FSS_Number = M_BRANCH_MASTER.FSS_Number?.ToUpper() ?? "",
                Branch_Image = null,
                Branch_Image_Url= keyName,
                Created_On = null,
                Created_By = null,
                Updated_By = M_BRANCH_MASTER.Created_By,
                Updated_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                Is_Deleted = "",
                Is_Active = M_BRANCH_MASTER.Is_Active,
                Pre_Fix = M_BRANCH_MASTER.Pre_Fix ?? "",
                Pbl_No = null,
                M_LEDGER_BANK_MASTER = M_BRANCH_MASTER.M_LEDGER_BANK_MASTER,

                Branch_Type = M_BRANCH_MASTER.Branch_Type?.ToUpper() ?? "",
                Invoice_Type = M_BRANCH_MASTER.Invoice_Type?.ToUpper() ?? "",
                Ledger_Code = M_BRANCH_MASTER.Ledger_Code?.ToUpper() ?? "",

            };


            var listIgnored = string.IsNullOrEmpty(M_BRANCH_MASTER?.Branch_Image_Url) ? new List<string>  { "Branch_Code_Int", "Created_On","M_LEDGER_BANK_MASTER", "Created_By",
                "Branch_Image", "Bank_Name", "Bank_Branch", "IFSC_Code", "AC_Holder_Name", "AC_Number", "Head_Branch_Code", "Pbl_No","Branch_Image_Url" }

          : new List<string> { "Branch_Code_Int", "Created_On","M_LEDGER_BANK_MASTER", "Created_By",
                "Branch_Image", "Bank_Name", "Bank_Branch", "IFSC_Code", "AC_Holder_Name", "AC_Number", "Head_Branch_Code", "Pbl_No" };

            //*** Important *** //
            var ignoredColumns = listIgnored;
            var updatequery = SQLHelper.BuildUpdateQuery(branchmaster, "M_BRANCH_MASTER", "Branch_Code", Branch_Code, ignoredColumns);
            int result = SQLService.ExecuteNonQuery(updatequery);
            if (result > 0)
            {
                await DeleteBankDetails(M_BRANCH_MASTER);
                var res = await UpdateBankDetails(M_BRANCH_MASTER);

                if (res.count > 0)
                {
                    jobject.Add("status", true);
                    jobject.Add("message", "Updated Successfully");
                }
                else
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Cannot Updated!");
                }
            }
            else
            {
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Updated!");
            }
            return Ok(jobject.ToString());
        }
        #endregion

        private async Task<SqlResponse> UpdateBankDetails(M_BRANCH_MASTER M_BRANCH_MASTER)
        {
            var res = 0;
            foreach (var item in M_BRANCH_MASTER.M_LEDGER_BANK_MASTER)
            {
                if (M_BRANCH_MASTER.M_LEDGER_BANK_MASTER.Count > 0)
                {
                    Guid guid = Guid.NewGuid();
                    var BankDetails = new M_LEDGER_BANK_MASTER
                    {
                        U_Id = guid,
                        Ledger_Code = M_BRANCH_MASTER.Branch_Code,
                        Acc_Holder_Name = item.Acc_Holder_Name?.ToUpper() ?? "",
                        Bank_AccNo = item.Bank_AccNo,
                        IFSC_Code = item.IFSC_Code,
                        Bank_Name = item.Bank_Name?.ToUpper() ?? "",
                        Bank_Branch_Name = item.Bank_Branch_Name?.ToUpper() ?? "",
                        Is_Active = "A",
                        Created_By = item.Acc_Holder_Name?.ToUpper() ?? "",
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

        private async Task DeleteBankDetails(M_BRANCH_MASTER M_BRANCH_MASTER)
        {
            string query = "Delete from M_LEDGER_BANK_MASTER where Ledger_Code='" + M_BRANCH_MASTER.Branch_Code + "'  ";
            SQLService.ExecuteNonQuery(query);
        }

        #region Delete
        [HttpGet]
        [Route("Delete/{Branch_Code}")]
        public async Task<IActionResult> DeleteUom(string Branch_Code)
        {
            JObject jobject = new JObject();
            string query = "update M_BRANCH_MASTER set Is_Active='D' where Branch_Code='" + Branch_Code + "'";
            int result = SQLService.ExecuteNonQuery(query);
            if (result > 0)
            {
                jobject.Add("status", true);
                jobject.Add("message", "Deleted Successfully");
            }
            else
            {
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Deleted!");
            }
            return Ok(jobject.ToString());

        }
        #endregion
    }
}
