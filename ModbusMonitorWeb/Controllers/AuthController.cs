using Microsoft.AspNetCore.Mvc;
using ModbusMonitorWeb.Services.AuthService;

namespace ModbusMonitorWeb.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _auth;
        public AuthController(AuthService auth) => _auth = auth;

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _auth.ValidateUserAsync(username, password);
            if (user == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string username, string password, string confirmPassword, string? fullName)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            // Kiểm tra username đã tồn tại chưa
            var existingUser = await _auth.GetUserByUsernameAsync(username);
            if (existingUser != null)
            {
                ViewBag.Error = "Username already exists.";
                return View();
            }

            var result = await _auth.CreateUserAsync(username, password, fullName);
            if (result <= 0)
            {
                ViewBag.Error = "Failed to create account.";
                return View();
            }

            ViewBag.Success = "Account created successfully! You can now login.";
            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        //Forgot Password
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string username, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                ViewBag.Error = "Please enter your username.";
                return View();
            }

            var user = await _auth.GetUserByUsernameAsync(username);
            if (user == null)
            {
                ViewBag.Error = "User not found.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Please enter a new password and confirm it.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            var updated = await _auth.UpdatePasswordAsync(user.Id, newPassword);
            if (!updated)
            {
                ViewBag.Error = "Failed to update password.";
                return View();
            }

            ViewBag.Success = "Password updated successfully. You can now login.";
            return RedirectToAction("Login");
        }

    }
}
