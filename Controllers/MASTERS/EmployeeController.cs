using AppSettings;
using CommonModels;
using CommonServices;
using procurement_management_sys.Models;
using procurement_management_sys.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;
using System.Data;
using WIN_BOT;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
using Microsoft.AspNetCore.Http.HttpResults;
using static Org.BouncyCastle.Math.EC.ECCurve;
using System.Data.SqlClient;
using procurement_management_sys.Models.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;
using procurement_management_sys.Models.MASTERS;
namespace procurement_management_sys.Controllers.Masters
{
    [Authorize]
    [Route("api/employees")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        private readonly IConfiguration _iconfig;
        public EmployeeController(IConfiguration iconfig)
        {
            _iconfig = iconfig;
        }

        #region Login ---------------------------------------------------------------
        //  For General Login Auth Token Key : 1 Hour
        [AllowAnonymous]
        [HttpPost]
        [SuppressModelStateInvalidFilter]
        [Route("login")]
        public IActionResult Login([FromBody] Login login)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Data Validataion
            if (!ModelState.IsValid)
            {
                apiResponse.status = false;
                apiResponse.status_code = "400";
                //apiResponse.data = ModelState.ToDictionary(kvp => kvp.Key, kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray());
                foreach (KeyValuePair<string, string[]> keyValuePairs in ModelState.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()))
                {
                    if (keyValuePairs.Value.Length > 0)
                    {
                        //apiResponse.data += "[" + keyValuePairs.Key + ":" + keyValuePairs.Value[0]?.ToString() + "]<br/>";
                        apiResponse.data += "[" + keyValuePairs.Value[0]?.ToString() + "]<br/>";
                    }
                }
                apiResponse.message = "Parameter Missing.";
                apiResponse.error.code = "1001";
                apiResponse.error.code = "Invalid Parameter.";

                // Return Action Result
                return Ok(UtilityService.ModelToJsonString(apiResponse));
                //return BadRequest(UtilityService.ModelToJsonString(apiResponse));
            }

            JObject dataJObject = new JObject();

            DataTable dataTable = EmployeeService.Login(login);

            if (dataTable.Rows.Count > 0)
            {
                string responseMessage = "";
                if (UtilityService.CheckInsertUpdateDeleteResponse(dataTable, out responseMessage))
                {
                    JwtModel jwtModel = new JwtModel();
                    //  jwtModel.Database_Server = dataTable.Rows[0]["Database_Server"]?.ToString();
                    // jwtModel.Database_Name = dataTable.Rows[0]["Database_Name"]?.ToString();
                    jwtModel.Software_Rights_Group = dataTable.Rows[0]["Role"]?.ToString();
                    jwtModel.Employee_Code = dataTable.Rows[0]["Employee_Code"]?.ToString();
                    jwtModel.Employee_Name = dataTable.Rows[0]["Employee_Name"]?.ToString();

                    //jwtModel.Organization_Code = dataTable.Rows[0]["Organization_Code"]?.ToString();
                    //jwtModel.Organization_Name = dataTable.Rows[0]["Organization_Name"]?.ToString();
                    //jwtModel.Company_Img_Url = dataTable.Rows[0]["Company_Img_Url"]?.ToString();

                    //jwtModel.Organization_Address1 = dataTable.Rows[0]["Organization_Address1"]?.ToString();
                    //jwtModel.Organization_Address2 = dataTable.Rows[0]["Organization_Address2"]?.ToString();
                    //jwtModel.Organization_City = dataTable.Rows[0]["Organization_City"]?.ToString();
                    //jwtModel.Organization_State = dataTable.Rows[0]["Organization_State"]?.ToString();
                    //jwtModel.Organization_Country = dataTable.Rows[0]["Organization_Country"]?.ToString();

                    //jwtModel.Organization_Pincode = dataTable.Rows[0]["Organization_Pincode"]?.ToString();
                    //jwtModel.Organization_Gst_No = dataTable.Rows[0]["Organization_Gst_No"]?.ToString();
                    //jwtModel.Organization_FSS_No = dataTable.Rows[0]["Organization_FSS_No"]?.ToString();

                    //jwtModel.Branch_Code = dataTable.Rows[0]["Branch_Code"]?.ToString();
                    //jwtModel.Branch_Name = dataTable.Rows[0]["Branch_Name"]?.ToString();
                    //jwtModel.Employee_Code = dataTable.Rows[0]["Employee_Code"]?.ToString();
                    //jwtModel.Employee_Name = dataTable.Rows[0]["Employee_Name"]?.ToString();


                    // jwtModel.User_Name = dataTable.Rows[0]["User_Name"]?.ToString();
                    //jwtModel.Software_Rights_Group = dataTable.Rows[0]["Software_Rights_Group"]?.ToString();
                    jwtModel.Login_Type = "Web";

                    dataJObject = UtilityService.DataTableToJObject(dataTable);

                    // Generate JWT
                    string AuthToken = JwtService.GenerateJSONWebToken(jwtModel);
                    dataJObject.Add("AuthToken", AuthToken);

                    // Add the return data in response object
                    apiResponse.status = true;
                    apiResponse.message = responseMessage;
                }
                else
                {
                    // Add the return data in response object
                    apiResponse.status = false;
                    apiResponse.message = "Login Failed.";
                    apiResponse.error.code = "1003";
                    apiResponse.error.message = responseMessage;
                }
            }
            else
            {
                // Add the return data in response object
                apiResponse.status = false;
                apiResponse.message = "Login Failed.";
                apiResponse.error.code = "1002";
                apiResponse.error.message = "Invalid Login Credentials.";
            }

            // Add app version, so that android app will check for update.
            dataJObject.Add("ApiVersion", AppSetting.ApiVersion);

            // Form the API return object
            apiResponse.data = dataJObject;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));
        }

        #endregion Login ---------------------------------------------------------------
        [AllowAnonymous]
        [HttpPost]
        [Route("SaveEmployee")]
        public async Task<IActionResult> SaveEmployee(M_LOGIN_MASTER employee)
        {
            try
            {
                JObject jobject = new JObject();

                // Trim fields
                employee.Emp_Name = employee.Emp_Name?.Trim();
                employee.Username = employee.Username?.Trim();
                employee.Password = employee.Password?.Trim();
                employee.Role = employee.Role?.Trim();

                // Validate required fields
                if (string.IsNullOrWhiteSpace(employee.Emp_Name))
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Employee Name cannot be empty.");
                    return Ok(jobject.ToString());
                }

                if (string.IsNullOrWhiteSpace(employee.Username))
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Username cannot be empty.");
                    return Ok(jobject.ToString());
                }

                if (string.IsNullOrWhiteSpace(employee.Password))
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Password cannot be empty.");
                    return Ok(jobject.ToString());
                }

                // Check if Username already exists
                string checkUsernameQuery = $@"
                    SELECT COUNT(*) FROM M_LOGIN_MASTER 
                    WHERE Username = '{employee.Username}'";
                int usernameCount = SQLService.ExecuteScalarQuery(checkUsernameQuery);

                if (usernameCount > 0)
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Username already exists.");
                    return Ok(jobject.ToString());
                }

                employee = await loadEmployeeMaxCode(employee);

                var M_LOGIN_MASTER = new M_LOGIN_MASTER
                {
                    Emp_Code = employee.Emp_Code,
                    Emp_Code_Int = employee.Emp_Code_Int,
                    Emp_Name = employee.Emp_Name?.ToUpper() ?? "",
                    Username = employee.Username,
                    Password = employee.Password,
                    Role = employee.Role?.ToUpper() ?? "EMPLOYEE",
                    Created_By = employee.Created_By,
                    Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                    Updated_By = null,
                    Updated_On = null,
                    Is_Active = employee?.Is_Active?.ToString() ?? "A"
                };

                var ignoredColumns = new List<string> { "Updated_By", "Updated_On" };
                var InsertQuery = SQLHelper.BuildInsertQuery(M_LOGIN_MASTER, "M_LOGIN_MASTER", ignoredColumns);
                int result = SQLService.ExecuteNonQuery(InsertQuery);

                if (result > 0)
                {
                    jobject.Add("status", true);
                    jobject.Add("message", "Employee Created Successfully");
                }
                else
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Cannot Create Employee!");
                }
                return Ok(jobject.ToString());
            }
            catch (Exception ex)
            {
                JObject jobject = new JObject();
                jobject.Add("status", false);
                jobject.Add("message", ex.ToString());
                return Ok(jobject.ToString());
            }
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("UpdateEmployee/{Employee_Code}")]
        public async Task<IActionResult> UpdateEmployee(string Employee_Code, M_LOGIN_MASTER employee)
        {
            try
            {
                JObject jobject = new JObject();

                // Trim fields
                employee.Emp_Name = employee.Emp_Name?.Trim();
                employee.Username = employee.Username?.Trim();
                employee.Role = employee.Role?.Trim();

                // Validate required fields
                if (string.IsNullOrWhiteSpace(employee.Emp_Name))
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Employee Name cannot be empty.");
                    return Ok(jobject.ToString());
                }

                if (string.IsNullOrWhiteSpace(employee.Username))
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Username cannot be empty.");
                    return Ok(jobject.ToString());
                }

                // Check if Username already exists for another employee
                string checkUsernameQuery = $@"
                    SELECT COUNT(*) FROM M_LOGIN_MASTER 
                    WHERE Username = '{employee.Username}' 
                    AND Emp_Code != '{Employee_Code}'";
                int usernameCount = SQLService.ExecuteScalarQuery(checkUsernameQuery);

                if (usernameCount > 0)
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Username already exists.");
                    return Ok(jobject.ToString());
                }

                employee.Emp_Code = Employee_Code;
                var M_LOGIN_MASTER = new M_LOGIN_MASTER
                {
                    Emp_Code = employee.Emp_Code,
                    Emp_Code_Int = 0,
                    Emp_Name = employee.Emp_Name?.ToUpper() ?? "",
                    Username = employee.Username,
                    Password = employee.Password, // Only update if provided
                    Role = employee.Role?.ToUpper() ?? "USER",
                    Created_By = null,
                    Created_On = null,
                    Updated_By = employee.Updated_By,
                    Updated_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                    Is_Active = employee?.Is_Active?.ToString() ?? "A"
                };

                var ignoredColumns = new List<string> { "Emp_Code_Int", "Created_By", "Created_On" };

                // If password is empty, ignore it during update
                if (string.IsNullOrWhiteSpace(employee.Password))
                {
                    ignoredColumns.Add("Password");
                }

                // Build update query
                var UpdateQuery = SQLHelper.BuildUpdateQuery(M_LOGIN_MASTER, "M_LOGIN_MASTER", "Emp_Code", employee.Emp_Code, ignoredColumns);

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
            catch (Exception ex)
            {
                JObject jobject = new JObject();
                jobject.Add("status", false);
                jobject.Add("message", "Employee Name Already Exist");
                return Ok(jobject.ToString());
            }
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("DeleteEmployee/{Employee_Code}")]
        public async Task<IActionResult> DeleteEmployee(string Employee_Code)
        {
            JObject jobject = new JObject();

            string query = "UPDATE M_LOGIN_MASTER SET Is_Active='D' WHERE Emp_Code='" + Employee_Code + "'";
            int result = SQLService.ExecuteNonQuery(query);

            if (result > 0)
            {
                jobject.Add("status", true);
                jobject.Add("message", "Deleted Successfully");
            }
            else
            {
                jobject.Add("status", false);
                jobject.Add("message", "Cannot Delete!");
            }

            return Ok(jobject.ToString());
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Employeelist")]
        public IActionResult Employeelist()
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("SELECT row_number() over (order by Emp_Code) Sno, Emp_Code, Emp_Code_Int, Emp_Name, Username, Password, Role, Is_Active, Created_By, Created_On FROM M_LOGIN_MASTER ORDER BY Emp_Code desc");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return new JsonResult(apiResponse);
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("{Employee_Code}")]
        public IActionResult Get(string Employee_Code)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Fetch the data from SQL database (exclude password)
            DataTable dataTable = SQLService.GetDataTable("SELECT Emp_Code, Emp_Code_Int, Emp_Name, Username, Password, Role, Is_Active, Created_By, Created_On, Updated_By, Updated_On FROM M_LOGIN_MASTER WHERE Emp_Code='" + Employee_Code + "'");

            // Form the API return object
            JObject jObject = UtilityService.DataTableToJObject(dataTable);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jObject;

            // Return Action Result
            return new JsonResult(apiResponse);
        }

        #region Load Functions
        private async Task<M_LOGIN_MASTER> loadEmployeeMaxCode(M_LOGIN_MASTER M_LOGIN_MASTER)
        {
            DataTable dtCode = SQLService.GetDataTable("SELECT isnull(max(Emp_Code_Int),0) + 1 FROM M_LOGIN_MASTER");
            if (dtCode.Rows.Count > 0)
            {
                int nextCode = Convert.ToInt32(dtCode.Rows[0][0]);

                // Assign integer code properly
                M_LOGIN_MASTER.Emp_Code_Int = nextCode;

                // Generate employee code example: E00001
                M_LOGIN_MASTER.Emp_Code = "E" + nextCode.ToString().PadLeft(5, '0');
            }

            return M_LOGIN_MASTER;
        }

        #endregion


        [AllowAnonymous]
        [HttpGet]
        [Route("FySave")]
        public async Task<ActionResult<M_FINANCIALYEAR_TAB>> Year()
        {
            string fcode = "";
            string fycode = "";
            string shyear = "";
            string financialyear = "";
            string month = System.DateTime.Now.ToString("MM");
            string date = System.DateTime.Now.ToString("dd");

            if (int.Parse(month) == 4)
            {
                DataTable dtFy = SQLService.GetDataTable("select isnull(max(FinancialYear_code),0) from M_FINANCIALYEAR_TAB ");
                if (dtFy.Rows.Count > 0)
                {
                    fcode = dtFy.Rows[0][0].ToString();
                }

                var inc_no = int.Parse(fcode) + 1;
                var padZero = inc_no.ToString().PadLeft(3, '0');
                fycode = padZero;

                int shortyear = int.Parse(System.DateTime.Now.ToString("yy"));
                int nextyear = shortyear + 1;
                string val = shortyear + "-" + nextyear.ToString();
                shyear = val;

                int finyear = int.Parse(System.DateTime.Now.ToString("yyyy"));
                int finnextyear = finyear + 1;
                string finval = finyear + "-" + finnextyear.ToString();
                financialyear = finval;

                DataTable chk = SQLService.GetDataTable($"select * from M_FINANCIALYEAR_TAB where FinancialYear='{financialyear}'");
                if (chk.Rows.Count == 0)
                {
                    string update_query = "update M_FINANCIALYEAR_TAB Set Is_Active='D'";
                    SQLService.ExecuteNonQuery(update_query);     
                    
                    Guid id = Guid.NewGuid();
                    string insert_query = "Insert Into M_FINANCIALYEAR_TAB(FinancialYear,FinancialYear_code, shortFinancialYear,Is_Active)values('" + financialyear + "','" + fycode + "','" + shyear + "','A') ";
                    SQLService.ExecuteNonQuery(insert_query);                    
                }

            }
            // Add your return statement here if necessary
            return null;
        }

        //public static DataTable getData(string Query, SqlConnection con)
        //{
        //    SqlDataAdapter da = new SqlDataAdapter(Query, con);
        //    DataTable dt = new DataTable();
        //    da.Fill(dt);
        //    return dt;
        //}

        [AllowAnonymous]
        [HttpGet]
        [Route("GetFinancialYear")]
        public IActionResult GetFinancialYear()
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("select * from M_FINANCIALYEAR_TAB where Is_Active='A'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode); ;

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }

    }
}
