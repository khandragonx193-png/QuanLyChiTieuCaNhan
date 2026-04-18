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
        var username = HttpContext.Session.GetString("Username");
        if (username == null)
            return RedirectToAction("Index", "Login");

        // 🔹 Lấy toàn bộ giao dịch
        var transactions = await _context.Transaction
            .Include(t => t.Categorys)
            .OrderByDescending(t => t.TransacitonDate)
            .ToListAsync();

        // 🔹 1. 3 giao dịch gần nhất
        var recent = transactions.Take(3).ToList();

        // 🔹 2. Tính số dư
        decimal soDu = transactions.Sum(t =>
            t.Categorys.KieuCategory == "Thu"
                ? (t.TransactionMoney ?? 0)
                : -(t.TransactionMoney ?? 0)
        );

        // 🔹 3. Lấy ngân sách
        var budget = await _context.Budget
            .FirstOrDefaultAsync(b => b.Username == username);

        // 🔹 4. Tổng chi
        decimal totalChi = transactions
            .Where(t => t.Categorys.KieuCategory == "Chi")
            .Sum(t => t.TransactionMoney ?? 0);

        decimal budgetAmount = budget?.Amount ?? 0;

        // 🔥 5. Cảnh báo + tạo notification nếu vượt
        if (budget != null && totalChi > budgetAmount)
        {
            // tránh spam notification
            bool exists = _context.Notification.Any(n =>
                n.Message.Contains("vượt ngân sách") &&
                n.CreatedDate.Date == DateTime.Now.Date);

            if (!exists)
            {
                _context.Notification.Add(new Notification
                {
                    Message = "⚠️ Bạn đã vượt ngân sách!"
                });

                await _context.SaveChangesAsync();
            }
        }

        // 🔹 Đẩy sang View
        ViewBag.Username = username;
        ViewBag.Recent = recent;
        ViewBag.SoDu = soDu;
        ViewBag.Budget = budgetAmount;
        ViewBag.TotalChi = totalChi;

        return View();
    }
}