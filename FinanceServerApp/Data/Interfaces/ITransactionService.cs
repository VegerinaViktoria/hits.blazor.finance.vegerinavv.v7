namespace FinanceServerApp.Data.Interfaces
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionItem>> GetAllAsync();
        Task SaveAsync(TransactionItem transaction);
        Task<TransactionItem?> GetTransactionAsync(int id);
        Task DeleteAsync(int id);
    }
}
