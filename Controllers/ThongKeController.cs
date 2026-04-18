using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyChiTieuCaNhan.Data;

public class ThongKeController : Controller
{
    private readonly QuanLyChiTieuCaNhanContext _context;

    public ThongKeController(QuanLyChiTieuCaNhanContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var transactions = _context.Transaction.Include(t => t.Categorys);

        var tongThu = transactions
            .Where(t => t.Categorys.KieuCategory == "Thu")
            .Sum(t => t.TransactionMoney) ?? 0;

        var tongChi = transactions
            .Where(t => t.Categorys.KieuCategory == "Chi")
            .Sum(t => t.TransactionMoney) ?? 0;

        ViewBag.TongThu = tongThu;
        ViewBag.TongChi = tongChi;
        ViewBag.SoDu = tongThu - tongChi;

        return View();
    }
}