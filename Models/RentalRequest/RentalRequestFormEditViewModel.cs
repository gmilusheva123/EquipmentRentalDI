using System;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.RentalRequest
{
    public class RentalRequestFormEditViewModel
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public string Comment { get; set; }

        [Required]
        public string Status { get; set; }

        public string UserName { get; set; }
    }
}
