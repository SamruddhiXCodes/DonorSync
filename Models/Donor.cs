using System.ComponentModel.DataAnnotations;

namespace BloodDonorFinder.Models
{
    public class Donor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string BloodGroup { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [Required]
        [Phone]
        public string ContactNumber { get; set; }

        public bool IsAvailable { get; set; } = true;

        [DataType(DataType.Date)]
        public DateTime? LastDonationDate { get; set; }
    }
}
