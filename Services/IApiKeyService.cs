using BankAPIMiddleware.Data.Entities;

namespace BankAPIMiddleware.Services
{
    public interface IApiKeyService
    {
        bool ValidateKey(string key);
    }
}
