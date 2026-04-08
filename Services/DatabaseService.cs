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

    // public async Task UpdateTransactionAsync(TransactionModel transaction)
    // {
    //     await _supabaseClient.From<TransactionModel>().Where(x => x.Id == transaction.Id).Update(transaction);
    // }

    public async Task DeleteTransactionAsync(TransactionModel transaction)
    {
        await _supabaseClient.From<TransactionModel>().Where(x=> x.Id == transaction.Id).Delete();
    }
}