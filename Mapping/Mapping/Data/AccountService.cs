using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Mapping.Data;

public class AccountService
{
    private readonly IMongoCollection<Account> _accounts;

    public AccountService(IOptions<MongoSettings> options)
    {
        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.Database);
        _accounts = database.GetCollection<Account>(settings.Collection);
    }
    public async Task SaveAsync(Account account)
    {
        await _accounts.ReplaceOneAsync(a => a.Id == account.Id, account, new ReplaceOptions { IsUpsert = true });
    }
    public async Task<Account?> GetByIdAsync(Guid id)
    {
        return await _accounts.Find(a => a.Id == id).FirstOrDefaultAsync();
    }
    public async Task<List<Account>> GetAllAsync()
    {
        return await _accounts.Find(_ => true).ToListAsync();
    }
}