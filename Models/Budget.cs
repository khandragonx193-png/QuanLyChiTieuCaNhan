
using System.ComponentModel.DataAnnotations;
namespace QuanLyChiTieuCaNhan.Models
{

    public class Budget
    {
        public int BudgetId { get; set; }

        public string Username { get; set; } // 🔥 theo user

        public decimal Amount { get; set; } // số tiền ngân sách

        public DateTime Month { get; set; } = DateTime.Now;
    }
}
