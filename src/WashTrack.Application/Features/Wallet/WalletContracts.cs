using WashTrack.Domain;
namespace WashTrack.Application;

public interface IPaymentWalletService
{
    Task<WalletAccount?> MyWalletAsync();
    Task<List<WalletTransaction>> MyTransactionsAsync();
    Task<string?> TopUpAsync(decimal amount, string provider, string reference);
}
