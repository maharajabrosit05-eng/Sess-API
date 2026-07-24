using CommonModels;
using CommonServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using procurement_management_sys.Models.MASTERS;
using System.Data;
using WIN_BOT;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Route("api/category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        [HttpPost]
        [Route("SaveCategory")]
        public async Task<IActionResult> SaveCategory(M_CATEGORY_MASTER category)
        {
            try
            {
                JObject jobject = new JObject();

                // Trim Category_Name to remove leading and trailing white spaces
                category.Category_Name = category.Category_Name?.Trim();

                // Check if the Category_Name is empty after trimming
                if (string.IsNullOrWhiteSpace(category.Category_Name))
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Category Name cannot be empty or whitespace only.");
                    return Ok(jobject.ToString());
                }

                // Check if Category_Name already exists
                string checkCategoryNameQuery = $@"
                    SELECT COUNT(*) FROM M_CATEGORY_MASTER 
                    WHERE Category_Name = '{category.Category_Name}'";
                int categoryNameCount = SQLService.ExecuteScalarQuery(checkCategoryNameQuery);

                if (categoryNameCount > 0)
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Category Name already exists.");
                    return Ok(jobject.ToString());
                }

                category = await loadCategoryMaxCode(category);

                var M_CATEGORY_MASTER = new M_CATEGORY_MASTER
                {
                    Category_Code = category.Category_Code,
                    Category_Code_Int = category.Category_Code_Int,
                    Category_Name = category.Category_Name?.ToUpper() ?? "",
                    Created_By = category.Created_By,
                    Created_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                    Updated_By = null,
                    Updated_On = null,
                    Is_Active = category?.Is_Active?.ToString() ?? "A"
                };

                var ignoredColumns = new List<string> { "Updated_By", "Updated_On" };
                var InsertQuery = SQLHelper.BuildInsertQuery(M_CATEGORY_MASTER, "M_CATEGORY_MASTER", ignoredColumns);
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
            catch (Exception ex)
            {
                JObject jobject = new JObject();
                jobject.Add("status", false);
                jobject.Add("message", ex.ToString());
                return Ok(jobject.ToString());
            }
        }

        [HttpPost]
        [Route("UpdateCategory/{Category_Code}")]
        public async Task<IActionResult> UpdateCategory(string Category_Code, M_CATEGORY_MASTER category)
        {
            try
            {
                JObject jobject = new JObject();

                // Trim Category_Name
                category.Category_Name = category.Category_Name?.Trim();

                // Check if the Category_Name is empty after trimming
                if (string.IsNullOrWhiteSpace(category.Category_Name))
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Category Name cannot be empty or whitespace only.");
                    return Ok(jobject.ToString());
                }

                // Check if Category_Name already exists for another Category_Code
                string checkCategoryNameQuery = $@"
                    SELECT COUNT(*) FROM M_CATEGORY_MASTER 
                    WHERE Category_Name = '{category.Category_Name}' 
                    AND Category_Code != '{Category_Code}'";
                int categoryNameCount = SQLService.ExecuteScalarQuery(checkCategoryNameQuery);

                if (categoryNameCount > 0)
                {
                    jobject.Add("status", false);
                    jobject.Add("message", "Category Name already exists.");
                    return Ok(jobject.ToString());
                }

                category.Category_Code = Category_Code;
                var M_CATEGORY_MASTER = new M_CATEGORY_MASTER
                {
                    Category_Code = category.Category_Code,
                    Category_Code_Int = "",
                    Category_Name = category.Category_Name?.ToUpper(),
                    Created_By = null,
                    Created_On = null,
                    Updated_By = category.Updated_By,
                    Updated_On = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss tt"),
                    Is_Active = category?.Is_Active?.ToString() ?? "0"
                };

                var ignoredColumns = new List<string> { "Category_Code_Int", "Created_By", "Created_On" };

                // Build update query
                var UpdateQuery = SQLHelper.BuildUpdateQuery(M_CATEGORY_MASTER, "M_CATEGORY_MASTER", "Category_Code", category.Category_Code, ignoredColumns);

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
                jobject.Add("message", ex.ToString());
                return Ok(jobject.ToString());
            }
        }

        [HttpGet]
        [Route("DeleteCategory/{Category_Code}")]
        public async Task<IActionResult> DeleteCategory(string Category_Code)
        {
            JObject jobject = new JObject();

            string query = "UPDATE M_CATEGORY_MASTER SET Is_Active='D' WHERE Category_Code='" + Category_Code + "'";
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

        [AllowAnonymous]
        [HttpGet]
        [Route("Categorylist")]
        public IActionResult Categorylist()
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("SELECT row_number() over (order by Category_Code) Sno,* FROM M_CATEGORY_MASTER ORDER BY Category_Code desc");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return new JsonResult(apiResponse);
        }

        [HttpGet]
        [Route("{Category_Code}")]
        public IActionResult Get(string Category_Code)
        {
            // Define API response object
            ApiResponse apiResponse = new ApiResponse();

            // Fetch the data from SQL database
            DataTable dataTable = SQLService.GetDataTable("SELECT * FROM M_CATEGORY_MASTER WHERE Category_Code='" + Category_Code + "'");

            // Form the API return object
            JObject jObject = UtilityService.DataTableToJObject(dataTable);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jObject;

            // Return Action Result
            return new JsonResult(apiResponse);
        }

        #region Load Functions
        private async Task<M_CATEGORY_MASTER> loadCategoryMaxCode(M_CATEGORY_MASTER M_CATEGORY_MASTER)
        {
            DataTable dtCode = SQLService.GetDataTable("SELECT isnull(max(Category_Code_Int),0) + 1 FROM M_CATEGORY_MASTER");
            if (dtCode.Rows.Count > 0)
            {
                string code = dtCode.Rows[0][0].ToString();
                M_CATEGORY_MASTER.Category_Code_Int = code;
                code = "C" + code.ToString().PadLeft(5, '0');
                M_CATEGORY_MASTER.Category_Code = code;
            }

            return M_CATEGORY_MASTER;
        }
        #endregion
    }
}
