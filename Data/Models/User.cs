using System.ComponentModel.DataAnnotations;
using System.Data;

namespace EquipmentRental.Data.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(64)]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; } 

        [Required, StringLength(64)]
        public string? FirstName { get; set; }

        [Required, StringLength(64)]
        public string? LastName { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; }

        public ICollection<RentalRequest> RentalRequests { get; set; } = new List<RentalRequest>();
    }
}
