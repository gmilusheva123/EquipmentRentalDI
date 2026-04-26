using System.Collections.Generic;

namespace EquipmentRental.Models.RentalRequest
{
    public class RentalRequestFormDetailsViewModel
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Comment { get; set; }

        public string Status { get; set; }

        public List<RentalRequestItemViewModel> Items { get; set; }
    }

    public class RentalRequestItemViewModel
    {
        public string EquipmentName { get; set; }

        public int Quantity { get; set; }
    }
}
