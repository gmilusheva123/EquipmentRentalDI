using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.Role
{
    public class RoleFormCreateViewModel
    {
        [Required]
        public string Name { get; set; }
    }
}
