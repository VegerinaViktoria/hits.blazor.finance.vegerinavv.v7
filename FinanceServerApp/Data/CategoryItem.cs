using System.ComponentModel.DataAnnotations;

namespace FinanceServerApp.Data
{
    public class CategoryItem
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Type { get; set; }
    }
}
