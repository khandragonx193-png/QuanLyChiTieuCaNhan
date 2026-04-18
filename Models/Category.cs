using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace QuanLyChiTieuCaNhan.Models
{
    public class Category
    {
        public int CategoryId {  get; set; }
        public string? CategoryName { get; set; }
        public string? KieuCategory {  get; set; }
        public string? CategoryDescription { get; set; }
        public List<Transaction>? Transactions { get; set; }
    }
}
