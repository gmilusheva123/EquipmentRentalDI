namespace EquipmentRental.Models.EquipmentItem
{
    public class EquipmentItemFormDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Condition { get; set; }

        public int AvailableQuantity { get; set; }

        public string ImageUrl { get; set; }
    }
}
