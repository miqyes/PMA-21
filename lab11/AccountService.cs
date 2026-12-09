using AccountApi.Models;
using AccountApi.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AccountApi.Services;

public class AccountService
{
    private readonly IMongoCollection<Account> _accounts;

    public AccountService(IOptions<MongoDbSettings> settings)
    {
        var mongoClient = new MongoClient(settings.Value.ConnectionString);
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _accounts = database.GetCollection<Account>(settings.Value.CollectionName);
    }
    public async Task<Account> CreateAsync(Account account)
    {
        await _accounts.InsertOneAsync(account);
        return account;
    }

    public async Task<List<Account>> GetAllAsync()
    {
        return await _accounts.Find(_ => true).ToListAsync();
    }
}