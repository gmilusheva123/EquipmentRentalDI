namespace EquipmentRental.Models.RentalRequest
{
    public class RentalRequestFormDeleteViewModel
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; }
    }
}
