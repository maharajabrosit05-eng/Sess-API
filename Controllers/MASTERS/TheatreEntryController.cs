using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using procurement_management_sys.Models.MASTERS;
using System.Data.SqlClient;
using System.Data;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Route("api/theatre")]
    [ApiController]
    public class TheatreEntryController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public TheatreEntryController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("SaveEntry")]
        public IActionResult SaveEntry([FromBody] TheatreEntryModel model)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(model.Category_Code) ||
                string.IsNullOrWhiteSpace(model.Vehicle_Type) ||
                string.IsNullOrWhiteSpace(model.Vehicle_No) ||
                string.IsNullOrWhiteSpace(model.Pay_Mode))
            {
                return BadRequest(new { status = false, message = "Invalid data" });
            }

            try
            {
                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string vehicleNo = model.Vehicle_No.Trim().ToUpper();
                            string payMode = model.Pay_Mode.Trim().ToUpper();

                            decimal cashAmt = model.Cash_Amt;
                            decimal upiAmt = model.UPI_Amt;

                            // ✅ Validate Pay Mode Logic
                            if (payMode == "CASH")
                            {
                                upiAmt = 0;
                                if (cashAmt <= 0)
                                    return BadRequest(new { status = false, message = "Cash amount must be greater than 0" });
                            }
                            else if (payMode == "UPI")
                            {
                                cashAmt = 0;
                                if (upiAmt <= 0)
                                    return BadRequest(new { status = false, message = "UPI amount must be greater than 0" });
                            }
                            else if (payMode == "SPLIT")
                            {
                                if (cashAmt <= 0 || upiAmt <= 0)
                                    return BadRequest(new { status = false, message = "Both Cash and UPI amount required for Split" });
                            }
                            else
                            {
                                return BadRequest(new { status = false, message = "Invalid Pay Mode" });
                            }

                            decimal netAmount = cashAmt + upiAmt;

                            // ✅ Check vehicle already inside
                            SqlCommand checkCmd = new SqlCommand(@"
                                SELECT COUNT(1)
                                FROM THEATRE_ENTRY
                                WHERE Vehicle_No = @Vehicle_No
                                AND Is_Active = 'A'",
                                con, transaction);

                            checkCmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo);

                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (exists > 0)
                            {
                                return BadRequest(new
                                {
                                    status = false,
                                    message = "Vehicle already inside"
                                });
                            }

                            // ✅ Generate Voucher (Date Based + Running No)
                            string today = DateTime.Now.ToString("yyyyMMdd");

                            // ✅ Generate Voucher (V00001 style)
                            // Only consider vouchers that start with 'V' and numeric part
                            SqlCommand countCmd = new SqlCommand(@"
    SELECT ISNULL(MAX(CAST(SUBSTRING(Voucher_No, 2, LEN(Voucher_No)-1) AS INT)), 0) + 1
    FROM THEATRE_ENTRY
    WHERE Voucher_No LIKE 'V%'",
                                con, transaction);

                            int nextVoucherNum = Convert.ToInt32(countCmd.ExecuteScalar());
                            string voucherNo = "V" + nextVoucherNum.ToString("D5"); // V00001, V00002...

                            // ✅ Insert Entry
                            SqlCommand insertCmd = new SqlCommand(@"
                                INSERT INTO THEATRE_ENTRY
                                (
                                    Voucher_No,
                                    Category_Code,
                                    Vehicle_Type,
                                    Vehicle_No,
                                    Net_Amount,
                                    Cash_Amt,
                                    UPI_Amt,
                                    Pay_Mode,
                                    Created_By
                                )
                                VALUES
                                (
                                    @Voucher_No,
                                    @Category_Code,
                                    @Vehicle_Type,
                                    @Vehicle_No,
                                    @Net_Amount,
                                    @Cash_Amt,
                                    @UPI_Amt,
                                    @Pay_Mode,
                                    @Created_By
                                );

                                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                                con, transaction);

                            insertCmd.Parameters.AddWithValue("@Voucher_No", voucherNo);
                            insertCmd.Parameters.AddWithValue("@Category_Code", model.Category_Code);
                            insertCmd.Parameters.AddWithValue("@Vehicle_Type", model.Vehicle_Type);
                            insertCmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo);
                            insertCmd.Parameters.AddWithValue("@Net_Amount", netAmount);
                            insertCmd.Parameters.AddWithValue("@Cash_Amt", cashAmt);
                            insertCmd.Parameters.AddWithValue("@UPI_Amt", upiAmt);
                            insertCmd.Parameters.AddWithValue("@Pay_Mode", payMode);
                            insertCmd.Parameters.AddWithValue("@Created_By", model.Created_By ?? "ADMIN");

                            int entryId = Convert.ToInt32(insertCmd.ExecuteScalar());

                            transaction.Commit();

                            return Ok(new
                            {
                                status = true,
                                message = "Theatre entry saved successfully",
                                entry_id = entryId,
                                voucher_no = voucherNo,
                                vehicle_no = vehicleNo,
                                pay_mode = payMode,
                                cash_amt = cashAmt,
                                upi_amt = upiAmt,
                                net_amount = netAmount
                            });
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return StatusCode(500, new { status = false, message = ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, message = ex.Message });
            }
        }
        [HttpPost("ExitVehicle")]
        public IActionResult ExitVehicle([FromBody] TheatreExitModel model)
        {
            // 1️⃣ Validate input
            if (model == null ||
                string.IsNullOrWhiteSpace(model.Category_Code) ||
                string.IsNullOrWhiteSpace(model.Vehicle_Type) ||
                string.IsNullOrWhiteSpace(model.Vehicle_No))
            {
                return BadRequest(new { status = false, message = "Invalid data" });
            }

            try
            {
                string cs = _configuration.GetConnectionString("MySQL");
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string vehicleNo = model.Vehicle_No.Trim().ToUpper();
                            string categoryCode = model.Category_Code.Trim().ToUpper();
                            string vehicleType = model.Vehicle_Type.Trim().ToUpper();
                            string updatedBy = model.Updated_By ?? "ADMIN";

                            // 2️⃣ Check if vehicle exists and is active
                            SqlCommand checkCmd = new SqlCommand(@"
                                SELECT Voucher_No
                                FROM THEATRE_ENTRY
                                WHERE Vehicle_No = @Vehicle_No
                                  AND Category_Code = @Category_Code
                                  AND Vehicle_Type = @Vehicle_Type
                                  AND Is_Active = 'A'",
                                con, transaction);

                            checkCmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo);
                            checkCmd.Parameters.AddWithValue("@Category_Code", categoryCode);
                            checkCmd.Parameters.AddWithValue("@Vehicle_Type", vehicleType);

                            object result = checkCmd.ExecuteScalar();

                            if (result == null)
                            {
                                return BadRequest(new
                                {
                                    status = false,
                                    message = "Vehicle not found or already exited"
                                });
                            }

                            string voucherNo = result.ToString();

                            // 3️⃣ Update record to mark as exited
                            SqlCommand updateCmd = new SqlCommand(@"
                                UPDATE THEATRE_ENTRY
                                SET Is_Active = 'E',
                                    Updated_On = GETDATE(),
                                    Updated_By = @Updated_By
                                WHERE Voucher_No = @Voucher_No",
                                con, transaction);

                            updateCmd.Parameters.AddWithValue("@Updated_By", updatedBy);
                            updateCmd.Parameters.AddWithValue("@Voucher_No", voucherNo);

                            int rowsAffected = updateCmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                transaction.Rollback();
                                return StatusCode(500, new { status = false, message = "Failed to update exit status" });
                            }

                            transaction.Commit();

                            return Ok(new
                            {
                                status = true,
                                message = "Vehicle exit recorded successfully",
                                voucher_no = voucherNo,
                                vehicle_no = vehicleNo,
                                category_code = categoryCode,
                                vehicle_type = vehicleType,
                                exit_time = DateTime.Now
                            });
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return StatusCode(500, new { status = false, message = ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, message = ex.Message });
            }
        }
        [HttpGet("GetEntryVehiclesByFilter/{fromDate}/{toDate}/{empCode}")]
        public IActionResult GetEntryVehiclesByFilter(string fromDate = null, string toDate = null, string empCode = null)
        {
            try
            {
                string cs = _configuration.GetConnectionString("MySQL");
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetEntryTheatreVehicles", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    cmd.Parameters.AddWithValue("@FromDate", string.IsNullOrEmpty(fromDate) ? DBNull.Value : (object)fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", string.IsNullOrEmpty(toDate) ? DBNull.Value : (object)toDate);
                    cmd.Parameters.AddWithValue("@EmpCode", string.IsNullOrEmpty(empCode) ? DBNull.Value : (object)empCode);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    var vehicles = dt.AsEnumerable().Select(row => dt.Columns.Cast<DataColumn>()
                                                       .ToDictionary(col => col.ColumnName, col => row[col.ColumnName]))
                                                       .ToList();

                    return Ok(new { status = true, data = vehicles });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, message = ex.Message });
            }
        }
        [HttpGet("GetExitedVehicles/{fromDate}/{toDate}/{empCode}")]
        public IActionResult GetExitedVehicles(
      [FromQuery] string fromDate = null,
      [FromQuery] string toDate = null,
      [FromQuery] string empCode = "0") // default to '0' for admin view
        {
            try
            {
                string cs = _configuration.GetConnectionString("MySQL");
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetExitedTheatreVehicles", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ✅ Add parameters for the stored procedure
                    cmd.Parameters.AddWithValue("@FromDate", string.IsNullOrWhiteSpace(fromDate) ? (object)DBNull.Value : fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", string.IsNullOrWhiteSpace(toDate) ? (object)DBNull.Value : toDate);
                    cmd.Parameters.AddWithValue("@EmpCode", string.IsNullOrWhiteSpace(empCode) ? "0" : empCode);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Convert DataTable to a list of dictionaries dynamically
                    var vehicles = dt.AsEnumerable()
                                     .Select(row => dt.Columns.Cast<DataColumn>()
                                             .ToDictionary(col => col.ColumnName, col => row[col]))
                                     .ToList();

                    return Ok(new { status = true, data = vehicles });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, message = ex.Message });
            }
        }
        [HttpGet("GetVehicleDetails/{vehicleNo}")]
        public IActionResult GetVehicleDetails(
     string vehicleNo,
     [FromQuery] string fromDate = null,
     [FromQuery] string toDate = null)
        {
            if (string.IsNullOrWhiteSpace(vehicleNo))
                return BadRequest(new { status = false, message = "Vehicle number is required" });

            try
            {
                string cs = _configuration.GetConnectionString("MySQL");
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("GetExitTheatreVehicles", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@FromDate", string.IsNullOrWhiteSpace(fromDate) ? (object)DBNull.Value : fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", string.IsNullOrWhiteSpace(toDate) ? (object)DBNull.Value : toDate);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                        return Ok(new { status = true, message = "No records found", data = new List<object>() });

                    // Convert DataTable to dynamic list
                    var vehicles = dt.AsEnumerable()
                                     .Select(row => dt.Columns.Cast<DataColumn>()
                                             .ToDictionary(col => col.ColumnName, col => row[col]))
                                     .ToList();

                    return Ok(new { status = true, data = vehicles });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, message = ex.Message });
            }
        }


        //web exit theatre using

        [HttpGet("GetExitTheatreVehicles/{fromDate}/{toDate}/{empCode}")]
        public IActionResult GetExitTheatreVehicles(
          [FromRoute] string fromDate,
          [FromRoute] string toDate,
          [FromRoute] string empCode = "0") // default 0 for admin
        {
            try
            {
                // Only proceed if fromDate and toDate are passed
                if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
                {
                    return Ok(new { status = true, data = new List<object>() });
                }

                string cs = _configuration.GetConnectionString("MySQL");
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetExitedTheatreVehicles", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);
                    cmd.Parameters.AddWithValue("@EmpCode", string.IsNullOrWhiteSpace(empCode) ? "0" : empCode);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    var vehicles = dt.AsEnumerable()
                                     .Select(row => dt.Columns.Cast<DataColumn>()
                                             .ToDictionary(col => col.ColumnName, col => row[col]))
                                     .ToList();

                    return Ok(new { status = true, data = vehicles });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, message = ex.Message });
            }
        }

    }
}
