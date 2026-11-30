using FinanceServerApp.Data;

namespace FinanceServerApp.Data.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryItem>> GetAllAsync();
        Task SaveAsync(CategoryItem category);
        Task<CategoryItem?> GetCategoryAsync(int id);
        Task DeleteAsync(int id);
    }
}
