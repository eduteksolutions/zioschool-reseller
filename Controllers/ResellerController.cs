using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZioReseller.Data;

namespace ZioReseller.Controllers
{
    public class ResellerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResellerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            int? resellerId = HttpContext.Session.GetInt32("ResellerID");

            if (resellerId == null)
                return RedirectToAction("Login", "Account");

            var reseller = await _context.Resellers
                .FirstOrDefaultAsync(x => x.ResellerID == resellerId);

            if (reseller == null ||
                !string.Equals(reseller.Status, "Active",
                    StringComparison.OrdinalIgnoreCase))
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            return View(reseller);
        }
    }
}