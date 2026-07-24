using CommonModels;
using CommonServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;

namespace procurement_management_sys.Controllers.MASTERS.STOCK_OUTWARDS
{
    [Route("api/reports")]
    [ApiController]
    public class StockOutwards : ControllerBase
    {

        #region STOCK OUTWARD DC ALL
        [HttpGet]
        [Route("Get_StockOutwardDCall/{fdate}/{tdate}/{branch}/{fy}/{vch}")]
        public IActionResult Get_StockOutwardDCall(string fdate, string tdate, string branch, string fy, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_GetStockOutwardDCall'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "','" + vch + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion

        #region STOCK OUTWARD DC
        [HttpGet]
        [Route("Get_StockOutwardDC/{fdate}/{tdate}/{branch}/{fy}/{vch}")]
        public IActionResult Get_StockOutwardDC(string fdate, string tdate, string branch, string fy, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_GetStockOutwardDC'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "','" + vch + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion

        #region STOCK OUTWARD ALL DETAILS
        [HttpGet]
        [Route("Get_StockOutwardall_Details/{fdate}/{tdate}/{branch}/{fy}/{vch}")]
        public IActionResult Get_StockOutwardall_Details(string fdate, string tdate, string branch, string fy, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_GetStockOutwardall_Details'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "','" + vch + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion

        #region STOCK OUTWARD ALL DETAILS
        [HttpGet]
        [Route("Get_StockOutward_Details/{fdate}/{tdate}/{branch}/{fy}/{vch}")]
        public IActionResult Get_StockOutward_Details(string fdate, string tdate, string branch, string fy, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_GetStockOutward_Details'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "','" + vch + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


    }
}
