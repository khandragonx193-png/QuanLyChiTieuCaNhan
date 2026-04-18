using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyChiTieuCaNhan.Data;
using QuanLyChiTieuCaNhan.Models;

namespace QuanLyChiTieuCaNhan.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly QuanLyChiTieuCaNhanContext _context;

        public TransactionsController(QuanLyChiTieuCaNhanContext context)
        {
            _context = context;
        }

        // 🔥 CHẶN CHƯA LOGIN + PHÂN QUYỀN
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");
            var action = context.RouteData.Values["action"]?.ToString();

            // ❌ chưa login → về login
            if (username == null)
            {
                context.Result = RedirectToAction("Index", "Login");
            }

            // ❌ không phải admin mà vào Create/Edit/Delete
            if (role != "Admin" && (action == "Create" || action == "Edit" || action == "Delete"))
            {
                context.Result = RedirectToAction("Index");
            }

            base.OnActionExecuting(context);
        }

        // GET: Transactions
        public async Task<IActionResult> Index()
        {
            var data = _context.Transaction.Include(t => t.Categorys);
            return View(await data.ToListAsync());
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.Transaction
                .Include(t => t.Categorys)
                .FirstOrDefaultAsync(m => m.TransactionId == id);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "CategoryName");
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(transaction);

                var username = HttpContext.Session.GetString("Username");
                var user = FakeData.Users.FirstOrDefault(u => u.Username == username);

                if (user != null && user.EnableNotification)
                {
                    _context.Notification.Add(new Notification
                    {
                        Message = "Bạn vừa thêm giao dịch"
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "CategoryName", transaction.CategoryId);
            return View(transaction);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.Transaction.FindAsync(id);
            if (transaction == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "CategoryName", transaction.CategoryId);
            return View(transaction);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Transaction transaction)
        {
            if (id != transaction.TransactionId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(transaction);

                _context.Notification.Add(new Notification
                {
                    Message = "Bạn vừa sửa giao dịch: " + transaction.TransactionName
                });

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(transaction);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.Transaction
                .Include(t => t.Categorys)
                .FirstOrDefaultAsync(m => m.TransactionId == id);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transaction = await _context.Transaction.FindAsync(id);

            if (transaction == null) return NotFound();

            string ten = transaction.TransactionName;

            _context.Transaction.Remove(transaction);

            _context.Notification.Add(new Notification
            {
                Message = "Bạn vừa xóa giao dịch: " + ten
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}