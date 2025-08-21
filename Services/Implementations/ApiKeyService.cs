using BankAPIMiddleware.Data;
using BankAPIMiddleware.Data.Entities;

namespace BankAPIMiddleware.Services.Implementations
{
    public class ApiKeyService : IApiKeyService
    {
        private readonly ApplicationDbContext _database;

        public ApiKeyService(ApplicationDbContext database)
        {
            _database = database;
        }

        public bool ValidateKey(string key)
        {
            return _database.ApiKeys.SingleOrDefault(k => k.Key == key) != null;
        }
    }
}
