using System.ComponentModel.DataAnnotations;

namespace FinanceServerApp.Data
{
    public class TransactionItem
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

        public decimal Amount { get; set; }

        [Required]
        public string? Type { get; set; }

        public int CategoryId { get; set; }

        public DateTime? Date { get; set; }

        [Required]
        public string? Description { get; set; }
    }
}
