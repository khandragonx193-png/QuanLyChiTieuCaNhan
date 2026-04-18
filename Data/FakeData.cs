using QuanLyChiTieuCaNhan.Models;

namespace QuanLyChiTieuCaNhan.Data
{
    public static class FakeData
    {
        public static List<AppUser> Users = new List<AppUser>()
    {
        new AppUser { Username = "admin", Password = "123", Role = "Admin" },
        new AppUser { Username = "user", Password = "123", Role = "User" }
    };
    }
}
