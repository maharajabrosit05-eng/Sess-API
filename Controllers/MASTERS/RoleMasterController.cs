using CommonModels;
using CommonServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;
using WIN_BOT;
using procurement_management_sys.Models;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Authorize]
    [Route("api/role")]
    [ApiController]
    public class RoleMasterController : ControllerBase
    {
        [HttpPost]
        [Route("save")]
        public async Task<IActionResult> Save(RoleMaster role)
        {
            JObject jobject = new JObject();
            string checkQuery = "SELECT COUNT(*) FROM M_ROLE_MASTER WHERE Role='" + role.Role + "'";
            int count = SQLService.ExecuteScalarQuery(checkQuery);
            if (count > 0)
            {
                jobject.Add("status", false);
                jobject.Add("message", "" + role.Role + " Role Already Exist");
            }
            else
            {
                role.Role_Code = await LoadMaxCode(role);
                var Role = new RoleMaster
                {
                    Role_Code = role.Role_Code,
                    Role = role.Role?.ToUpper(),
                    Created_By = role?.Created_By ?? "",
                    Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                    Updated_By = role.Updated_By ?? "",
                    Updated_On = role.Updated_On ?? "",
                    Company_Code = role.Company_Code,
                    Branch_Code = role.Branch_Code,
                    Is_Active = role?.Is_Active?.ToString() ?? "0",
                };

                //*** Important *** //
                var ignoredColumns = new List<string> { "Updated_By", "Updated_On" };
                var InsertQuery = SQLHelper.BuildInsertQuery(Role, "M_ROLE_MASTER", ignoredColumns);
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
            }
            return Ok(jobject.ToString());
        }

        [HttpPost]
        [Route("update/{Role_Code}")]
        public async Task<IActionResult> Update(string Role_Code, RoleMaster role)
        {
            JObject jobject = new JObject();
            role.Role_Code = Role_Code;
            // user.User_Code = await LoadUserMaxCode(user);
            var Role = new RoleMaster
            {
                Role_Code = role.Role_Code,
                Role = role.Role?.ToUpper(),
                Created_By = "",
                Created_On = "",
                Updated_By = role.Updated_By,
                Updated_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                Company_Code = role.Company_Code,
                Branch_Code = role.Branch_Code,
                Is_Active = role?.Is_Active?.ToString() ?? "0",
            };

            //*** Important *** //
            var ignoredColumns = new List<string> { };
            var UpdateQuery = SQLHelper.BuildUpdateQuery(Role, "M_ROLE_MASTER", "Role_Code", role.Role_Code, ignoredColumns);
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

        private async Task<string> LoadMaxCode(RoleMaster role)
        {
            DataTable dtCode = SQLService.GetDataTable("select isnull(max(Role_Code),0) + 1 from M_ROLE_MASTER");
            if (dtCode.Rows.Count > 0)
            {
                return role.Role_Code = dtCode.Rows[0][0].ToString();
            }
            else
            {
                return role.Role_Code;
            }
        }

        [HttpGet]
        [Route("list")]
        public IActionResult List()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_Role_Master");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        [HttpGet]
        [Route("{Role_Code}")]
        public IActionResult Get(string Role_Code)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Identify the tenant & form the SQL connection string
            string ConStr = SqlService.GetTenantDatabaseConnectionStirng(HttpContext);

            // Fetch the data from SQL database
            DataTable dataTable = SQLService.GetDataTable("SELECT * FROM M_Role_Master WHERE Role_Code='" + Role_Code + "'");

            // Form the API return object
            JObject jObject = UtilityService.DataTableToJObject(dataTable);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jObject;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        [HttpGet]
        [Route("delete/{Role_Code}")]
        public IActionResult Delete(string Role_Code)
        {
            // Define API response object
            JObject jobject = new JObject();
            // Fetch the data from SQL database
            string query = "update M_ROLE_MASTER set Is_Active='D' where Role_Code='" + Role_Code + "'";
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
