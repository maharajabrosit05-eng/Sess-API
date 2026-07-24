using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;

namespace procurement_management_sys.Controllers.MASTERS
{
    [Route("api/playRate")]
    [ApiController]
    public class PlayRateController : ControllerBase
    {

        private readonly IConfiguration _configuration;

        public PlayRateController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // --------------------------------------------------
        // 1️⃣ RATE MASTER LIST API
        // --------------------------------------------------
        [HttpGet("GetRateTableList")]
        public IActionResult GetRateTableList()
        {
            try
            {
                DataTable dt = new DataTable();
                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * FROM M_RATE_MASTER WHERE Is_Active = 'A'", con);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                return Ok(dt);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching rate table",
                    error = ex.Message
                });
            }
        }

        // --------------------------------------------------
        // 2️⃣ PACKAGE RATE API (CATEGORY + DURATION + DAYS)
        // --------------------------------------------------
        [HttpGet("GetPackageAmount")]
        public IActionResult GetPackageAmount(
            [FromQuery] string categoryCode,
            [FromQuery] int duration,
            [FromQuery] int days)
        {
            try
            {
                DataTable dt = new DataTable();
                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT 
                            Category_Code,
                            Duration_Minutes,
                            Package_Days,
                            Total_Amount
                        FROM M_PACKAGE_RATE_MASTER
                        WHERE Category_Code = @Category_Code
                          AND Duration_Minutes = @Duration
                          AND Package_Days = @Days
                          AND Is_Active = 'A'", con);

                    cmd.Parameters.AddWithValue("@Category_Code", categoryCode);
                    cmd.Parameters.AddWithValue("@Duration", duration);
                    cmd.Parameters.AddWithValue("@Days", days);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                if (dt.Rows.Count == 0)
                    return NotFound("Package not available");

                return Ok(dt);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching package amount",
                    error = ex.Message
                });
            }
        }
        // --------------------------------------------------
        // 3️⃣ COIN MASTER LIST API
        // --------------------------------------------------
        [HttpGet("GetCoinList")]
        public IActionResult GetCoinList()
        {
            try
            {
                DataTable dt = new DataTable();
                string cs = _configuration.GetConnectionString("MySQL");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    Coin_Count,
                    Coin_Amount
                FROM M_COIN_MASTER
                WHERE Is_Active = 'A'
                ORDER BY Coin_Count", con);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                return Ok(dt);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching coin list",
                    error = ex.Message
                });
            }
        }
    }
}
