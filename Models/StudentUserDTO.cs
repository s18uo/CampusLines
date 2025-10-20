using System.ComponentModel.DataAnnotations;

namespace CampusLines.Models
{
    public class StudentUserDTO
    {
        public int? Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = default!;

        [StringLength(100)]
        public string? Area { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = default!;

        [Required, Phone]
        public string Phone { get; set; } = default!;

        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = default!;

        [StringLength(100)]
        public string? Note { get; set; }
    }
}
