using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusLines.Models
{
    public class Driver
    {
        [Key]
        public int ID { get; set; }

        [Required, StringLength(50)]
        public string CarType { get; set; } = default!;

        [Required, StringLength(50)]
        public string CarNumber { get; set; } = default!;

        public int MaxCapacity { get; set; }
        public int RemainingSeats { get; set; }

        [StringLength(50)]
        public string? Area { get; set; }


        [StringLength(100)]
        public string? Note { get; set; }

        [Required]
        public string UserId { get; set; } = default!;   

        [ForeignKey("UserId")]
        [ValidateNever]
        public IdentityUser? User { get; set; }

        public ICollection<Student> Students { get; set; }


    }
}
