using FinanceTrackerApp.Models;
using FinanceTrackerApp.Interfaces;

namespace FinanceTrackerApp.Services;
public class DatabaseService : IDatabaseService
{
    private readonly Supabase.Client _supabaseClient;

    public DatabaseService(Supabase.Client supabaseClient)
    {
        _supabaseClient = supabaseClient;
    }

    // Transactions
    public async Task<List<TransactionModel>> GetTransactionsAsync()
    {
        var response = await _supabaseClient.From<TransactionModel>()
            .Order(x => x.Date, Postgrest.Constants.Ordering.Descending).Get();
        return response.Models;
    }

    public async Task<TransactionModel> AddTransactionAsync(TransactionModel transaction)
    {
        transaction.UserId = _supabaseClient.Auth.CurrentUser?.Id;
        var response = await _supabaseClient.From<TransactionModel>().Insert(transaction);
        return response.Models.FirstOrDefault();
    }

    public async Task UpdateTransactionAsync(TransactionModel transaction)
    {
        await _supabaseClient.From<TransactionModel>().Update(transaction);
    }

    public async Task DeleteTransactionAsync(TransactionModel transaction)
    {
        await _supabaseClient.From<TransactionModel>().Where(x=> x.Id == transaction.Id).Delete();
    }

    // Budgets
    public async Task<List<BudgetModel>> GetBudgetsAsync()
    {
        var response = await _supabaseClient.From<BudgetModel>().Order(b => b.Category, Postgrest.Constants.Ordering.Ascending).Get();
        return response.Models;
    }

    public async Task UpdateBudgetAsync(BudgetModel budget)
    {
        await _supabaseClient.From<BudgetModel>().Update(budget);
    }

    public async Task AddDefaultBudgetsAsync(int month, int year) // Automatically add budgets every month
    {
        var userId = _supabaseClient.Auth.CurrentUser?.Id;
        if (userId == null) return;

        var existing = await _supabaseClient.From<BudgetModel>()
                            .Where(b => b.Month == month && b.Year == year)
                            .Get();

        if (existing.Models.Count > 0) return;

        var Categories = new List<string> { "Food", "Transport", "Shopping", "Bills", "Health", "Entertainment", "Other" };
        var newBudgets = new List<BudgetModel>();

        foreach(var cat in Categories)
        {
            newBudgets.Add(new BudgetModel 
            {
                UserId = userId,
                Category = cat,
                LimitAmount = 0,
                Month = month,
                Year = year
            });
        }

        await _supabaseClient.From<BudgetModel>().Insert(newBudgets);
    }
}