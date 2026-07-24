using Amazon.S3;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using procurement_management_sys.Models.MASTERS;
using procurement_management_sys.Models;
using WIN_BOT;
using CommonServices;
using Amazon;
using Amazon.S3.Transfer;
using System.Data;
using CommonModels;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Route("api/Dpomaster")]
    [ApiController]
    public class DPO_MasterController : Controller
    {
        #region Save DpoMaster
        [HttpPost]
        [Route("save")]
        public async Task<IActionResult> Save(M_DPO_MASTER customer)
        {
            JObject jobject = new JObject();
            // check emp_id if alredy exist or not
            //string checkEmpIdQuery = "SELECT COUNT(*) FROM M_DPO_MASTER WHERE Primary_Contact='" + customer.Primary_Contact + "'";
            //int EmpIdCount = SQLService.ExecuteScalarQuery(checkEmpIdQuery);
            //if (EmpIdCount > 0)
            //{
            //    jobject.Add("status", false);
            //    jobject.Add("message", "This Contact Number Is Already Exist");
            //}
            //else
            //{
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
                var folderName = "Dpo";
                Random random = new Random();
                // Generate a random integer
                int randomNumber = random.Next(100000, 1000000); // Random number between 100000 and 999999
                var keyName = $"{folderName}/{customer.Dpo_Code}_{randomNumber}.png"; // Ensure the file has a .pdf extension

                // Upload the base 64 to S3
                await UploadBytesAsync(s3Client, bucketName, keyName, fileData);

                customer = await LoadLedgerMaxCode(customer);
                var M_DPO_MASTER = new M_DPO_MASTER
                {
                    Dpo_Code = customer?.Dpo_Code?.ToString() ?? "",
                    Dpo_Code_Integer = customer?.Dpo_Code_Integer,
                    Dpo_Name = customer?.Dpo_Name?.ToString().ToUpper() ?? "",
                    Email_Id = customer?.Email_Id?.ToString() ?? "",
                    Mobile_No = customer?.Mobile_No?.ToString() ?? "",
               
                    Billing_Address_Attention = customer?.Billing_Address_Attention?.ToString() ?? "",
                    Billing_Address_Country = customer?.Billing_Address_Country?.ToString() ?? "",
                    Billing_Address_Address_One = customer?.Billing_Address_Address_One?.ToString() ?? "",
                    Billing_Address_Address_Two = customer?.Billing_Address_Address_Two?.ToString() ?? "",
                    Billing_Address_Address_City = customer?.Billing_Address_Address_City?.ToString() ?? "",
                    Billing_Address_Address_State = customer?.Billing_Address_Address_State?.ToString() ?? "",
                    Billing_Address_Address_Zipcode = customer?.Billing_Address_Address_Zipcode?.ToString() ?? "",
                    Billing_Address_Address_Phone = customer?.Billing_Address_Address_Phone?.ToString() ?? "",
                    Billing_Address_Address_Fax = customer?.Billing_Address_Address_Fax?.ToString() ?? "",
                  
                    Ledger_Image = null,
                    Ledger_ImageUrl = keyName ?? DBNull.Value.ToString(),
             
                    Created_By = customer?.Created_By?.ToString() ?? "",
                    Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                    Updated_By = null,
                    Updated_On = null,
                    Is_Active = customer?.Is_Active ?? "A",
                    Branch_Code = customer?.Branch_Code ?? "",
                    Company_Code = customer?.Company_Code ?? "",
                };
                //*** Important *** //
                var ignoredColumns = new List<string> { "Enable_Portal", "app_password", "app_customer_type", "app_email", "app_mobile", "Ledger_Image", "Updated_By", "Updated_On", "M_LEDGER_BANK_MASTER", "M_LEDGER_CONTACTPERSON_MASTER", };
                var InsertQuery = SQLHelper.BuildInsertQuery(M_DPO_MASTER, "M_DPO_MASTER", ignoredColumns);
                int result = SQLService.ExecuteNonQuery(InsertQuery);
                if (result > 0)
                {
                    jobject.Add("status", true);
                    jobject.Add("message", "Saved Successfully");
                }
                else
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Cannot Saved!");
                }
            //}
            return Ok(jobject.ToString());
        }

        private async Task<M_DPO_MASTER> LoadLedgerMaxCode(M_DPO_MASTER customer)
        {

            DataTable dtCode = SQLService.GetDataTable("SELECT ISNULL(MAX(Dpo_Code_Integer),0) + 1 from M_DPO_MASTER");
            if (dtCode.Rows.Count > 0)
            {
                customer.Dpo_Code_Integer = dtCode.Rows[0][0].ToString();
                if (customer.Dpo_Code_Integer == "1")
                {
                    customer.Dpo_Code = "D000001";
                }
                else
                {
                    customer.Dpo_Code = "D" + customer.Dpo_Code_Integer.PadLeft(6, '0');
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
        #endregion

        #region Update M_DPO_MASTER & Bank Details & Contact Masters
        [HttpPost]
        [Route("update/{ledgerCode}")]
        public async Task<IActionResult> Update(string ledgerCode, M_DPO_MASTER customer)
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
            var keyName = $"{folderName}/{customer?.Dpo_Code}_{randomNumber}.png"; // Ensure the file has a .pdf extension

            // Upload the base 64 to S3
            await UploadBytesAsync(s3Client, bucketName, keyName, fileData);


            customer.Dpo_Code = ledgerCode;
            var LeadMasters = new M_DPO_MASTER
            {
                Dpo_Code = customer?.Dpo_Code?.ToString() ?? "",
                Dpo_Code_Integer = customer?.Dpo_Code_Integer,
                Dpo_Name = customer?.Dpo_Name?.ToString().ToUpper() ?? "",
                Email_Id = customer?.Email_Id?.ToString() ?? "",
                Mobile_No = customer?.Mobile_No?.ToString() ?? "",
           
                Billing_Address_Attention = customer?.Billing_Address_Attention?.ToString() ?? "",
                Billing_Address_Country = customer?.Billing_Address_Country?.ToString() ?? "",
                Billing_Address_Address_One = customer?.Billing_Address_Address_One?.ToString() ?? "",
                Billing_Address_Address_Two = customer?.Billing_Address_Address_Two?.ToString() ?? "",
                Billing_Address_Address_City = customer?.Billing_Address_Address_City?.ToString() ?? "",
                Billing_Address_Address_State = customer?.Billing_Address_Address_State?.ToString() ?? "",
                Billing_Address_Address_Zipcode = customer?.Billing_Address_Address_Zipcode?.ToString() ?? "",
                Billing_Address_Address_Phone = customer?.Billing_Address_Address_Phone?.ToString() ?? "",
                Billing_Address_Address_Fax = customer?.Billing_Address_Address_Fax?.ToString() ?? "",
             
                Ledger_Image = null,
                Ledger_ImageUrl = keyName ?? DBNull.Value.ToString(),
                Created_By = "",
                Created_On = "",
                Updated_By = customer.Created_By,
                Updated_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                Is_Active = customer?.Is_Active ?? "A",
                Branch_Code = customer?.Branch_Code ?? "",
                Company_Code = customer?.Company_Code ?? "",

            };
            var listIgnored = string.IsNullOrEmpty(customer?.Ledger_ImageUrl) ? new List<string> { "Enable_Portal", "Ledger_Image", "app_password", "app_customer_type", "app_email", "app_mobile", "Dpo_Code", "Dpo_Code_Integer", "Updated_By", "Updated_On", "M_LEDGER_BANK_MASTER", "M_LEDGER_CONTACTPERSON_MASTER", "Ledger_ImageUrl" }
           : new List<string> { "Enable_Portal", "Ledger_Image", "app_password", "app_customer_type", "app_email", "app_mobile", "Dpo_Code", "Dpo_Code_Integer", "Created_By", "Created_On", "M_LEDGER_BANK_MASTER", "M_LEDGER_CONTACTPERSON_MASTER" };
            //*** Important *** //
            var ignoredColumns = listIgnored;
            var UpdateQuery = SQLHelper.BuildUpdateQuery(LeadMasters, "M_DPO_MASTER", "Dpo_Code", ledgerCode, ignoredColumns);
            int result = SQLService.ExecuteNonQuery(UpdateQuery);
            if (result > 0)
            {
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
        #endregion


        [HttpGet]
        [Route("leadlist")]
        public IActionResult LeadMasterList()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_DpoMaster");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        [HttpGet]
        [Route("{DpoCode}")]
        public IActionResult Get(string DpoCode)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Fetch the data from SQL database
            // Fetch the data from SQL database
            DataTable ledegerTable = SQLService.GetDataTable("select * from M_DPO_MASTER  where Dpo_Code ='" + DpoCode + "'");

            DataSet dataSet = new DataSet();
            // Assign custom names to each DataTable before adding them
            ledegerTable.TableName = "Ledger";
            dataSet.Tables.Add(ledegerTable);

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
            string query = "UPDATE M_DPO_MASTER set Is_Active='D' where Dpo_Code='" + ledgerCode + "'";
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

