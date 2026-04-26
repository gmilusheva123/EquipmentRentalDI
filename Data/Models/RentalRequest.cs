using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Data.Models
{
    public class RentalRequest
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public string Status { get; set; } = "В изчакване";

        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<RentalRequestItem> Items { get; set; } = new List<RentalRequestItem>();
    }
}
