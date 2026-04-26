using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.Role
{
    public class RoleFormEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
