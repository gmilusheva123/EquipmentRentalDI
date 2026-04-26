namespace EquipmentRental.Models.RentalRequestItem
{
    public class RentalRequestItemFormDetailsViewModel
    {
        public int Id { get; set; }

        public string EquipmentName { get; set; }

        public int Quantity { get; set; }

        public int RentalRequestId { get; set; }
    }
}
