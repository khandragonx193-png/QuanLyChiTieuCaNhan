using Microsoft.AspNetCore.Mvc;
using QuanLyChiTieuCaNhan.Data;

public class LoginController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(string username, string password)
    {
        var user = FakeData.Users
            .FirstOrDefault(u => u.Username == username && u.Password == password);

        if (user != null)
        {
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);

            // 👉 luôn về Home (dashboard)
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }

    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    public IActionResult ForgotPassword(string username, string newPassword)
    {
        var user = FakeData.Users.FirstOrDefault(u => u.Username == username);

        if (user == null)
        {
            ViewBag.Error = "Không tìm thấy tài khoản";
            return View();
        }

        user.Password = newPassword;
        ViewBag.Message = "Đổi mật khẩu thành công";

        return View();
    }
}