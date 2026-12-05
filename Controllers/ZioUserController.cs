
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using ZioReseller.Models;

namespace ZioReseller.Controllers
{
    public class ZioUserController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ZioUserController> _logger;

        public ZioUserController(
            IConfiguration configuration,
            ILogger<ZioUserController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        private int? GetResellerID()
        {
            return HttpContext.Session.GetInt32("ResellerID");
        }

        private string GetConnectionString()
        {
            return _configuration.GetConnectionString("DefaultConnection")
                   ?? throw new InvalidOperationException(
                       "Database connection string not configured.");
        }

        // GET: /ZioUser/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (GetResellerID() == null)
                return RedirectToAction("Login", "Account");

            return View(new CreateZioUserViewModel());
        }

        // POST: /ZioUser/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateZioUserViewModel model)
        {
            int? resellerID = GetResellerID();

            if (resellerID == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            await using var connection =
                new SqlConnection(GetConnectionString());

            await connection.OpenAsync();

            await using var transaction =
                (SqlTransaction)await connection.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // Legacy ZioSchool password format.
                // Confirm that the existing ZioSchool login expects Base64.
                string encodedPassword = Convert.ToBase64String(
                    System.Text.Encoding.UTF8.GetBytes(model.Password));

                int userID;

                // STEP 1: Create user
                await using (var cmd = new SqlCommand(
                    "edu.CreateResellerUser", connection, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;

                    cmd.Parameters.Add("@LoginID", SqlDbType.NVarChar, 50)
                        .Value = "1";

                    cmd.Parameters.Add("@LoginName", SqlDbType.NVarChar, 50)
                        .Value = model.LoginName.Trim();

                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255)
                        .Value = encodedPassword;

                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 50)
                        .Value = model.UserName.Trim();

                    cmd.Parameters.Add("@Emailid", SqlDbType.NVarChar, 100)
                        .Value = model.EmailID.Trim();

                    cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50)
                        .Value = "Admin";

                    cmd.Parameters.Add("@ResellerID", SqlDbType.Int)
                        .Value = resellerID.Value;

                    var output = cmd.Parameters.Add(
                        "@TransStatus", SqlDbType.Int);

                    output.Direction = ParameterDirection.Output;

                    await cmd.ExecuteNonQueryAsync();

                    userID = output.Value == DBNull.Value
                        ? 0
                        : Convert.ToInt32(output.Value);
                }

                if (userID <= 0)
                {
                    await transaction.RollbackAsync();

                    ModelState.AddModelError(
                        "",
                        "User name already exists or account creation failed.");

                    return View(model);
                }

                // STEP 2: Assign menu permissions
                await using (var cmd = new SqlCommand(
                    "edu.sp_ResellerUserAccess", connection, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;

                    cmd.Parameters.Add("@LoginID", SqlDbType.Int)
                        .Value = 1;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    var output = cmd.Parameters.Add(
                        "@TransStatus", SqlDbType.Int);

                    output.Direction = ParameterDirection.Output;

                    await cmd.ExecuteNonQueryAsync();

                    int status = output.Value == DBNull.Value
                        ? 0
                        : Convert.ToInt32(output.Value);

                    if (status != 1)
                        throw new Exception("User menu permission creation failed.");
                }

                // STEP 3: Create academic default settings
                await using (var cmd = new SqlCommand(
                    "edu.sp_AcedemicDefaultSetting",
                    connection, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 180;

                    cmd.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    var output = cmd.Parameters.Add(
                        "@TransStatus", SqlDbType.Int);

                    output.Direction = ParameterDirection.Output;

                    await cmd.ExecuteNonQueryAsync();

                    int status = output.Value == DBNull.Value
                        ? 0
                        : Convert.ToInt32(output.Value);

                    if (status != 1)
                        throw new Exception("Academic default settings creation failed.");
                }

                await transaction.CommitAsync();

                TempData["Success"] =
                    $"ZioSchool account created successfully. User ID: {userID}";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                try
                {
                    await transaction.RollbackAsync();
                }
                catch (Exception rollbackEx)
                {
                    _logger.LogError(rollbackEx, "Transaction rollback failed.");
                }

             

                _logger.LogError(ex, "ZioSchool account creation failed");

                ModelState.AddModelError(
                    "",
                    "Database Error: " + ex.Message
                );


                return View(model);
            }
        }

        // GET: /ZioUser/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int? resellerID = GetResellerID();

            if (resellerID == null)
                return RedirectToAction("Login", "Account");

            var users = new List<ZioSchoolUserViewModel>();

            await using var connection =
                new SqlConnection(GetConnectionString());

            await connection.OpenAsync();

            const string query = @"
                SELECT
                    UserID,
                    UserName,
                    LoginName,
                    Emailid,
                    Role,
                    CreationDate
                FROM edu.CreateUser
                WHERE ResellerID = @ResellerID
                ORDER BY UserID DESC";

            await using var cmd = new SqlCommand(query, connection);

            cmd.Parameters.Add("@ResellerID", SqlDbType.Int)
                .Value = resellerID.Value;

            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new ZioSchoolUserViewModel
                {
                    UserID = Convert.ToInt32(reader["UserID"]),
                    UserName = reader["UserName"]?.ToString() ?? "",
                    LoginName = reader["LoginName"]?.ToString() ?? "",
                    EmailID = reader["Emailid"]?.ToString() ?? "",
                    Role = reader["Role"]?.ToString() ?? "",
                    CreationDate = reader["CreationDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["CreationDate"])
                });
            }

            return View(users);
        }
    }

   
}
