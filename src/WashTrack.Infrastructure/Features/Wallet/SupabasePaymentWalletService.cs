using WashTrack.Application;
using WashTrack.Domain;
using WashTrack.Infrastructure.Models;

namespace WashTrack.Infrastructure.Services;

public class SupabasePaymentWalletService : IPaymentWalletService
{
    private readonly Supabase.Client _db; private readonly IAuthService _auth;
    public SupabasePaymentWalletService(Supabase.Client db, IAuthService auth) { _db = db; _auth = auth; }

    public async Task<WalletAccount?> MyWalletAsync()
    {
        var me = _auth.CurrentProfile; if (me == null) return null;
        var r = await _db.From<WalletRow>().Where(w => w.UserId == me.Id).Single();
        return r == null ? null : new WalletAccount { Id = r.Id, UserId = r.UserId, Balance = r.Balance };
    }
    public async Task<List<WalletTransaction>> MyTransactionsAsync()
    {
        var wallet = await MyWalletAsync(); if (wallet == null) return new();
        var rows = await _db.From<WalletTransactionRow>().Where(t => t.WalletId == wallet.Id).Order("created_at", Postgrest.Constants.Ordering.Descending).Get();
        return rows.Models.Select(t => new WalletTransaction { Id = t.Id, Type = t.Type, Provider = t.Provider, Amount = t.Amount, ReferenceCode = t.ReferenceCode, CreatedAt = t.CreatedAt }).ToList();
    }
    public async Task<string?> TopUpAsync(decimal amount, string provider, string reference)
    {
        if (amount <= 0) return "Enter an amount above zero.";
        if (string.IsNullOrWhiteSpace(reference)) return "Enter the payment reference number.";
        try { await _db.Rpc("wallet_apply", new Dictionary<string, object> { ["p_amount"] = amount, ["p_type"] = "TopUp", ["p_provider"] = provider, ["p_ref"] = reference }); return null; }
        catch (Exception ex) { return ex.Message; }
    }
}

