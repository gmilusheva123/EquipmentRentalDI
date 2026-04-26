using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.RentalRequestItem
{
    public class RentalRequestItemFormEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public int EquipmentItemId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public int RentalRequestId { get; set; }
    }
}
