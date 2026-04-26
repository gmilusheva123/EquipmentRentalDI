using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.User
{
    public class UserFormEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public int RoleId { get; set; }
    }
}
