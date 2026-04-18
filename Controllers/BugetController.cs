using Microsoft.AspNetCore.Mvc;
using QuanLyChiTieuCaNhan.Data;
using QuanLyChiTieuCaNhan.Models;

public class BudgetController : Controller
{
    private readonly QuanLyChiTieuCaNhanContext _context;

    public BudgetController(QuanLyChiTieuCaNhanContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var username = HttpContext.Session.GetString("Username");

        var budget = _context.Budget
            .FirstOrDefault(b => b.Username == username);

        return View(budget);
    }

    [HttpPost]
    public IActionResult Index(decimal amount)
    {
        var username = HttpContext.Session.GetString("Username");

        if (username == null)
            return RedirectToAction("Index", "Login");

        var budget = _context.Budget
            .FirstOrDefault(b => b.Username == username);

        if (budget == null)
        {
            budget = new Budget
            {
                Username = username, // 🔥 QUAN TRỌNG
                Amount = amount
            };
            _context.Budget.Add(budget);
        }
        else
        {
            budget.Amount = amount;
        }

        _context.SaveChanges();

        ViewBag.Message = "Đã lưu ngân sách";
        return View(budget);
}
}