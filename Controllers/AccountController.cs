using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SmartAssetMangment.Models;

namespace SmartAssetMangment.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Login Page
        public IActionResult Login()
        {
            return View();
        }

        // POST: Validate Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string connString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT * FROM Users WHERE Username=@Username AND Password=@Password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", model.Username);
                    cmd.Parameters.AddWithValue("@Password", model.Password);

                    conn.Open();
                    var reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        // Login successful
                        HttpContext.Session.SetString("Username", model.Username);
                        return RedirectToAction("Dashboard", "Asset");
                    }
                    else
                    {
                        // Add a model error for the password field
                        ModelState.AddModelError("Password", "Invalid username or password");
                        return View(model);
                    }
                }
            }
            catch (Exception ex)
            {
                // General error for display
                ModelState.AddModelError(string.Empty, "Error: " + ex.Message);
                return View(model);
            }
        }

        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}