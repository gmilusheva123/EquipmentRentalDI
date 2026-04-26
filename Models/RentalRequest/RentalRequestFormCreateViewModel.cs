using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.RentalRequest
{
    public class RentalRequestFormCreateViewModel
    {
        [Required(ErrorMessage = "Моля, изберете потребител.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Моля, изберете начална дата.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Моля, изберете крайна дата.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public string Comment { get; set; }

        // Списък с оборудване за избор
        public List<EquipmentSelectionViewModel> Equipment { get; set; } = new();
    }

    public class EquipmentSelectionViewModel
    {
        public int EquipmentItemId { get; set; }

        public string Name { get; set; }

        public int AvailableQuantity { get; set; }

        // Количеството, което потребителят избира
        public int SelectedQuantity { get; set; }
    }
}
