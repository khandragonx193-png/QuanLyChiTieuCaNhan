using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyChiTieuCaNhan.Data;

public class HomeController : Controller
{
    private readonly QuanLyChiTieuCaNhanContext _context;

    public HomeController(QuanLyChiTieuCaNhanContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // 🔐 kiểm tra login
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Index", "Login");

        // 🔹 Lấy toàn bộ giao dịch (1 lần duy nhất)
        var transactions = await _context.Transaction
            .Include(t => t.Categorys)
            .OrderByDescending(t => t.TransacitonDate)
            .ToListAsync();

        // 🔹 1. 3 giao dịch gần nhất
        var recent = transactions.Take(3).ToList();

        // 🔹 2. Tính số dư (FIX decimal?)
        decimal soDu = transactions.Sum(t =>
            t.Categorys.KieuCategory == "Thu"
                ? (t.TransactionMoney ?? 0)
                : -(t.TransactionMoney ?? 0)
        );

        // 🔹 3. User
        var username = HttpContext.Session.GetString("Username");

        // 🔹 Đẩy sang View
        ViewBag.Recent = recent;
        ViewBag.SoDu = soDu;
        ViewBag.Username = username;

        return View();
    }
}