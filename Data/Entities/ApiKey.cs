using System.ComponentModel.DataAnnotations;

namespace BankAPIMiddleware.Data.Entities
{
    public class ApiKey
    {
        public int Id { get; set; }

        [MaxLength(32)]
        public required string Key { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
