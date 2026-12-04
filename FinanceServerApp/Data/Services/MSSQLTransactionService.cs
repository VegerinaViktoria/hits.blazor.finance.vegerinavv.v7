using Microsoft.EntityFrameworkCore;
using FinanceServerApp.Data.Interfaces;
namespace FinanceServerApp.Data.Services
{
    public class MSSQLTransactionService(ApplicationDbContext context) : ITransactionService
    {
        public async Task<IEnumerable<TransactionItem>> GetAllAsync()
        {
            return await context.Transactions.ToArrayAsync();
        }

        public async Task SaveAsync(TransactionItem transaction)
        {
            if (transaction.Id == 0)
            {
                await context.Transactions.AddAsync(transaction);
            }
            else
            {
                context.Transactions.Update(transaction);
            }

            await context.SaveChangesAsync();
        }

        public async Task<TransactionItem?> GetTransactionAsync(int id)
        {
            return await context.Transactions.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task DeleteAsync(int id)
        {
            var transaction = await context.Transactions.FirstOrDefaultAsync(x => x.Id == id);

            if (transaction != null)
            {
                context.Transactions.Remove(transaction);
                await context.SaveChangesAsync();
            }
        }
    }
}
