using Microsoft.EntityFrameworkCore;
using QuanLyChiTieuCaNhan.Data;

var builder = WebApplication.CreateBuilder(args);

// 🔹 DB
builder.Services.AddDbContext<QuanLyChiTieuCaNhanContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("QuanLyChiTieuCaNhanContext")
        ?? throw new InvalidOperationException("Connection string not found.")
    ));

// 🔹 MVC
builder.Services.AddControllersWithViews();

// 🔹 Session (đặt ở đây là ĐÚNG)
builder.Services.AddSession();

var app = builder.Build(); // 🔥 phải build xong mới dùng app

// 🔹 Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // 👉 nên có dòng này
app.UseRouting();

app.UseSession();       // ✅ đặt ở đây (chuẩn)

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();