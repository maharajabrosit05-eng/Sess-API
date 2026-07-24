using CommonModels;
using CommonServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;

namespace procurement_management_sys.Controllers
{
    [Route("api/reports")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        #region INWARD REGISTER
        [HttpGet]
        [Route("Get_PurchaseRegisterReport/{fdate}/{tdate}/{branch}/{fy}/{vch}")]
        public IActionResult Get_PurchaseRegisterReport(string fdate, string tdate, string branch, string fy, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_GetPurchaseRegister'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "','" + vch + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region  SUPPLIER WISE INWARD 
        [HttpGet]
        [Route("Get_PurchaseRegisterSupplierwise/{branch}/{fy}/{vch}")]
        public IActionResult Get_PurchaseRegisterSupplierwise( string branch, string fy, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("sp_GetPurchaseRegisterSupplierwise'" + branch + "','" + fy + "','" + vch + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region PRODUCT DETAILS
        [HttpGet]
        [Route("Get_PurchaseProductDetails/{fdate}/{tdate}/{branch}/{fy}/{vch}")]
        public IActionResult Get_PurchaseProductDetails(string fdate, string tdate, string branch, string fy, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("rptPurchaseProductDetails'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "','" + vch + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region INVOICE WISE INWARD
        [HttpGet]
        [Route("Get_InvoicewiseGstwithbrakup1/{branch}/{fy}/{fdate}/{tdate}/{vch}")]
        public IActionResult Get_InvoicewiseGstwithbrakup1( string branch, string fy, string fdate, string tdate, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("getInvoicewiseGstwithbrakup1'" + branch + "','" + fy + "','" + fdate + "','" + tdate + "','" + vch + "'");

            JArray jArray = UtilityService.DataTableToJArray(dtCode);

            // Add the return data in response object
            apiResponse.status = true;
            apiResponse.data = jArray;

            // Return Action Result
            return Ok(UtilityService.ModelToJsonString(apiResponse));

        }
        #endregion


        #region GST SUMMARY WISE INWARD
        [HttpGet]
        [Route("Get_purchaseGstReport1/{fdate}/{tdate}/{branch}/{fy}/{vch}")]
        public IActionResult Get_purchaseGstReport1(string fdate, string tdate, string branch, string fy, string vch)
        {
            ApiResponse apiResponse = new ApiResponse();

            DataTable dtCode = SQLService.GetDataTable("purchaseGstReport1'" + fdate + "','" + tdate + "','" + branch + "','" + fy + "','" + vch + "'");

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
