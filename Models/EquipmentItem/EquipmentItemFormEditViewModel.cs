using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.EquipmentItem
{
    public class EquipmentItemFormEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Range(0, int.MaxValue)]
        public int AvailableQuantity { get; set; }

        public string ImageUrl { get; set; }

        public string Condition { get; set; }
    }
}
