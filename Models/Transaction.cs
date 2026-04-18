using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyChiTieuCaNhan.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public string TransactionName { get; set; }
        [DisplayFormat(DataFormatString = "{0:N0}VND")]
        public decimal? TransactionMoney {  get; set; }
        public DateOnly TransacitonDate {  get; set; }
        public string? TransacitonDescip {  get; set; }
        [ForeignKey("Category")]
        public int CategoryId {  get; set; }
        public Category? Categorys { get; set; }
    }
}
