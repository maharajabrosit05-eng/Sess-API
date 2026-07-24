using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using procurement_management_sys.Models;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using CommonModels;
using CommonServices;
using Newtonsoft.Json.Linq;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Route("api/entryTicket")]
    [ApiController]
    public class EntryTicketController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public EntryTicketController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================
        // SAVE ENTRY TICKET (AUTO VOUCHER GENERATE)
        // =========================================
        [HttpPost("SaveEntryTicket")]
        public IActionResult SaveEntryTicket([FromBody] EntryTicketModel model)
        {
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

                            // ✅ Check if vehicle already inside
                            SqlCommand checkCmd = new SqlCommand(@"
                        SELECT COUNT(1)
                        FROM T_ENTRY_TICKET
                        WHERE Vehicle_No = @Vehicle_No
                        AND Is_Active = 'A'",
                                con, transaction);

                            checkCmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo);

                            int alreadyExists = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (alreadyExists > 0)
                            {
                                return BadRequest(new
                                {
                                    status = false,
                                    message = "Vehicle already inside parking"
                                });
                            }

                            // ✅ Insert Entry
                            SqlCommand insertCmd = new SqlCommand(@"
                        INSERT INTO T_ENTRY_TICKET
                        (
                            Category_Code,
                            Vehicle_Type,
                            Vehicle_No,
                            Entry_Time,
                            Is_Active,
                            Created_On,
                            Created_By
                        )
                        VALUES
                        (
                            @Category_Code,
                            @Vehicle_Type,
                            @Vehicle_No,
                            GETDATE(),
                            'A',
                            GETDATE(),
                            @Created_By
                        );",
                                con, transaction);

                            insertCmd.Parameters.AddWithValue("@Category_Code", model.Category_Code);
                            insertCmd.Parameters.AddWithValue("@Vehicle_Type", model.Vehicle_Type);
                            insertCmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo);
                            insertCmd.Parameters.AddWithValue("@Created_By", model.Created_By ?? "ADMIN");

                            insertCmd.ExecuteNonQuery();

                            transaction.Commit();

                            return Ok(new
                            {
                                status = true,
                                message = "Vehicle entry saved successfully",
                                vehicle_no = vehicleNo,
                                entry_time = DateTime.Now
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
        // =========================================
        // ENTRY VEHICLE DETAIS
        // =========================================
        [HttpGet("GetVehicleDetails/{vehicleNo}")]
        public IActionResult GetVehicleDetails(string vehicleNo)
        {
            if (string.IsNullOrWhiteSpace(vehicleNo))
            {
                return BadRequest(new { status = false, message = "Vehicle number is required" });
            }

            try
            {
                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("GetVehicleDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo.Trim());

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return Ok(new
                            {
                                status = true,
                                data = new
                                {
                                    entry_id = reader["Entry_Id"],
                                    category_code = reader["Category_Code"],
                                    vehicle_type = reader["Vehicle_Type"],
                                    vehicle_no = reader["Vehicle_No"],
                                    entry_time = reader["Entry_Time"],
                                    created_by = reader["Created_By"],
                                    is_active = reader["Is_Active"],
                                    created_on = reader["Created_On"],
                                    voucher_no = reader["Voucher_No"],
                                }
                            });
                        }
                        else
                        {
                            return NotFound(new
                            {
                                status = false,
                                message = "Vehicle not found or already exited"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost("ExitVehicle")]
        public IActionResult ExitVehicle([FromBody] ExitTicketModel model)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(model.Vehicle_No) ||
                string.IsNullOrWhiteSpace(model.Duration) ||
                model.Amount <= 0 ||
                string.IsNullOrWhiteSpace(model.Payment_Mode))
            {
                return BadRequest(new
                {
                    status = false,
                    message = "Invalid data"
                });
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

                            // 1️⃣ Get Active Entry Record
                            SqlCommand getCmd = new SqlCommand(@"
                        SELECT TOP 1 *
                        FROM T_ENTRY_TICKET
                        WHERE Vehicle_No = @Vehicle_No
                        AND Is_Active = 'A'
                        ORDER BY Entry_Id DESC",
                                con, transaction);

                            getCmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo);

                            SqlDataReader reader = getCmd.ExecuteReader();

                            if (!reader.Read())
                            {
                                reader.Close();
                                return NotFound(new
                                {
                                    status = false,
                                    message = "Vehicle not found or already exited"
                                });
                            }

                            int entryId = Convert.ToInt32(reader["Entry_Id"]);
                            string categoryCode = reader["Category_Code"].ToString();
                            string vehicleType = reader["Vehicle_Type"].ToString();
                            DateTime entryTime = Convert.ToDateTime(reader["Entry_Time"]);

                            reader.Close();

                            DateTime exitTime = DateTime.Now;

                            // 2️⃣ Validate Duration Format (dd:hh:mm:ss)
                            if (!TimeSpan.TryParse(model.Duration, out TimeSpan durationTime))
                            {
                                return BadRequest(new
                                {
                                    status = false,
                                    message = "Invalid duration format. Use dd:hh:mm:ss"
                                });
                            }

                            // Format duration properly as dd:hh:mm:ss
                            string durationFull = string.Format("{0:D2}:{1:D2}:{2:D2}:{3:D2}",
                                durationTime.Days,
                                durationTime.Hours,
                                durationTime.Minutes,
                                durationTime.Seconds);

                            // 3️⃣ Insert Exit Record
                            SqlCommand insertCmd = new SqlCommand(@"
                        INSERT INTO T_EXIT_TICKET
                        (
                            Entry_Id,
                            Category_Code,
                            Vehicle_Type,
                            Vehicle_No,
                            Entry_Time,
                            Exit_Time,
                            Duration,
                            Amount,
                            Payment_Mode,
                            Is_Active,
                            Created_By,
                            Created_On
                        )
                        OUTPUT INSERTED.Exit_Id
                        VALUES
                        (
                            @Entry_Id,
                            @Category_Code,
                            @Vehicle_Type,
                            @Vehicle_No,
                            @Entry_Time,
                            @Exit_Time,
                            @Duration,
                            @Amount,
                            @Payment_Mode,
                            'A',
                            @Created_By,
                            GETDATE()
                        );",
                                con, transaction);

                            insertCmd.Parameters.AddWithValue("@Entry_Id", entryId);
                            insertCmd.Parameters.AddWithValue("@Category_Code", categoryCode);
                            insertCmd.Parameters.AddWithValue("@Vehicle_Type", vehicleType);
                            insertCmd.Parameters.AddWithValue("@Vehicle_No", vehicleNo);
                            insertCmd.Parameters.AddWithValue("@Entry_Time", entryTime);
                            insertCmd.Parameters.AddWithValue("@Exit_Time", exitTime);
                            insertCmd.Parameters.AddWithValue("@Duration", durationFull); // ✅ FULL FORMAT
                            insertCmd.Parameters.AddWithValue("@Amount", model.Amount);
                            insertCmd.Parameters.AddWithValue("@Payment_Mode", model.Payment_Mode);
                            insertCmd.Parameters.AddWithValue("@Created_By", model.Created_By ?? "ADMIN");

                            int exitId = (int)insertCmd.ExecuteScalar();

                            // 4️⃣ Generate Voucher Number
                            string voucherNo = "PRP1" + exitId.ToString("D5");

                            SqlCommand voucherCmd = new SqlCommand(@"
                        UPDATE T_EXIT_TICKET
                        SET Voucher_No = @Voucher_No
                        WHERE Exit_Id = @Exit_Id",
                                con, transaction);

                            voucherCmd.Parameters.AddWithValue("@Voucher_No", voucherNo);
                            voucherCmd.Parameters.AddWithValue("@Exit_Id", exitId);
                            voucherCmd.ExecuteNonQuery();

                            // 5️⃣ Mark Entry as Inactive
                            SqlCommand updateEntryCmd = new SqlCommand(@"
                        UPDATE T_ENTRY_TICKET
                        SET Is_Active = 'I'
                        WHERE Entry_Id = @Entry_Id",
                                con, transaction);

                            updateEntryCmd.Parameters.AddWithValue("@Entry_Id", entryId);
                            updateEntryCmd.ExecuteNonQuery();

                            transaction.Commit();

                            return Ok(new
                            {
                                status = true,
                                voucher_no = voucherNo,
                                vehicle_no = vehicleNo,
                                entry_time = entryTime,
                                exit_time = exitTime,
                                duration = durationFull, // ✅ FULL FORMAT RETURNED
                                amount = model.Amount,
                                payment_mode = model.Payment_Mode
                            });
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return StatusCode(500, new
                            {
                                status = false,
                                message = ex.Message
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }



        [HttpGet("GetExitTicketList/{empCode}/{fromDate}/{toDate}")]
        public IActionResult GetExitTicketList(string empCode, string fromDate, string toDate)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate) || string.IsNullOrEmpty(toDate))
                    return BadRequest("FromDate and ToDate required in yyyyMMdd format.");

                DateTime fromDt = DateTime.ParseExact(fromDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                DateTime toDt = DateTime.ParseExact(toDate, "yyyyMMdd", CultureInfo.InvariantCulture);

                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("GetExitTicketList", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmpCode", empCode);
                    cmd.Parameters.AddWithValue("@FromDate", fromDt.Date);
                    cmd.Parameters.AddWithValue("@ToDate", toDt.Date);

                    SqlDataReader reader = cmd.ExecuteReader();

                    List<object> list = new List<object>();

                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            Exit_Id = reader["Exit_Id"],
                            Entry_Id = reader["Entry_Id"],
                            Voucher_No = reader["Voucher_No"],
                            Category_Code = reader["Category_Code"],
                            Vehicle_Type = reader["Vehicle_Type"],
                            Vehicle_No = reader["Vehicle_No"],
                            Entry_Time = reader["Entry_Time"],
                            Exit_Time = reader["Exit_Time"],
                            Duration = reader["Duration"],
                            Amount = reader["Amount"],
                            Payment_Mode = reader["Payment_Mode"],
                            Is_Active = reader["Is_Active"],
                            Created_By = reader["Created_By"],
                            Created_On = reader["Created_On"]
                        });
                    }

                    return Ok(list);
                }
            }
            catch (FormatException)
            {
                return BadRequest("Date format must be yyyyMMdd (Example: 20260211)");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        // =========================================
        // ENTRY LIST (ADMIN SUPPORTED)
        // =========================================
        [HttpGet("GetEntryTicketList/{empCode}/{fromDate}/{toDate}")]
        public IActionResult GetEntryTicketList(string empCode, string fromDate, string toDate)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate) || string.IsNullOrEmpty(toDate))
                    return BadRequest("FromDate and ToDate required in yyyyMMdd format.");

                DateTime fromDt = DateTime.ParseExact(fromDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                DateTime toDt = DateTime.ParseExact(toDate, "yyyyMMdd", CultureInfo.InvariantCulture);

                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // ✅ CALL STORED PROCEDURE
                    SqlCommand cmd = new SqlCommand("GetEntryTicketList", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmpCode", empCode ?? "0");
                    cmd.Parameters.AddWithValue("@FromDate", fromDt.Date);
                    cmd.Parameters.AddWithValue("@ToDate", toDt.Date);

                    SqlDataReader reader = cmd.ExecuteReader();

                    List<object> list = new List<object>();

                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            Entry_Id = reader["Entry_Id"],
                            Category_Code = reader["Category_Code"],
                            Vehicle_Type = reader["Vehicle_Type"],
                            Vehicle_No = reader["Vehicle_No"],
                            Entry_Time = reader["Entry_Time"],
                            Is_Active = reader["Is_Active"],
                            Created_On = reader["Created_On"],
                            Created_By = reader["Created_By"]
                        });
                    }

                    return Ok(list);
                }
            }
            catch (FormatException)
            {
                return BadRequest("Date format must be yyyyMMdd (Example: 20260211)");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("EditExitPaymentMode")]
        public IActionResult EditExitPaymentMode([FromBody] EditExitPaymentModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Voucher_No) || string.IsNullOrWhiteSpace(model.Payment_Mode))
            {
                return BadRequest(new { status = false, message = "Invalid data" });
            }

            try
            {
                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"
                UPDATE T_EXIT_TICKET
                SET Payment_Mode = @Payment_Mode,
                    Created_By = @Updated_By
                WHERE Voucher_No = @Voucher_No",
                        con);

                    cmd.Parameters.AddWithValue("@Payment_Mode", model.Payment_Mode);
                    cmd.Parameters.AddWithValue("@Updated_By", model.Updated_By ?? "ADMIN");
                    cmd.Parameters.AddWithValue("@Voucher_No", model.Voucher_No);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        return Ok(new
                        {
                            status = true,
                            message = "Payment mode updated successfully",
                            Voucher_No = model.Voucher_No,
                            Payment_Mode = model.Payment_Mode
                        });
                    }
                    else
                    {
                        return NotFound(new { status = false, message = "Exit ticket not found" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = false, message = ex.Message });
            }
        }


        // =========================================
        // PAYMENT WISE REPORT (ADMIN SUPPORTED)
        // =========================================

        [HttpGet("GetPaymentWiseReport/{EmpCode}/{FromDateTime}/{ToDateTime}")]
        public IActionResult GetPaymentWiseReport(string EmpCode, string FromDateTime, string ToDateTime)
        {
            try
            {
                if (string.IsNullOrEmpty(FromDateTime) || string.IsNullOrEmpty(ToDateTime))
                    return BadRequest("FromDateTime and ToDateTime required in yyyyMMdd HH:mm:ss format.");

                DateTime fromDt = DateTime.ParseExact(FromDateTime, "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
                DateTime toDt = DateTime.ParseExact(ToDateTime, "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);

                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("GetExitPaymentWiseReport", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ✅ Pass DATETIME now
                    cmd.Parameters.AddWithValue("@EmpCode", string.IsNullOrEmpty(EmpCode) ? "0" : EmpCode);
                    cmd.Parameters.AddWithValue("@FromDateTime", fromDt);
                    cmd.Parameters.AddWithValue("@ToDateTime", toDt);

                    SqlDataReader reader = cmd.ExecuteReader();

                    List<object> reportList = new List<object>();

                    while (reader.Read())
                    {
                        reportList.Add(new
                        {
                            Payment_Mode = reader["Payment_Mode"],
                            Total_Bills = reader["Total_Bills"],
                            Total_Amount = reader["Total_Amount"]
                        });
                    }

                    return Ok(reportList);
                }
            }
            catch (FormatException)
            {
                return BadRequest("Date format must be yyyyMMdd HH:mm:ss (Example: 20260330 10:30:00)");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //[HttpGet("GetPaymentWiseReport/{empCode}/{fromDate}/{toDate}")]
        //public IActionResult GetPaymentWiseReport(string empCode, string fromDate, string toDate)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(fromDate) || string.IsNullOrEmpty(toDate))
        //            return BadRequest("FromDate and ToDate required in yyyyMMdd format.");

        //        DateTime fromDt = DateTime.ParseExact(fromDate, "yyyyMMdd", CultureInfo.InvariantCulture);
        //        DateTime toDt = DateTime.ParseExact(toDate, "yyyyMMdd", CultureInfo.InvariantCulture);

        //        string cs = _configuration.GetConnectionString("MySQL");

        //        using (SqlConnection con = new SqlConnection(cs))
        //        {
        //            con.Open();

        //            // ✅ CALL STORED PROCEDURE ONLY
        //            SqlCommand cmd = new SqlCommand("GetExitPaymentWiseReport", con);
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            cmd.Parameters.AddWithValue("@EmpCode", empCode ?? "0");
        //            cmd.Parameters.AddWithValue("@FromDate", fromDt.Date);
        //            cmd.Parameters.AddWithValue("@ToDate", toDt.Date);

        //            SqlDataReader reader = cmd.ExecuteReader();

        //            List<object> reportList = new List<object>();

        //            while (reader.Read())
        //            {
        //                reportList.Add(new
        //                {
        //                    Payment_Mode = reader["Payment_Mode"],
        //                    Total_Bills = reader["Total_Bills"],
        //                    Total_Amount = reader["Total_Amount"]
        //                });
        //            }

        //            return Ok(reportList);
        //        }
        //    }
        //    catch (FormatException)
        //    {
        //        return BadRequest("Date format must be yyyyMMdd (Example: 20260211)");
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, ex.Message);
        //    }
        //}


        // =========================================
        // CATEGORY WISE REPORT (ADMIN SUPPORTED)
        // =========================================
        //[HttpGet("GetCategoryWiseExitReport/{empCode}/{categoryCode}/{fromDate}/{toDate}")]
        //public IActionResult GetCategoryWiseExitReport(string empCode, string categoryCode, string fromDate, string toDate)
        //{
        //    try
        //    {
        //        DateTime fromDt = DateTime.ParseExact(fromDate, "yyyyMMdd", CultureInfo.InvariantCulture);
        //        DateTime toDt = DateTime.ParseExact(toDate, "yyyyMMdd", CultureInfo.InvariantCulture);

        //        string cs = _configuration.GetConnectionString("MySQL");

        //        using (SqlConnection con = new SqlConnection(cs))
        //        {
        //            con.Open();
        //            using (SqlCommand cmd = new SqlCommand("GetCategoryWiseExitReport", con))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@EmpCode", empCode);
        //                cmd.Parameters.AddWithValue("@CategoryCode", categoryCode);
        //                cmd.Parameters.AddWithValue("@FromDate", fromDt);
        //                cmd.Parameters.AddWithValue("@ToDate", toDt);

        //                SqlDataReader reader = cmd.ExecuteReader();

        //                // 🔹 Read total summary
        //                int totalBills = 0;
        //                decimal totalAmount = 0;
        //                if (reader.Read())
        //                {
        //                    totalBills = Convert.ToInt32(reader["Total_Bills"]);
        //                    totalAmount = Convert.ToDecimal(reader["Total_Amount"]);
        //                }

        //                // Move to next result for payment mode breakup
        //                reader.NextResult();
        //                List<object> paymentBreakup = new List<object>();
        //                while (reader.Read())
        //                {
        //                    paymentBreakup.Add(new
        //                    {
        //                        Payment_Mode = reader["Payment_Mode"],
        //                        Total_Bills = reader["Total_Bills"],
        //                        Total_Amount = reader["Total_Amount"]
        //                    });
        //                }

        //                return Ok(new
        //                {
        //                    Category_Code = categoryCode,
        //                    Total_Bills = totalBills,
        //                    Total_Amount = totalAmount,
        //                    Payment_Breakup = paymentBreakup
        //                });
        //            }
        //        }
        //    }
        //    catch (FormatException)
        //    {
        //        return BadRequest("Date format must be yyyyMMdd");
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, ex.Message);
        //    }
        //}

        [HttpGet("GetCategoryWiseExitReport/{EmpCode}/{CategoryCode}/{FromDateTime}/{ToDateTime}")]
        public IActionResult GetCategoryWiseExitReport(
            string EmpCode,
            string CategoryCode,
            string FromDateTime,
            string ToDateTime)
        {
            try
            {
                if (string.IsNullOrEmpty(FromDateTime) || string.IsNullOrEmpty(ToDateTime))
                    return BadRequest("FromDateTime and ToDateTime required in yyyyMMdd HH:mm:ss format.");

                DateTime fromDt = DateTime.ParseExact(FromDateTime, "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
                DateTime toDt = DateTime.ParseExact(ToDateTime, "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);

                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("GetCategoryWiseExitReport", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@EmpCode", string.IsNullOrEmpty(EmpCode) ? "0" : EmpCode);
                        cmd.Parameters.AddWithValue("@CategoryCode", CategoryCode);
                        cmd.Parameters.AddWithValue("@FromDateTime", fromDt);
                        cmd.Parameters.AddWithValue("@ToDateTime", toDt);

                        SqlDataReader reader = cmd.ExecuteReader();

                        // 🔹 TOTAL SUMMARY
                        int totalBills = 0;
                        decimal totalAmount = 0;

                        if (reader.Read())
                        {
                            totalBills = Convert.ToInt32(reader["Total_Bills"]);
                            totalAmount = Convert.ToDecimal(reader["Total_Amount"]);
                        }

                        // 🔹 PAYMENT BREAKUP
                        reader.NextResult();

                        List<object> paymentBreakup = new List<object>();

                        while (reader.Read())
                        {
                            paymentBreakup.Add(new
                            {
                                Payment_Mode = reader["Payment_Mode"],
                                Total_Bills = reader["Total_Bills"],
                                Total_Amount = reader["Total_Amount"]
                            });
                        }

                        return Ok(new
                        {
                            Category_Code = CategoryCode,
                            Total_Bills = totalBills,
                            Total_Amount = totalAmount,
                            Payment_Breakup = paymentBreakup
                        });
                    }
                }
            }
            catch (FormatException)
            {
                return BadRequest("Date format must be yyyyMMdd HH:mm:ss (Example: 20260330 10:30:00)");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        // =========================================
        // VEHICLE  DETAILED LIST 
        // =========================================
        [HttpGet("Get_VehicleTypeCount/{empCode}/{fromDate}/{toDate}")]
        public IActionResult Get_VehicleTypeCount(string empCode, string fromDate, string toDate)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate) || string.IsNullOrEmpty(toDate))
                    return BadRequest("FromDate and ToDate required in yyyyMMdd format.");

                DateTime fromDt = DateTime.ParseExact(fromDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                DateTime toDt = DateTime.ParseExact(toDate, "yyyyMMdd", CultureInfo.InvariantCulture);

                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // ✅ CALL STORED PROCEDURE
                    SqlCommand cmd = new SqlCommand("GetVehicleTypeCount", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmpCode", empCode ?? "0");
                    cmd.Parameters.AddWithValue("@FromDate", fromDt.Date);
                    cmd.Parameters.AddWithValue("@ToDate", toDt.Date);

                    SqlDataReader reader = cmd.ExecuteReader();

                    List<object> list = new List<object>();

                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            Car_Count = reader["Car_Count"],
                            Bike_Count = reader["Bike_Count"],
                          
                        });
                    }

                    return Ok(list);
                }
            }
            catch (FormatException)
            {
                return BadRequest("Date format must be yyyyMMdd (Example: 20260211)");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


    }
}
