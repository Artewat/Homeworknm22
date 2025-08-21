using System.ComponentModel.DataAnnotations;

namespace BankAPIMiddleware.Models.DTOs
{
    public class ClientDto
    {
        [Required]
        [MinLength(2)]
        [MaxLength(128)]
        public string? FirstName { get; set; }

        [Required]
        [MinLength(2)]
        [MaxLength(128)]
        public string? LastName { get; set; }

        [MaxLength(128)]
        public string? MiddleName { get; set; }
    }
}
