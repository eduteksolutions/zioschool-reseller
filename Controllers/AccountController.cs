
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ZioReseller.Data;
using ZioReseller.Models;
using ZioReseller.Models.Database;

namespace ZioReseller.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Reseller> _passwordHasher;

        public AccountController(
            ApplicationDbContext context,
            IPasswordHasher<Reseller> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }
        [HttpGet]
        public IActionResult GeneratePasswordHash()
        {
            var reseller = new Reseller();

            var hasher = new PasswordHasher<Reseller>();

            string hash = hasher.HashPassword(
                reseller,
                "Anmol@123"
            );

            return Content(hash);
        }
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("ResellerID") != null)
                return RedirectToAction("Dashboard", "Reseller");

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim();

            var reseller = await _context.Resellers
                .FirstOrDefaultAsync(x => x.Email == email);

            if (reseller == null ||
                !string.Equals(reseller.Status, "Active",
                    StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(reseller.PasswordHash))
            {
                ModelState.AddModelError("",
                    "Your password has not been set. Please contact ZioSchool admin.");
                return View(model);
            }

            var result = _passwordHasher.VerifyHashedPassword(
                reseller, reseller.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                reseller.PasswordHash =
                    _passwordHasher.HashPassword(reseller, model.Password);

                await _context.SaveChangesAsync();
            }

            HttpContext.Session.SetInt32("ResellerID", reseller.ResellerID);
            HttpContext.Session.SetString(
                "ResellerName", reseller.ResellerName ?? "");

            HttpContext.Session.SetString(
                "ResellerCode", reseller.ResellerCode ?? "");

            return RedirectToAction("Dashboard", "Reseller");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
