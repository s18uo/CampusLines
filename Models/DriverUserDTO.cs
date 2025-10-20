using System.ComponentModel.DataAnnotations;

namespace CampusLines.Models
{
    public class DriverUserDTO
    {
        [Required, StringLength(50)]
        public string Name { get; set; } = default!;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = default!;

        [Required, Phone, StringLength(20)]
        public string Phone { get; set; } = default!;

        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = default!;

        public int? Id { get; set; }

        [Required, StringLength(50)]
        public string CarType { get; set; } = default!;

        [Required, StringLength(50)]
        public string CarNumber { get; set; } = default!;

        [Range(1, 50)]
        public int MaxCapacity { get; set; }

        [StringLength(50)]
        public string? Area { get; set; }

        [StringLength(100)]
        public string? Note { get; set; }

        
    }
}
