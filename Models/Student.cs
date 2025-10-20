using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusLines.Models
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = default!;

        [StringLength(100)]
        public string? Area { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = default!;

        [Required, Phone]
        public string Phone { get; set; } = default!;

        [StringLength(100)]
        public string? Note { get; set; }

        [Required]
        public string UserId { get; set; } = default!;

        [ForeignKey("UserId")]
        [ValidateNever]
        public IdentityUser User { get; set; } = default!;

        public int? DriverId { get; set; } 
        public Driver? Driver { get; set; }


    }
}
