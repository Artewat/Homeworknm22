using BankAPIMiddleware.Data;
using BankAPIMiddleware.Data.Entities;
using BankAPIMiddleware.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BankAPIMiddleware.Services.Implementations
{
    public class ClientService : IClientService
    {
        private readonly ApplicationDbContext _database;

        public ClientService(ApplicationDbContext database)
        {
            _database = database;
        }

        public Client CreateClient(ClientDto clientDto)
        {
            if (string.IsNullOrWhiteSpace(clientDto.FirstName))
                throw new MissingFieldException(nameof(clientDto.FirstName));

            if (string.IsNullOrWhiteSpace(clientDto.LastName))
                throw new MissingFieldException(nameof(clientDto.LastName));

            Client client = new Client()
            {
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                MiddleName = clientDto.MiddleName
            };

            _database.Clients.Add(client);
            _database.SaveChanges();

            return client;
        }

        public Client? GetClientById(long clientId)
        {
            return _database.Clients.Find(clientId);
        }

        public bool DeleteClientById(long clientId)
        {
            int deletedRows = _database.Clients.Select(c => c.Id == clientId)
                                               .ExecuteDelete();

            return deletedRows > 0;
        }
    }
}
