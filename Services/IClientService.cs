using BankAPIMiddleware.Data.Entities;
using BankAPIMiddleware.Models.DTOs;

namespace BankAPIMiddleware.Services
{
    public interface IClientService
    {
        Client CreateClient(ClientDto clientDto);
        Client? GetClientById(long clientId);
        bool DeleteClientById(long clientId);
    }
}
