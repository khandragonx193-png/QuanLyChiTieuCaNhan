using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QuanLyChiTieuCaNhan.Data;

namespace QuanLyChiTieuCaNhan.Controllers
{
    public class SettingsController : Controller
    {
        // 🔐 kiểm tra đăng nhập
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                context.Result = RedirectToAction("Index", "Login");
            }

            base.OnActionExecuting(context);
        }

        // ⚙️ Trang chính
        public IActionResult Index()
        {
            return View();
        }

        // 👤 Quản lý tài khoản
        public IActionResult Account()
        {
            return View();
        }

        // 🔔 Thông báo
      
        [HttpGet]
        public IActionResult Notifications()
        {
            var username = HttpContext.Session.GetString("Username");
            var user = FakeData.Users.FirstOrDefault(u => u.Username == username);

            ViewBag.Enable = user?.EnableNotification ?? true;

            return View();
        }

        [HttpPost]
        public IActionResult Notifications(bool enable)
        {
            var username = HttpContext.Session.GetString("Username");
            var user = FakeData.Users.FirstOrDefault(u => u.Username == username);

            if (user != null)
            {
                user.EnableNotification = enable;
            }

            ViewBag.Enable = enable;
            ViewBag.Message = "Đã lưu cài đặt";

            return View();
        }

        // 📄 Điều khoản
        public IActionResult Terms()
        {
            return View();
        }
    }
}