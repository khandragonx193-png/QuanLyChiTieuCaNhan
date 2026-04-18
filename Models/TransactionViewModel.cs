using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyChiTieuCaNhan.Models
{
    public class TransactionViewModel
    {
        public string? TransactionName { get; set; }
        public decimal? TransactionMoney { get; set; }
        public DateOnly TransacitonDate { get; set; }
        public string? TransacitonDescip { get; set; }
        public string? CategoryName { get; set; }
        public string? KieuCategory { get; set; }
    }
}
