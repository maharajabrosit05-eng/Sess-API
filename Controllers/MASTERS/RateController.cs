using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using procurement_management_sys.Models.MASTERS;
using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Authorization;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Route("api/rate")]
    [ApiController]
    public class RateController : ControllerBase
    {

        private readonly IConfiguration _configuration;

        public RateController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================
        // 1️⃣ SAVE RATE
        // =========================================
        [AllowAnonymous]
        [HttpPost("SaveRate")]
        public IActionResult SaveRate([FromBody] List<M_RATE_MASTER> rates)
        {
            try
            {
                if (rates == null || rates.Count == 0)
                {
                    return BadRequest(new
                    {
                        status = false,
                        message = "No data provided."
                    });
                }

                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            int successCount = 0;

                            foreach (var rate in rates)
                            {
                                using (SqlCommand cmd = new SqlCommand("SP_SaveOrUpdateRate", con, transaction))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;

                                    // Removed Rate_Id (Not needed now)
                                    cmd.Parameters.AddWithValue("@CategoryCode", rate.CategoryCode);
                                    cmd.Parameters.AddWithValue("@First_Hour_Amount", rate.First_Hour_Amount);
                                    cmd.Parameters.AddWithValue("@Addon_Amount", rate.Addon_Amount);
                                    cmd.Parameters.AddWithValue("@Is_Active", rate.Is_Active ?? "A");
                                    cmd.Parameters.AddWithValue("@Created_By", rate.Created_By ?? "ADMIN");

                                    cmd.ExecuteNonQuery();
                                    successCount++;
                                }
                            }

                            transaction.Commit();

                            return Ok(new
                            {
                                status = true,
                                message = $"Saved/Updated Successfully. {successCount} record(s) processed."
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




        // =========================================
        // 2️⃣ GET ALL ACTIVE RATES
        // =========================================
        [AllowAnonymous]
        [HttpGet("GetRateList")]
        public IActionResult GetRateList()
        {
            try
            {
                DataTable dt = new DataTable();
                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("SP_GetRateList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                return Ok(dt);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        // =========================================
        // 3️⃣ GET RATE BY CATEGORY
        // =========================================
        [AllowAnonymous]
        [HttpGet("GetRateByCategory/{CategoryCode}")]
        public IActionResult GetRateByCategory(string CategoryCode)
        {
            try
            {
                DataTable dt = new DataTable();
                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("SP_GetRateByCategory", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CategoryCode", CategoryCode);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                return Ok(dt);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
