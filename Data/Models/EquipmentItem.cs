using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Data.Models
{
    public class EquipmentItem
    {
        public int Id { get; set; }

        [Required, StringLength(64)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public int AvailableQuantity { get; set; }

        [StringLength(255)]
        public string ImageUrl { get; set; }

        [StringLength(32)]
        public string Condition { get; set; }
    }
}
