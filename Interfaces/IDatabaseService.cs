using FinanceTrackerApp.Models;

namespace FinanceTrackerApp.Interfaces;

public interface IDatabaseService
{
    Task<List<TransactionModel>> GetTransactionsAsync();
    Task<TransactionModel> AddTransactionAsync(TransactionModel transaction);
    Task UpdateTransactionAsync(TransactionModel transaction);
    Task DeleteTransactionAsync(TransactionModel transaction);

    Task<List<BudgetModel>> GetBudgetsAsync();
    Task AddDefaultBudgetsAsync(int month, int year);
    Task UpdateBudgetAsync(BudgetModel budget);
}