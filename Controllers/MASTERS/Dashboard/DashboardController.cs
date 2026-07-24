using CommonModels;
using CommonServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;

namespace procurement_management_sys.Controllers.MASTERS.Dashboard
{
    [Route("api/reports")]
    [ApiController]

    public class DashboardController : Controller
    {
        #region GET TOTAL ITEMS
        [HttpGet]
        [Route("GetTotalItem")]
        public IActionResult GetTotalItem()
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_Get_Total_Item");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region GET GRN THIS MONTH
        [HttpGet]
        [Route("Get_GRN_CurrentMonthSalesCount")]
        public IActionResult Get_GRN_CurrentMonthSalesCount()
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_Get_GRN_CurrentMonthSalesCount");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion



        #region GET GRN DATE WISE 
        [HttpGet]
        [Route("Get_GRN_DatewiseSalesCount/{fdate}/{tdate}")]
        public IActionResult Get_GRN_DatewiseSalesCount(string fdate, string tdate)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_Get_GRN_DatewiseSalesCount'" + fdate + "','" + tdate + "'" );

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
