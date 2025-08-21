using Microsoft.EntityFrameworkCore;

namespace BankAPIMiddleware.Data.Entities
{
    public class Account
    {
        public long Id { get; set; }

        public long ClientId { get; set; }

        public required Client Client { get; set; }

        [Precision(15, 2)]
        public decimal Balance { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
