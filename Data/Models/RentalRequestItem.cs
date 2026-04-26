using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Data.Models
{
    public class RentalRequestItem
    {
        public int Id { get; set; }

        public int RentalRequestId { get; set; }
        public RentalRequest RentalRequest { get; set; }

        public int EquipmentItemId { get; set; }
        public EquipmentItem EquipmentItem { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
