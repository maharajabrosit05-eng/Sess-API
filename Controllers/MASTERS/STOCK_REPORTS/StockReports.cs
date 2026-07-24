using CommonModels;
using CommonServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;

namespace procurement_management_sys.Controllers.MASTERS.STOCK_REPORTS
{

    [Route("api/reports")]
    [ApiController]
    public class StockReports : Controller
    {
        //-------------  STOCK SUMMARY  --------------------
        #region STOCK SUMMARY ALL
        [HttpGet]
        [Route("Get_StockSummarywithLotnumberExp/{branch}/{fy}")]
        public IActionResult Get_StockSummarywithLotnumberExp( string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getStockSummarywithLotnumberExp'"  + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region STOCK SHORT SUMMARY 
        [HttpGet]
        [Route("Get_StockShortSummary/{branch}/{fy}")]
        public IActionResult Get_StockShortSummary(string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getStockShortSummary'" + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region NEGATIVE STOCK  SUMMARY ALL
        [HttpGet]
        [Route("Get_StockSummarywithLotnumberExp_StockNegative/{branch}/{fy}")]
        public IActionResult Get_StockSummarywithLotnumberExp_StockNegative(string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getStockSummarywithLotnumberExp_StockNegative'" + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region NEGATIVE STOCK SHORT SUMMARY
        [HttpGet]
        [Route("Get_StockShortSummary_StockNegative/{branch}/{fy}")]
        public IActionResult Get_StockShortSummary_StockNegative(string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getStockShortSummary_StockNegative'" + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region HAVING STOCK SUMMARY 
        [HttpGet]
        [Route("Get_StockSummarywithLotnumberExp_StockOnly/{branch}/{fy}")]
        public IActionResult Get_StockSummarywithLotnumberExp_StockOnly(string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getStockSummarywithLotnumberExp_StockOnly'" + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion

        
        #region HAVING STOCK SHORT SUMMARY 
        [HttpGet]
        [Route("Get_StockShortSummary_StockOnly/{branch}/{fy}")]
        public IActionResult Get_StockShortSummary_StockOnly(string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getStockShortSummary_StockOnly'" + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion



        //-------------------------------------------------------------

        //--------- STOCK DATEWISE ---------------

        #region STOCK DATEWISE REPORT
        [HttpGet]
        [Route("Get_datewiseStock/{fdate}/{tdate}/{branch}")]
        public IActionResult Get_datewiseStock(string fdate, string tdate, string branch)
        {
            ApiResponse apiResponse = new ApiResponse();

            string query ="datewiseStock '" + fdate + "','" + tdate + "','" + branch + "'";

            DataTable dtCode = SQLService.GetDataTable(query);

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion

        //-------------------------------------------------------------

        //----------- STOCK DETAILED REPORT ---------------



        #region STOCK DETAILED ALL
        [HttpGet]
        [Route("Gets_StockSummarywithLotnumberExp/{branch}/{fy}")]
        public IActionResult Gets_StockSummarywithLotnumberExp(string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getStockSummarywithLotnumberExp'" + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion

        #region STOCK SUMMARY DETAIL
        [HttpGet]
        [Route("Get_StockSummary_StockDetail/{branch}/{fy}")]
        public IActionResult Get_StockSummary_StockDetail(string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getStockSummary_StockDetail'" + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion




        //----------- STOCK FIFO REPORTS -----------------------

        #region STOCK FIFO REPORTS
        [HttpGet]
        [Route("Get_FIFOStockReports/{fdate}/{tdate}/{branch}/{fy}")]
        public IActionResult Get_FIFOStockReports(string fdate, string tdate, string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getFIFOStockReports'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion

        //-----------------------------------------------------------------

        //------------- Employee Reports ---------------

        #region Employee REPORTS
        [HttpGet]
        [Route("Get_EmployeeReport/{fdate}/{tdate}/{branch}/{fy}")]
        public IActionResult Get_EmployeeReport(string fdate, string tdate, string branch, string fy)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_GetEmployeeReport'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "'");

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
