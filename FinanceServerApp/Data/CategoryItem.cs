using System.ComponentModel.DataAnnotations;

namespace FinanceServerApp.Data
{
    public class CategoryItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название категории.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Выберите тип операции.")]
        public string? Type { get; set; }
    }
}
