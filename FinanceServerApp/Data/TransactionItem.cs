using System.ComponentModel.DataAnnotations;

namespace FinanceServerApp.Data
{
    public class TransactionItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название операции")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Введите сумму")]
        [Range(0.01, 999999999, ErrorMessage = "Сумма должна быть больше нуля")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Выберите тип операции")]
        public string? Type { get; set; }

        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Укажите дату операции")]
        public DateTime? Date { get; set; }

        public string? Description { get; set; }
    }
}
