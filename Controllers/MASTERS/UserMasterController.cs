using CommonModels;
using CommonServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using procurement_management_sys.Models;
using System.Data;
using WIN_BOT;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Authorize]
    [Route("api/user")]
    [ApiController]
    public class UserMasterController : Controller
    {
        [HttpPost]
        [Route("save")]
        public async Task<IActionResult> SaveUser(User user)
        {
            JObject jobject = new JObject();

            // check emp_id if alredy exist or not
            string checkUserNameQuery = "SELECT COUNT(*) FROM M_USER_MASTER WHERE UserName='" + user.UserName + "'";
            int UserNameCount = SQLService.ExecuteScalarQuery(checkUserNameQuery);

            // check emp_id if alredy exist or not
            string checkEmpIdQuery = "SELECT COUNT(*) FROM M_USER_MASTER WHERE Emp_Id='" + user.Emp_Id + "'";
            int EmpIdCount = SQLService.ExecuteScalarQuery(checkEmpIdQuery);
            if (EmpIdCount > 0)
            {
                jobject.Add("status", false);
                jobject.Add("message", "Employee Id Already Exist");
            }
            else if (UserNameCount > 0)
            {
                jobject.Add("status", false);
                jobject.Add("message", "UserName Already Exist");
            }
            else
            {
                user = await LoadUserMaxCode(user);
                var User = new User
                {
                    User_Code = user.User_Code,
                    User_Code_Int = user.User_Code_Int,
                    Emp_Id = user.Emp_Id,
                    Emp_Name = user.Emp_Name,
                    UserName = user.UserName,
                    Password = user.Password,
                    Role = user.Role,
                    Branch = user.Branch,
                    Is_Active = user?.Is_Active?.ToString() ?? "0",
                };

                //*** Important *** //
                var ignoredColumns = new List<string> { };
                var InsertQuery = SQLHelper.BuildInsertQuery(User, "M_USER_MASTER", ignoredColumns);
                int result = CommonServices.SQLService.ExecuteNonQuery(InsertQuery);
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
        [Route("update/{User_Code}")]
        public async Task<IActionResult> UpdateUser(string User_Code, User user)
        {
            JObject jobject = new JObject();
            //user.User_Code = await LoadUserMaxCode(user);
            user.User_Code = User_Code;
            var User = new User
            {
                User_Code = user.User_Code,
                User_Code_Int = user.User_Code_Int,
                Emp_Id = user.Emp_Id,
                Emp_Name = user.Emp_Name,
                UserName = user.UserName,
                Password = user.Password,
                Role = user.Role,
                Branch = user.Branch,
                Is_Active = user?.Is_Active?.ToString() ?? "0",
            };

            //*** Important *** //
            var ignoredColumns = new List<string> { "User_Code_Int", "User_Code" };
            var UpdateQuery = SQLHelper.BuildUpdateQuery(User, "M_USER_MASTER", "User_Code", user.User_Code, ignoredColumns);
            int result = CommonServices.SQLService.ExecuteNonQuery(UpdateQuery);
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

        private async Task<User> LoadUserMaxCode(User user)
        {
            DataTable dtCode = SQLService.GetDataTable("select isnull(max(User_Code_Int),0) + 1 from M_USER_MASTER");
            if (dtCode.Rows.Count > 0)
            {
                string code = dtCode.Rows[0][0].ToString();
                user.User_Code_Int = code;
                //Add Text to Make no like U00001
                code = "U" + code.ToString().PadLeft(5, '0');
                user.User_Code = code;
                return user;

            }
            else
            {
                user.User_Code = "U00001";
                return user;
            }
        }

        [HttpGet]
        [Route("list")]
        public IActionResult List()
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("get_User_Master");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        [HttpGet]
        [Route("{User_Code}")]
        public IActionResult Get(string User_Code)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Identify the tenant & form the SQL connection string
            string ConStr = SqlService.GetTenantDatabaseConnectionStirng(HttpContext);

            // Fetch the data from SQL database
            DataTable dataTable = SQLService.GetDataTable("SELECT * FROM M_USER_MASTER WHERE User_Code='" + User_Code + "'");

            // Form the API return object
            JObject jObject = UtilityService.DataTableToJObject(dataTable);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jObject;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        [HttpGet]
        [Route("delete/{User_Code}")]
        public IActionResult Delete(string User_Code)
        {
            // Define API response object
            JObject jobject = new JObject();
            // Fetch the data from SQL database
            string query = "update M_USER_MASTER set Is_Active='D' where User_Code='" + User_Code + "'";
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
