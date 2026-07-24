using CommonModels;
using CommonServices;
using kovilpatti_web_api.Models.MASTERS;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using WIN_BOT;

namespace kovilpatti_web_api.Controllers.MASTERS
{
    [Authorize]
    [Route("api/vehicle")]
    [ApiController]
    public class VehicleMasterController : Controller
    {

        [HttpPost]
        [Route("SaveVehicle")]
        public async Task<IActionResult> SaveVehicle(M_VEHICLE_MASTER vehicle)
        {
            JObject jobject = new JObject();


            vehicle.vehicle_Name = vehicle.vehicle_Name?.Trim();

            // Check if the Group_Name or Short_Name is empty after trimming
            if (string.IsNullOrWhiteSpace(vehicle.vehicle_Name))
            {
                jobject.Add("status", false);
                jobject.Add("message", "Vehicle No cannot be empty or whitespace only.");
                return Ok(jobject.ToString());
            }

            // Check if Group_Name or Short_Name already exists
            string checkVehicleNameQuery = $"SELECT COUNT(*) FROM M_VEHICLE_MASTER WHERE vehicle_Name = '{vehicle.vehicle_Name}'";

            int VehicleNoCount = SQLService.ExecuteScalarQuery(checkVehicleNameQuery);

            // Prepare the message based on the existing records

            if (VehicleNoCount > 0)
            {
                jobject.Add("status", false);
                jobject.Add("message", "Vehicle No already exists.");
                return Ok(jobject.ToString());
            }


            // Assign Group_Code and prepare the group entity
            vehicle = await loadVehicleMaxCode(vehicle);
            var M_VEHICLE_MASTER = new M_VEHICLE_MASTER
            {
                vehicle_Code = vehicle.vehicle_Code,
                vehicle_Name = vehicle.vehicle_Name.ToUpper(),
                Created_By = vehicle.Created_By,
                Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                Updated_By = null,
                Updated_On = null,
                Company_Code = vehicle.Company_Code,
                Branch_Code = vehicle.Branch_Code,
                Is_Active = vehicle?.Is_Active?.ToString() ?? "0",


            };

            var ignoredColumns = new List<string> { "Updated_By", "Updated_On" };
            var InsertQuery = SQLHelper.BuildInsertQuery(M_VEHICLE_MASTER, "M_VEHICLE_MASTER", ignoredColumns);
            int result = SQLService.ExecuteNonQuery(InsertQuery);

            if (result > 0)
            {

                jobject.Add("status", true);
                jobject.Add("message", "Saved Successfully");
            }
            else
            {
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Save!");
            }

            return Ok(jobject.ToString());
        }

        [HttpPost]
        [Route("UpdateVehicle/{vehicle_Code}")]
        public async Task<IActionResult> UpdateGroup(string vehicle_Code, M_VEHICLE_MASTER vehicle)
        {
            JObject jobject = new JObject();

            vehicle.vehicle_Name = vehicle.vehicle_Name?.Trim();

            // Check if the Group_Name or Short_Name is empty after trimming
            if (string.IsNullOrWhiteSpace(vehicle.vehicle_Name))
            {
                jobject.Add("status", false);
                jobject.Add("message", "Vehicle No cannot be empty or whitespace only.");
                return Ok(jobject.ToString());
            }

            // Check if Group_Name or Short_Name already exists
            string checkVehicleNoQuery = $"SELECT COUNT(*) FROM M_VEHICLE_MASTER WHERE vehicle_Name = '{vehicle.vehicle_Name}' AND vehicle_Code != '{vehicle_Code}'";

            int VehicleNoCount = SQLService.ExecuteScalarQuery(checkVehicleNoQuery);

            // Prepare the message based on the existing records

            if (VehicleNoCount > 0)
            {
                jobject.Add("status", false);
                jobject.Add("message", "Vehicle No already exists.");
                return Ok(jobject.ToString());
            }

            // Assign Group_Code and prepare the group entity for update
            vehicle.vehicle_Code = vehicle_Code;
            var M_VEHICLE_MASTER = new M_VEHICLE_MASTER
            {
                vehicle_Code = vehicle.vehicle_Code,
                vehicle_Name = vehicle.vehicle_Name.ToUpper(),
                Created_By = null,
                Created_On = null,
                Updated_By = vehicle.Created_By,
                Updated_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                Company_Code = vehicle.Company_Code,
                Branch_Code = vehicle.Branch_Code,
                Is_Active = vehicle?.Is_Active?.ToString() ?? "0",
            };

            //Ignoring certain columns during the update
            var ignoredColumns = new List<string> { "Created_By", "Created_On", "Company_Code", "Branch_Code" };
            var UpdateQuery = SQLHelper.BuildUpdateQuery(M_VEHICLE_MASTER, "M_VEHICLE_MASTER", "vehicle_Code", vehicle.vehicle_Code, ignoredColumns);
            int result = SQLService.ExecuteNonQuery(UpdateQuery);

            if (result > 0)
            {
                jobject.Add("status", true);
                jobject.Add("message", "Updated Successfully");
            }
            else
            {
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Update!");
            }

            return Ok(jobject.ToString());
        }

        [HttpGet]
        [Route("Vehiclelist")]
        public IActionResult Vehiclelist()
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_Vehicle_Master");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }

        [HttpGet]
        [Route("DeleteVehicle/{vehicle_code}")]
        public async Task<IActionResult> DeleteVehicle(string vehicle_code)
        {
            JObject jobject = new JObject();

            DataTable dt = SQLService.GetDataTable("Select Group_Code from M_PRODUCT_MASTER where Group_Code='" + vehicle_code + "' ");
            if (dt.Rows.Count > 0)
            {
                jobject.Add("status", false);
                jobject.Add("message", "This Vehicle is used in the Product!");
            }
            else
            {
                string query = "update M_VEHICLE_MASTER set Is_Active='D' where vehicle_code ='" + vehicle_code + "'";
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
            }
            return Ok(jobject.ToString());

        }


        [HttpGet]
        [Route("{vehicle_Code}")]
        public IActionResult Get(string vehicle_Code)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Identify the tenant & form the SQL connection string
            string ConStr = SqlService.GetTenantDatabaseConnectionStirng(HttpContext);

            // Fetch the data from SQL database
            DataTable dataTable = SQLService.GetDataTable("SELECT * FROM M_VEHICLE_MASTER WHERE vehicle_Code='" + vehicle_Code + "'");

            // Form the API return object
            JObject jObject = UtilityService.DataTableToJObject(dataTable);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jObject;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        private async Task<M_VEHICLE_MASTER> loadVehicleMaxCode(M_VEHICLE_MASTER M_VEHICLE_MASTER)
        {
            // Fetch the maximum Kitchan_Code from the database
            DataTable dtCode = SQLService.GetDataTable("select max(vehicle_Code) from M_VEHICLE_MASTER");

            string code = "V00001"; // Default code if no data exists in the table

            if (dtCode.Rows.Count > 0 && dtCode.Rows[0][0] != DBNull.Value)
            {
                // Extract the max code and calculate the next code
                string maxCode = dtCode.Rows[0][0].ToString();
                maxCode = maxCode.Substring(1); // Remove the "K" prefix
                int nextCode = int.Parse(maxCode) + 1;
                code = "V" + nextCode.ToString().PadLeft(5, '0'); // Generate the new code
            }

            M_VEHICLE_MASTER.vehicle_Code = code; // Assign the generated code
            return M_VEHICLE_MASTER;
        }


    }
}
