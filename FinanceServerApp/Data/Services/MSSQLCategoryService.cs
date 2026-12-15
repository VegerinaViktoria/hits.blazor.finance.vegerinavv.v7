using Microsoft.EntityFrameworkCore;
using FinanceServerApp.Data.Interfaces;

namespace FinanceServerApp.Data.Services
{
    public class MSSQLCategoryService(ApplicationDbContext context) : ICategoryService
    {
        public async Task<IEnumerable<CategoryItem>> GetAllAsync()
        {
            return await context.Categories.ToArrayAsync();
        }

        public async Task SaveAsync(CategoryItem category)
        {
            if (category.Id == 0)
            {
                await context.Categories.AddAsync(category);
            }
            else
            {
                var existingCategory = await context.Categories.FirstAsync(x => x.Id == category.Id);

                existingCategory.Name = category.Name;
                existingCategory.Type = category.Type;
            }

            await context.SaveChangesAsync();
        }

        public async Task<CategoryItem> GetCategoryAsync(int id)
        {
            return await context.Categories.FirstAsync(x => x.Id == id);
        }

        public async Task DeleteAsync(int id)
        {
            var category = await context.Categories.FirstAsync(x => x.Id == id);

            var isUsed = await context.Transactions.AnyAsync(x => x.CategoryId == id);

            if (isUsed)
            {
                throw new InvalidOperationException("Нельзя удалить категорию, которая используется в операциях.");
            }

            context.Categories.Remove(category);
            await context.SaveChangesAsync();
        }
    }
}
